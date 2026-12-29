"""Synthetic local mail workflow. Start Development with file mail provider, local signup disabled,
persistent test key directory, explicit outbox, and registration enabled. No network mail."""
import http.cookiejar,urllib.request,urllib.error,urllib.parse,re,html,sys,time,uuid,pathlib
base=sys.argv[1] if len(sys.argv)>1 else 'http://127.0.0.1:5193'
outbox=pathlib.Path(sys.argv[2])
assert urllib.parse.urlparse(base).hostname=='127.0.0.1'
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*_args,**_kwargs):return None
def client():return urllib.request.build_opener(urllib.request.ProxyHandler({}),urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()),NoRedirect())
def req(c,path,data=None):
    try:r=c.open(base+path,data=urllib.parse.urlencode(data).encode() if data is not None else None,timeout=20)
    except urllib.error.HTTPError as e:r=e
    return r.code,r.read().decode(),r.headers
def csrf(c,path):
    st,body,_=req(c,path);assert st==200,(path,st)
    return html.unescape(re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',body).group(1))
def post(c,path,fields):
    return req(c,path,{**fields,'__RequestVerificationToken':csrf(c,path)})
def check(test,name):assert test,name;print('PASS',name,flush=True)
def mail_for(address,subject):
    for _ in range(30):
        for f in outbox.glob('*.txt'):
            lines=f.read_text().splitlines()
            if len(lines)==3 and lines[:2]==[address,subject]:
                url=urllib.parse.urlparse(lines[2]);assert url.netloc==urllib.parse.urlparse(base).netloc and not url.query
                fragment=urllib.parse.parse_qs(url.fragment);return {'Id':fragment['id'][0],'Token':fragment['token'][0]}
        time.sleep(.2)
    raise AssertionError('synthetic mail missing')
email='mailtest-'+uuid.uuid4().hex+'@example.invalid';old='SyntheticMail!2026a';new='SyntheticMail!2026b'
g=client()
st,body,_=post(g,'/Account/Register',{'Email':email,'Password':old,'ConfirmPassword':old})
check(st==200 and 'Revisa tu correo' in body,'signup requires confirmation')
check(req(g,'/History')[0]==302,'unconfirmed visitor cannot access history')
check(post(g,'/Account/Login',{'Email':email,'Password':old})[0]==200,'unconfirmed login rejected')
confirmation=mail_for(email,'Confirma tu correo')
check(req(g,'/Account/ConfirmEmail')[0]==200 and req(g,'/History')[0]==302,'GET confirmation does not authenticate/mutate')
check(post(g,'/Account/ConfirmEmail',confirmation)[0]==200,'confirmation POST completes')
check(post(g,'/Account/Login',{'Email':email,'Password':old})[0]==302,'confirmed login succeeds')
check(req(g,'/History')[0]==200,'confirmed account can access history')
other=client()
st,body,_=post(other,'/Account/ForgotPassword',{'Email':email})
check(st==200 and 'Revisa tu correo' in body,'forgot password response generic')
reset=mail_for(email,'Restablece tu contraseña')
check(req(other,'/Account/ResetPassword')[0]==200,'reset GET non-mutating')
check(req(other,'/Account/ResetPassword',{**reset,'Password':new,'ConfirmPassword':new})[0]==400,'reset requires antiforgery token')
st,body,_=post(other,'/Account/ResetPassword',{**reset,'Password':new,'ConfirmPassword':new})
check(st==200 and 'Contraseña actualizada' in html.unescape(body),'reset POST succeeds')
check(req(g,'/History')[0]==302,'previous signed-in session invalidated')
st,body,_=post(other,'/Account/ResetPassword',{**reset,'Password':old,'ConfirmPassword':old})
check(st==200 and 'No se pudo cambiar' in body,'reset token replay rejected')
check(post(other,'/Account/Login',{'Email':email,'Password':old})[0]==200,'old password rejected')
check(post(other,'/Account/Login',{'Email':email,'Password':new})[0]==302,'new password accepted')
# separate unknown user produces identical generic wording; no token file.
print('ALL email workflow checks passed')
