using ImportCost_Pro.Features.PersonalImport;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Net;
using System.Text;
static void Check(bool condition,string label){if(!condition)throw new Exception(label);Console.WriteLine("PASS "+label);}
var content="""{"fields":[{"field":"name","value":"Test keyboard","evidence":"Test keyboard","confidence":"high"},{"field":"price","value":"29.99","evidence":"USD 29.99","confidence":"high"},{"field":"currency","value":"USD","evidence":"USD 29.99","confidence":"high"},{"field":"weightKg","value":"0.90718474","evidence":"Package weight 2 lb","confidence":"high"}]}""";
var listing="Test keyboard USD 29.99 Package weight 2 lb";
Check(AiProductExtraction.Parse(content,"text",listing)?.Fields.Count==4,"explicit values and verified unit conversion");
Check(AiProductExtraction.Parse(content,"text","unrelated")?.Fields.Count==0,"unsupported text evidence omitted");
Check(AiProductExtraction.Parse(content.Replace("0.90718474","9"),"text",listing)?.Fields.Count==3,"fabricated unit conversion rejected");
Check(AiProductExtraction.Parse(content.Replace("Package weight","Item weight"),"image","")?.Fields.Count==3,"item weight not substituted");
Check(AiProductExtraction.Parse(content.Replace("USD","$$$"),"image","")?.Fields.Count==3,"unknown currency omitted");
Check(AiProductExtraction.Parse(content.Replace("price","url"),"text",listing) is null,"unexpected field rejects result");
Check(AiProductExtraction.Parse(content.Replace("weightKg","price"),"image","") is null,"duplicate field rejects result");
Check(AiProductExtraction.Parse("not JSON","image","") is null,"malformed JSON rejects result");
var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
    ["ProductAI:Enabled"]="true",["ProductAI:Endpoint"]="https://provider.example.invalid/v1/chat/completions",["ProductAI:ApiKey"]="synthetic-test-only",["ProductAI:Model"]="synthetic-vision",["ProductAI:DailyLimit"]="3",["ProductAI:UserDailyLimit"]="2"
}).Build();
var handler=new FakeHandler(content);var service=new AiProductExtraction(config,new FakeFactory(handler));
Check(service.Ready,"valid configuration required");
Check(await service.Extract(listing,null,default) is {Fields.Count:4},"mock text provider");
Check(await service.Extract("",[1,2,3],default) is {Fields.Count:4},"mock image provider");
Check(handler.Calls==2,"bounded requests only");
var paymentHandler=new FakeHandler(content,HttpStatusCode.PaymentRequired);
var paymentService=new AiProductExtraction(config,new FakeFactory(paymentHandler));
bool upstreamFailure=false;
try { await paymentService.Extract(listing,null,default); }
catch(HttpRequestException ex) when(ex.StatusCode==HttpStatusCode.PaymentRequired) { upstreamFailure=!ex.Message.Contains("synthetic-test-only")&&!ex.Message.Contains(listing); }
Check(upstreamFailure,"provider payment/configuration failure is distinguishable without exposing input or keys");
Check(AiProductExtraction.ClassifyGatewayError("""{"error":{"type":"access_denied","message":"Forbidden. private synthetic text"}}""")=="access-denied","safe access denial category");
Check(AiProductExtraction.ClassifyGatewayError("""{"error":{"type":"no_providers_available","param":{"error":"Free credits temporarily have restricted access"}}}""")=="free-tier","safe free tier restriction category");
Check(AiProductExtraction.ClassifyGatewayError("""{"error":{"message":"Payment method required"}}""")=="billing","safe billing category");
Check(AiProductExtraction.ClassifyGatewayError("""{"error":{"message":"Provider allowlist restricts this model"}}""")=="provider-policy","safe policy category");
Check(AiProductExtraction.ClassifyGatewayError("""{"error":{"type":"arbitrary secret","message":"arbitrary user data"}}""")=="unknown","unrecognized error never returned verbatim");
Check(AiProductExtraction.ClassifyGatewayError("<html>Forbidden</html>")=="non-json","non-JSON edge response distinguished");
config["ProductAI:Enabled"]="false";Check(!service.Ready&&await service.Extract(listing,null,default) is null&&handler.Calls==2,"disabled by default prevents request");
Console.WriteLine("ALL AI extraction checks passed");
sealed class FakeFactory(FakeHandler handler):IHttpClientFactory {public HttpClient CreateClient(string name)=>new(handler,false);}
sealed class FakeHandler(string content,HttpStatusCode status=HttpStatusCode.OK):HttpMessageHandler
{
    public int Calls;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct){
        Calls++;
        if(request.RequestUri?.AbsoluteUri!="https://provider.example.invalid/v1/chat/completions"||request.Headers.Authorization?.Parameter!="synthetic-test-only")throw new Exception("Unexpected provider");
        using var body=JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct));
        if(!body.RootElement.TryGetProperty("response_format",out var format)||format.GetProperty("type").GetString()!="json_schema"||!format.GetProperty("json_schema").GetProperty("schema").GetProperty("properties").TryGetProperty("fields",out _))throw new Exception("Gateway requires documented JSON schema format");
        if(body.RootElement.GetProperty("max_tokens").GetInt32()!=700||body.RootElement.TryGetProperty("tools",out _))throw new Exception("Model constraints");
        return new(status){Content=new StringContent(JsonSerializer.Serialize(new {choices=new[]{new {message=new {content}}}}),Encoding.UTF8,"application/json")};
    }
}
