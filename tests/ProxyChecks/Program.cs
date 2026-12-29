using System.Net;
using ImportCost_Pro.Features.Accounts;
using Microsoft.Extensions.Primitives;
static void Check(bool condition,string name){if(!condition)throw new Exception(name);Console.WriteLine("PASS "+name);}
static IConfiguration Config(params (string,string)[] values)=>new ConfigurationBuilder().AddInMemoryCollection(values.ToDictionary(x=>x.Item1,x=>(string?)x.Item2)).Build();
static DefaultHttpContext Request(string peer,string? proto="https",string? client="203.0.113.25",string host="importcost.test.invalid")
{
    var ctx=new DefaultHttpContext();ctx.Connection.RemoteIpAddress=IPAddress.Parse(peer);ctx.Request.Scheme="http";ctx.Request.Host=new HostString(host);ctx.Request.Path="/PersonalImport";ctx.Request.Method="GET";
    if(proto!=null)ctx.Request.Headers["X-Forwarded-Proto"]=proto;if(client!=null)ctx.Request.Headers["X-Real-IP"]=client;return ctx;
}
var origin=new Uri("https://importcost.test.invalid");
var railway=ProxyTrust.Load(Config(("Accounts:ProxyMode","railway-exact"),("Accounts:TrustedProxies:0","fd12:0:8:0:3000::1")));
var trusted=Request("fd12:0:8:0:3000::1");
Check(railway.Apply(trusted,origin)&&trusted.Request.IsHttps&&trusted.Connection.RemoteIpAddress!.ToString()=="203.0.113.25","known Railway peer without XFF accepts documented X-Real-IP and XFP");
Check(!trusted.Request.Headers.ContainsKey("X-Forwarded-Proto")&&!trusted.Request.Headers.ContainsKey("X-Real-IP"),"trusted proof headers stripped after normalization");
foreach(var bad in new[]{Request("fd12:0:8:0:3000::2"),Request("192.0.2.5"),Request("fd12:0:8:0:3000::1","http"),Request("fd12:0:8:0:3000::1","https,http"),Request("fd12:0:8:0:3000::1",null),Request("fd12:0:8:0:3000::1","https",null),Request("fd12:0:8:0:3000::1","https","203.0.113.1,198.51.100.3")})
    Check(!railway.Apply(bad,origin)&&!bad.Request.IsHttps,"forged/unknown/malformed proxy evidence rejected");
var duplicate=Request("fd12:0:8:0:3000::1");duplicate.Request.Headers["X-Forwarded-Proto"]=new StringValues(new[]{"https","https"});Check(!railway.Apply(duplicate,origin),"duplicate scheme rejected");
try{ProxyTrust.Load(Config(("Accounts:ProxyMode","railway-exact"),("Accounts:TrustedProxyNetworks:0","fd12::/16")));throw new Exception("accepted network");}catch(InvalidOperationException){Console.WriteLine("PASS broad private network cannot enable exact mode");}
var secret=new string('a',64);var gateway=ProxyTrust.Load(Config(("Accounts:ProxyMode","authenticated-gateway"),("Accounts:AuthenticatedGateway:Secret",secret),("Accounts:AuthenticatedGateway:Origin","https://backend.up.railway.app")));
DefaultHttpContext GatewayRequest(string? supplied,string proto="https",string host="backend.up.railway.app")
{
    var c=Request("fd12:0:8:0:3000::2",proto,host:host);if(supplied!=null)c.Request.Headers[ProxyTrust.GatewaySecretHeader]=supplied;c.Request.Headers[ProxyTrust.GatewayClientHeader]="203.0.113.99";return c;
}
foreach(var bad in new[]{GatewayRequest(null),GatewayRequest(new string('b',64)),GatewayRequest(secret,"http"),GatewayRequest(secret,"https","bad.example.invalid")})
    Check(!gateway.Apply(bad,origin)&&!bad.Request.IsHttps&&!bad.Request.Headers.ContainsKey(ProxyTrust.GatewaySecretHeader),"gateway rejects missing/wrong proof, HTTP, or wrong backend host");
var direct=GatewayRequest(null);direct.Request.Scheme="https";Check(!gateway.Apply(direct,origin),"gateway cannot be bypassed via direct HTTPS to backend");
var good=GatewayRequest(secret);Check(gateway.Apply(good,origin)&&good.Request.IsHttps&&good.Request.Host.Host==origin.Host&&good.Connection.RemoteIpAddress!.ToString()=="203.0.113.99"&&!good.Request.Headers.ContainsKey(ProxyTrust.GatewaySecretHeader),"valid gateway establishes canonical host, verified TLS and rate-limit IP");
var health=GatewayRequest(null);health.Request.Path="/healthz";Check(gateway.Apply(health,origin),"liveness remains available without secrets");
var vercel=ProxyTrust.Load(Config(("Accounts:ProxyMode","authenticated-gateway"),("Accounts:AuthenticatedGateway:Provider","vercel-rewrite"),("Accounts:AuthenticatedGateway:Secret",secret),("Accounts:AuthenticatedGateway:Origin","https://backend.up.railway.app")));
var vercelGood=GatewayRequest(secret);vercelGood.Request.Headers["X-Vercel-Forwarded-For"]="198.51.100.13";vercelGood.Request.Headers["X-Forwarded-For"]="192.0.2.123";
Check(vercel.Apply(vercelGood,origin)&&vercelGood.Connection.RemoteIpAddress!.ToString()=="198.51.100.13"&&!vercelGood.Request.Headers.ContainsKey("X-Vercel-Forwarded-For"),"Vercel gateway valid proof plus platform client IP; arbitrary XFF ignored");
Check(!vercel.Apply(GatewayRequest(secret),origin),"Vercel gateway fails closed when documented platform client IP absent");
var vercelForged=GatewayRequest(null);vercelForged.Request.Headers["X-Vercel-Forwarded-For"]="198.51.100.13";Check(!vercel.Apply(vercelForged,origin),"Vercel header alone never authenticates the gateway");
Console.WriteLine("ALL proxy trust checks passed");
