// Optional authenticated ingress: deploy ONLY after approval/configuring a dedicated
// Cloudflare Worker custom domain and a separate HTTPS Railway backend origin.
// No secret or real domain is included here.
const SECRET = 'X-ImportCost-Gateway-Secret';
const CLIENT = 'X-ImportCost-Gateway-Client-IP';
const strip = ['Host','Forwarded','X-Forwarded-Proto','X-Forwarded-For','X-Forwarded-Host','X-Real-IP',
  SECRET,CLIENT,'Connection','Proxy-Authorization','Proxy-Connection','Keep-Alive','Transfer-Encoding','Upgrade','TE','Trailer'];

function exactOrigin(value) {
  const url = new URL(value);
  if (url.protocol !== 'https:' || url.username || url.password || url.pathname !== '/' || url.search || url.hash)
    throw new Error('Configure an HTTPS origin');
  return url;
}
export function prepareRequest(request, env) {
  const external = exactOrigin(env.IMPORTCOST_PUBLIC_ORIGIN);
  const backend = exactOrigin(env.IMPORTCOST_RAILWAY_ORIGIN);
  if (external.origin === backend.origin || !/^[0-9a-f]{64}$/i.test(env.IMPORTCOST_GATEWAY_SECRET || ''))
    throw new Error('Invalid gateway configuration');
  const incoming = new URL(request.url);
  if (incoming.origin !== external.origin) return new Response('Origin not allowed', {status:400});
  const client = request.headers.get('CF-Connecting-IP');
  if (!client || client.includes(',') || client.length > 64) return new Response('Client address unavailable', {status:400});
  backend.pathname = incoming.pathname;
  backend.search = incoming.search;
  const headers = new Headers(request.headers);
  for (const name of strip) headers.delete(name);
  headers.set(SECRET, env.IMPORTCOST_GATEWAY_SECRET);
  headers.set(CLIENT, client);
  headers.set('Cache-Control','no-store');
  return new Request(backend.href,{method:request.method,headers,
    body: ['GET','HEAD'].includes(request.method)?undefined:request.body,
    redirect:'manual', duplex:'half'});
}
export default {
  async fetch(request, env) {
    try {
      const upstream = prepareRequest(request,env);
      if (upstream instanceof Response) return upstream;
      const response = await fetch(upstream,{cf:{cacheEverything:false,cacheTtl:0}});
      const result = new Response(response.body,response);
      result.headers.delete(SECRET);
      result.headers.delete(CLIENT);
      result.headers.set('Cache-Control','no-store');
      return result;
    } catch { return new Response('Gateway unavailable',{status:502,headers:{'Cache-Control':'no-store'}}); }
  }
};
