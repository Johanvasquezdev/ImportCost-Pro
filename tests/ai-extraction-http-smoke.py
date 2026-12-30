"""Run only on isolated loopback Development server + disposable PG and mock HTTPS provider."""
import http.cookiejar,urllib.request,urllib.parse,urllib.error,re,html,json,sys,struct,zlib
from uuid import uuid4
base='http://127.0.0.1:5197'
def client():
    return urllib.request.build_opener(urllib.request.ProxyHandler({}),urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))
def req(c,path,fields=None):
    try:r=c.open(base+path,data=urllib.parse.urlencode(fields).encode() if fields is not None else None,timeout=25)
    except urllib.error.HTTPError as e:r=e
    with r:return r.status,r.read().decode()
def token(c,path):
    status,page=req(c,path);assert status==200,(status,path)
    return html.unescape(re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',page).group(1))
def check(claim,label):
    assert claim,label
    print('PASS',label,flush=True)
def post(c,**fields):
    return req(c,'/PersonalImport/Extract',dict(fields,__RequestVerificationToken=token(c,'/PersonalImport')))
def image_post(c,png):
    boundary="syntheticfixtureboundary"
    fields={"__RequestVerificationToken":token(c,"/PersonalImport"),"consent":"true"}
    body=b"".join(("--"+boundary+"\r\nContent-Disposition: form-data; name=\""+k+"\"\r\n\r\n"+v+"\r\n").encode() for k,v in fields.items())
    body+=("--"+boundary+"\r\nContent-Disposition: form-data; name=\"image\"; filename=\"test.png\"\r\nContent-Type: image/png\r\n\r\n").encode()+png+("\r\n--"+boundary+"--\r\n").encode()
    request=urllib.request.Request(base+"/PersonalImport/Extract",body,{"Content-Type":"multipart/form-data; boundary="+boundary})
    try:r=c.open(request,timeout=25)
    except urllib.error.HTTPError as e:r=e
    with r:return r.status,r.read().decode()
def chunk(kind,data):
    return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data))
png=b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">IIBBBBB",1,1,8,2,0,0,0))+chunk(b"IDAT",zlib.compress(b"\0\xff\xff\xff"))+chunk(b"IEND",b"")
def signup(c):
    st,_=req(c,'/Account/Register',dict(Email=uuid4().hex+'@example.invalid',Password='SyntheticTest!2026',ConfirmPassword='SyntheticTest!2026',__RequestVerificationToken=token(c,'/Account/Register')))
    assert st==200,st
guest=client();a=client();b=client()
check(req(guest,'/PersonalImport')[0]==200,'guest estimate route')
check('product-text' in req(guest,'/PersonalImport')[1],'guest local pasted-text UI')
check(post(guest,text='Test keyboard USD 29.99',consent='true')[0]==401,'anonymous paid inference denied')
signup(a);signup(b)
check('ai-consent' in req(a,'/PersonalImport')[1],'authenticated consent UI')
check(req(a,'/PersonalImport/Extract',dict(text='Test keyboard',consent='true'))[0]==400,'CSRF denied')
check(post(a,text='Test keyboard',consent='false')[0]==400,'explicit consent enforced')
check(post(a,text='',consent='true')[0]==400,'empty submission rejected')
st,body=post(a,text='Test keyboard USD 29.99',consent='true')
check(st==200 and len(json.loads(body)['fields'])==3,'mock text inference authenticated, validated evidence: '+str(st))
check(post(a,text='Test keyboard USD 29.99',consent='true')[0]==429,'durable per-user limit')
check(image_post(b,b'not png')[0]==400,'invalid PNG rejected before budget')
st,body=image_post(b,png)
check(st==200 and json.loads(body)['source']=='image','second user has separate quota and sanitized image inference')
c=client();signup(c)
check(post(c,text='Test keyboard USD 29.99',consent='true')[0]==429,'durable global limit across users')
check(req(guest,'/PersonalImport/Lookup',dict(url='https://127.0.0.1/secret',__RequestVerificationToken=token(guest,'/PersonalImport')))[0]==422,'SSRF URL rejected')
print('ALL extraction HTTP checks passed')
