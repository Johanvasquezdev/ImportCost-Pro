using System.Net;
using System.Text.Json;
using ImportCost_Pro.Features.Accounts;

static void Check(bool condition,string name)
{
    if(!condition)throw new InvalidOperationException(name);
    Console.WriteLine("PASS "+name);
}

var handler=new CaptureHandler(HttpStatusCode.Created);
using var http=new HttpClient(handler);
await BrevoEmailTransport.SendAsync(http,"sender@example.invalid","synthetic-api-key","receiver@example.invalid","Confirmación","https://importcost.test.invalid/Account/ConfirmEmail#id=synthetic&token=synthetic",default);
Check(handler.Method==HttpMethod.Post&&handler.Uri=="https://api.brevo.com/v3/smtp/email","exact official HTTPS Brevo endpoint");
Check(handler.ApiKey=="synthetic-api-key","API key transmitted only in authorization header");
using(var json=JsonDocument.Parse(handler.Body!))
{
    var root=json.RootElement;
    Check(root.GetProperty("sender").GetProperty("email").GetString()=="sender@example.invalid"&&root.GetProperty("to")[0].GetProperty("email").GetString()=="receiver@example.invalid","transactional email sender/recipient");
    Check(root.GetProperty("textContent").GetString()!.Contains("#id=synthetic&token=synthetic")&&!handler.Body!.Contains("synthetic-api-key"),"link in plain text payload, no key in body");
}
using var failed=new HttpClient(new CaptureHandler(HttpStatusCode.BadRequest));
try
{
    await BrevoEmailTransport.SendAsync(failed,"sender@example.invalid","synthetic-api-key","receiver@example.invalid","Confirmación","https://importcost.test.invalid/#token=synthetic",default);
    throw new InvalidOperationException("Expected mail error");
}
catch(HttpRequestException ex){Check(ex.Message=="Account email delivery failed.","provider error redacted (no response body)");}
using var redirect=new HttpClient(new CaptureHandler(HttpStatusCode.Redirect));
try
{
    await BrevoEmailTransport.SendAsync(redirect,"sender@example.invalid","synthetic-api-key","receiver@example.invalid","Confirmación","https://importcost.test.invalid/#token=synthetic",default);
    throw new InvalidOperationException("Expected redirect rejected");
}
catch(HttpRequestException ex){Check(ex.Message=="Account email delivery failed.","redirect status not accepted");}
Console.WriteLine("ALL synthetic Brevo transport checks passed (no network email)");

sealed class CaptureHandler(HttpStatusCode status):HttpMessageHandler
{
    public HttpMethod? Method;
    public string? Uri,ApiKey,Body;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
    {
        Method=request.Method;Uri=request.RequestUri?.AbsoluteUri;
        ApiKey=request.Headers.GetValues("api-key").Single();Body=await request.Content!.ReadAsStringAsync(cancellationToken);
        return new HttpResponseMessage(status){Content=new StringContent("synthetic sensitive response body")};
    }
}
