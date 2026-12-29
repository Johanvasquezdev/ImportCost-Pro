"""Run only against an isolated local Development server with throwaway PostgreSQL.
No network calls to public shops and no actual mail. Standard library only.
"""
import http.cookiejar
import json
import re
import sys
import urllib.parse
import urllib.request
import urllib.error
import html
from uuid import uuid4

base=sys.argv[1] if len(sys.argv)>1 else 'http://127.0.0.1:5193'
assert urllib.parse.urlparse(base).hostname=='127.0.0.1', 'Only local isolated server is supported'
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*_args,**_kwargs): return None

def client():
    return urllib.request.build_opener(urllib.request.ProxyHandler({}), urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()),NoRedirect())
def req(c,path,fields=None):
    data=urllib.parse.urlencode(fields).encode() if fields is not None else None
    try: response=c.open(base+path,data=data,timeout=20)
    except urllib.error.HTTPError as e: response=e
    with response:
        return response.status,response.read().decode('utf-8'),response.headers.get('Location','')
def csrf(c,path):
    status,page,_=req(c,path)
    assert status==200,(path,status,page[:150])
    return html.unescape(re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',page).group(1))
def post(c,path,token_from,**fields):
    return req(c,path,{**fields,'__RequestVerificationToken':csrf(c,token_from)})
def check(cond,label):
    assert cond,label
    print('PASS',label,flush=True)
def register(c,email):
    result=post(c,'/Account/Register','/Account/Register',Email=email,Password='SyntheticDemo!2026x',ConfirmPassword='SyntheticDemo!2026x')
    check(result[0]==302, 'synthetic signup authenticated')
def quote(c,name):
    result=post(c,'/History/Save','/PersonalImport',Name=name,PurchaseCurrency='USD',DestinationCurrency='DOP',Destination='DO',Price='10',Exchange='60',DirectFreight='100',DirectFees='20',DirectTax='30',CourierQuote='70',CourierFees='10',CourierTax='20')
    assert result[0]==200,(result[0],result[1][:300])
    return json.loads(result[1])['id']
def country(c,name,code):
    return post(c,'/Paises/Create','/Paises/Create',**{'PaisDto.Nombre':name,'PaisDto.CodigoISO':code})

nonce=uuid4().hex[:8]
guest=client();a=client();b=client()
check(req(guest,'/PersonalImport')[0]==200,'guest can quote')
check(req(guest,'/History')[0]==302,'history requires login')
check(req(guest,'/Paises')[0]==302,'enterprise requires login')
register(a,f'alice-{nonce}@example.invalid');register(b,f'bob-{nonce}@example.invalid')
check(req(a,'/Paises')[0]==302,'authenticated personal account without workspace denied enterprise')
qa=quote(a,'Alice private '+nonce);qb=quote(b,'Bob private '+nonce)
sa=req(a,'/History')[1];sb=req(b,'/History')[1]
check('Alice private '+nonce in sa and 'Bob private '+nonce not in sa and 'Bob private '+nonce in sb and 'Alice private '+nonce not in sb,'history scoped by immutable account')
check(post(b,'/History/Favorite','/History',id=qa)[0]==404,'cross-user favorite denied')
check(post(b,'/History/Delete','/History',id=qa)[0]==404,'cross-user deletion denied')
check(req(b,'/PersonalImport?quoteId='+qa)[0]==404,'cross-user saved quote reload denied')
check(req(a,'/History/Favorite',{'id':qa})[0]==400,'CSRF protection rejects absent token')
check(post(a,'/History/Favorite','/History',id=qa)[0]==302,'own favorite succeeds')
check('Alice private '+nonce in req(a,'/History?favorites=true')[1],'favorite filter works')
check(req(a,'/PersonalImport?quoteId='+qa)[0]==200,'own quote reload succeeds')
check(post(a,'/Workspaces/Create','/Workspaces',Name='Alpha '+nonce)[0]==302,'owner creates company Alpha')
check(post(b,'/Workspaces/Create','/Workspaces',Name='Beta '+nonce)[0]==302,'owner creates company Beta')
check(country(a,'Country Alpha '+nonce,'DO')[0]==302,'Alpha creates country')
check(country(b,'Country Beta '+nonce,'DO')[0]==302,'same ISO allowed in different company')
pa=req(a,'/Paises')[1];pb=req(b,'/Paises')[1]
check('Country Alpha '+nonce in pa and 'Country Beta '+nonce not in pa and 'Country Beta '+nonce in pb and 'Country Alpha '+nonce not in pb,'workspace country list isolated')
check('Legacy synthetic country' not in pa and 'Legacy synthetic country' not in pb,'pre-migration unassigned rows hidden')
country_id=re.search(r'href="/Paises/Edit/(\d+)"',pa).group(1)
check(req(b,'/Paises/Edit/'+country_id)[0]==404,'cross-workspace country detail denied')
post(b,'/Paises/Edit/'+country_id,'/Paises/Create',**{'PaisDto.Id':country_id,'PaisDto.Nombre':'Cross edit illicit','PaisDto.CodigoISO':'DO','PaisDto.Activo':'true'})
post(b,'/Paises/Delete/'+country_id,'/Paises/Create')
check('Country Alpha '+nonce in req(a,'/Paises')[1] and 'Cross edit illicit' not in req(a,'/Paises')[1],'cross-workspace edit/delete cannot alter target')
alpha_id=re.search(r'name="id" value="([0-9a-f-]{36})"',req(a,'/Workspaces')[1]).group(1)
check(post(b,'/Workspaces/Select','/Workspaces',id=alpha_id)[0]==404,'nonmember cannot select arbitrary workspace')
res=post(a,'/Workspaces/Invite','/Workspaces/Team',role='Viewer')
check(res[0]==302,'owner issues viewer invitation')
team=req(a,'/Workspaces/Team')[1]
code=html.unescape(re.search(r'aria-label="Código de invitación"[^>]*value="([A-F0-9]{64})"',team).group(1))
check(post(b,'/Workspaces/Accept','/Workspaces',code=code)[0]==302,'member accepts single-use invitation')
check('Country Alpha '+nonce in req(b,'/Paises')[1] and 'Country Beta '+nonce not in req(b,'/Paises')[1],'viewer can read selected workspace only')
viewer_write=country(b,'Viewer illicit '+nonce,'US')
check(viewer_write[0]==302 and '/Account/AccessDenied' in viewer_write[2],'viewer mutation blocked before controller')
check('Viewer illicit '+nonce not in req(a,'/Paises')[1],'viewer cannot create country')
check(post(b,'/Workspaces/Invite','/Workspaces',role='Editor')[0]==302,'viewer cannot invite')
check(post(b,'/Workspaces/Accept','/Workspaces',code=code)[0]==404,'single-use invitation cannot be replayed')
member_id=re.search(r'name="userId" value="([0-9a-f-]{36})"',req(a,'/Workspaces/Team')[1]).group(1)
check(post(a,'/Workspaces/RemoveMember','/Workspaces/Team',userId=member_id)[0]==302,'owner revokes viewer')
check(req(b,'/Paises')[0]==302,'revoked membership denied without logout')
check('Bob private '+nonce in req(b,'/History')[1],'personal history independent of workspace')
check(post(a,'/Workspaces/Invite','/Workspaces/Team',role='Editor')[0]==302,'owner issues editor invitation')
team=req(a,'/Workspaces/Team')[1]
code=html.unescape(re.search(r'aria-label="Código de invitación"[^>]*value="([A-F0-9]{64})"',team).group(1))
check(post(b,'/Workspaces/Accept','/Workspaces',code=code)[0]==302,'editor membership accepted')
check(country(b,'Editor allowed '+nonce,'US')[0]==302 and 'Editor allowed '+nonce in req(a,'/Paises')[1],'editor may write in the same workspace')
check(post(b,'/Workspaces/Invite','/Workspaces',role='Viewer')[0]==302,'editor cannot grant membership')
print('ALL HTTP smoke checks passed',flush=True)
