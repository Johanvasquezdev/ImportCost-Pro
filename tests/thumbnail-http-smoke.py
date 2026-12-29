"""Synthetic PNG and owner-scope tests; only run against isolated localhost."""
import http.cookiejar, urllib.request, urllib.error, urllib.parse, html, re, json, zlib, struct, uuid, sys
base=sys.argv[1] if len(sys.argv)>1 else 'http://127.0.0.1:5193'
assert urllib.parse.urlparse(base).hostname=='127.0.0.1'
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*_args,**_kwargs): return None
def client(): return urllib.request.build_opener(urllib.request.ProxyHandler({}),urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()),NoRedirect())
def req(c,path,data=None,headers=None):
    try:r=c.open(urllib.request.Request(base+path,data=data,headers=headers or {}),timeout=20)
    except urllib.error.HTTPError as e:r=e
    return r.code,r.read(),r.headers
def csrf(c,path):
    st,body,_=req(c,path);assert st==200
    return html.unescape(re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',body.decode()).group(1))
def post(c,path,token,fields):
    return req(c,path,urllib.parse.urlencode({**fields,'__RequestVerificationToken':token}).encode())
def check(test,name): assert test,name;print('PASS',name,flush=True)
def reg(c):
    st,_,_=post(c,'/Account/Register',csrf(c,'/Account/Register'),{'Email':uuid.uuid4().hex+'@example.invalid','Password':'SyntheticDemo!2026x','ConfirmPassword':'SyntheticDemo!2026x'});assert st==302
def chunk(t,b):return struct.pack('>I',len(b))+t+b+struct.pack('>I',zlib.crc32(t+b))
def png(w=4,h=4,filter_byte=0,extra=b'',extra_raw=b''):
    body=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,2,0,0,0))
    raw=(bytes([filter_byte])+bytes([170,205,250])*w)*h+extra_raw
    return body+extra+chunk(b'IDAT',zlib.compress(raw))+chunk(b'IEND',b'')
fields={'Name':'Sample photo '+uuid.uuid4().hex[:6],'PurchaseCurrency':'USD','DestinationCurrency':'DOP','Destination':'DO','Price':'10','Exchange':'60','DirectFreight':'100','DirectFees':'20','DirectTax':'30','CourierQuote':'70','CourierFees':'10','CourierTax':'20'}
def save(c,token,blob=None,mime='image/png'):
    if blob is None:return post(c,'/History/Save',token,fields)
    boundary='Boundary'+uuid.uuid4().hex
    parts=[f'--{boundary}\r\nContent-Disposition: form-data; name="{k}"\r\n\r\n{v}\r\n'.encode() for k,v in {**fields,'__RequestVerificationToken':token}.items()]
    parts += [f'--{boundary}\r\nContent-Disposition: form-data; name="thumbnail"; filename="photo.png"\r\nContent-Type: {mime}\r\n\r\n'.encode()+blob+b'\r\n',f'--{boundary}--\r\n'.encode()]
    return req(c,'/History/Save',b''.join(parts),{'Content-Type':'multipart/form-data; boundary='+boundary})
a,b,g=client(),client(),client();reg(a);reg(b)
token=csrf(a,'/PersonalImport')
valid=png(extra=chunk(b'tEXt',b'Description\x00private metadata must be removed'))
st,body,_=save(a,token,valid);check(st==200,'valid thumbnail accepted');qid=json.loads(body)['id']
st,body,h=req(a,'/History/Thumbnail?id='+qid);check(st==200 and h.get_content_type()=='image/png' and b'private metadata' not in body and b'tEXt' not in body,'owner retrieves PNG without metadata')
check('no-store' in h.get('Cache-Control','') and h.get('X-Content-Type-Options')=='nosniff' and h.get('Cross-Origin-Resource-Policy')=='same-origin','private response headers')
check(req(b,'/History/Thumbnail?id='+qid)[0]==404,'cross-user image retrieval denied')
check(req(g,'/History/Thumbnail?id='+qid)[0]==302,'guest retrieval denied')
for data,mime,label in [(b'<svg xmlns="http://www.w3.org/2000/svg"/>','image/svg+xml','SVG rejected'),(b'<svg/>','image/png','MIME spoof rejected'),(valid,'image/jpeg','wrong MIME rejected'),(png(w=257,h=1),'image/png','oversize dimensions rejected'),(png(filter_byte=9),'image/png','invalid scanline rejected'),(png(extra_raw=b'\0'*4096),'image/png','extra decompressed payload rejected'),(valid[:-1],'image/png','truncated data rejected'),(valid+b'evil','image/png','trailing file payload rejected'),(png(extra=chunk(b'acTL',b'\0'*8)),'image/png','animated PNG rejected'),(b'x'*(256*1024+1),'image/png','over-limit file rejected')]:
    check(save(a,token,data,mime)[0] in (400,413),label)
check(save(a,'invalid',valid)[0]==400,'CSRF rejected for photo upload')
st,body,_=save(a,token);check(st==200,'no photo remains supported');old=json.loads(body)['id']
check(req(a,'/History/Thumbnail?id='+old)[0]==404,'no-photo quote returns 404')
check(req(a,'/History')[0]==200 and b'Sin foto' in req(a,'/History')[1],'history handles old/no-photo row')
check(post(a,'/History/Delete',csrf(a,'/History'),{'id':qid})[0]==302,'owner deletes quote')
check(req(a,'/History/Thumbnail?id='+qid)[0]==404,'photo deleted with quote')
print('ALL thumbnail checks passed')
