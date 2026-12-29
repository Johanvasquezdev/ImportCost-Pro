const test=require('node:test');
const assert=require('node:assert/strict');
const opts={IMPORTCOST_PUBLIC_ORIGIN:'https://importcost.test.invalid',IMPORTCOST_RAILWAY_ORIGIN:'https://backend.up.railway.app',IMPORTCOST_GATEWAY_SECRET:'a'.repeat(64)};
test('authenticated gateway overwrites untrusted forwarding and proof headers; fixed HTTPS origin, manual redirect',async()=>{
 const {prepareRequest}=await import('../gateway/cloudflare-worker.mjs');
 const request=new Request('https://importcost.test.invalid/Account/Login?returnUrl=%2FHistory',{method:'POST',body:'synthetic',headers:{
  'CF-Connecting-IP':'203.0.113.4','X-ImportCost-Gateway-Secret':'attacker','X-ImportCost-Gateway-Client-IP':'198.51.100.1','X-Forwarded-For':'198.51.100.7','X-Forwarded-Proto':'http','Forwarded':'for=attacker'}});
 const outbound=prepareRequest(request,opts);
 assert.equal(outbound.url,'https://backend.up.railway.app/Account/Login?returnUrl=%2FHistory');
 assert.equal(outbound.redirect,'manual');assert.equal(outbound.headers.get('X-ImportCost-Gateway-Secret'),opts.IMPORTCOST_GATEWAY_SECRET);
 assert.equal(outbound.headers.get('X-ImportCost-Gateway-Client-IP'),'203.0.113.4');assert.equal(outbound.headers.get('X-Forwarded-For'),null);assert.equal(outbound.headers.get('X-Forwarded-Proto'),null);
 assert.equal(await outbound.text(),'synthetic');
});
test('gateway rejects wrong host, insecure origin, missing platform client IP and malformed secret',async()=>{
 const {prepareRequest}=await import('../gateway/cloudflare-worker.mjs');
 for(const url of ['https://attacker.example.invalid/','http://importcost.test.invalid/']){
  assert.equal(prepareRequest(new Request(url,{headers:{'CF-Connecting-IP':'203.0.113.1'}}),opts).status,400);
 }
 assert.equal(prepareRequest(new Request('https://importcost.test.invalid/'),opts).status,400);
 assert.throws(()=>prepareRequest(new Request('https://importcost.test.invalid/'),{...opts,IMPORTCOST_GATEWAY_SECRET:'bad'}));
 assert.throws(()=>prepareRequest(new Request('https://importcost.test.invalid/'),{...opts,IMPORTCOST_RAILWAY_ORIGIN:'http://backend.up.railway.app'}));
});
test('native Vercel rewrite explicitly overwrites secret from protected env, fixed host and no caching',()=>{
 const cfg=require('../gateway/vercel/vercel.json'),route=cfg.routes[0];
 assert.equal(route.has[0].value.eq,'importcost.johanvasquez.dev');
 assert.equal(route.dest,'${IMPORTCOST_RAILWAY_ORIGIN}/$1');
 assert.deepEqual(route.env,['IMPORTCOST_RAILWAY_ORIGIN']);
 const proof=route.transforms.find(x=>x.target?.key==='x-importcost-gateway-secret'&&x.type==='request.headers');
 assert.equal(proof.op,'set');assert.equal(proof.args,'$IMPORTCOST_GATEWAY_SECRET');assert.deepEqual(proof.env,['IMPORTCOST_GATEWAY_SECRET']);
 assert.equal(route.respectOriginCacheControl,false);assert.equal(route.headers['x-vercel-enable-rewrite-caching'],'0');
 assert.equal(cfg.routes[1].status,404);
});
