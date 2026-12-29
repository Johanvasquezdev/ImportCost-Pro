using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace ImportCost_Pro.Features.Accounts;

public sealed record AccountEmailSettings(
    string Provider,Uri? PublicOrigin,bool Verified,bool RegistrationEnabled,string? Host,int Port,
    string? Username,string? Password,string? From,string? ApiKey,string? TestOutbox)
{
    public override string ToString()=>"Account email settings (redacted)";
    public bool Available => (Provider is "smtp" or "brevo") && Verified || Provider=="file";
    public static AccountEmailSettings Load(IConfiguration config,IWebHostEnvironment env)
    {
        var section=config.GetSection("Accounts:Email");
        var provider=(section["Provider"]??"disabled").Trim().ToLowerInvariant();
        if(provider is not ("disabled" or "smtp" or "brevo" or "file"))throw new InvalidOperationException("Unknown account mail provider.");
        var originText=config["Accounts:PublicOrigin"];
        Uri? origin=null;
        if(!string.IsNullOrWhiteSpace(originText))
        {
            if(!Uri.TryCreate(originText,UriKind.Absolute,out origin) || !string.IsNullOrEmpty(origin.UserInfo) || origin.AbsolutePath!="/" ||
               !string.IsNullOrEmpty(origin.Query)||!string.IsNullOrEmpty(origin.Fragment)||
               (origin.Scheme!="https"&&!(env.IsDevelopment()&&origin.Scheme=="http"&&origin.IsLoopback)))
                throw new InvalidOperationException("Accounts:PublicOrigin must be a canonical HTTPS origin.");
        }
        if(!env.IsDevelopment()&&origin is null)throw new InvalidOperationException("Configure Accounts:PublicOrigin.");
        var settings=new AccountEmailSettings(provider,origin,section.GetValue<bool>("Verified"),
            config.GetValue<bool>("Accounts:EnableRegistration"),section["Host"],section.GetValue<int?>("Port")??587,
            section["Username"],section["Password"],section["From"],section["ApiKey"],section["TestOutbox"]);
        if(provider=="file"&&(!env.IsDevelopment()||origin is null||!origin.IsLoopback||string.IsNullOrWhiteSpace(settings.TestOutbox)||
           !Path.IsPathFullyQualified(settings.TestOutbox)||!Directory.Exists(settings.TestOutbox)||Path.GetFullPath(settings.TestOutbox).StartsWith(Path.GetFullPath(env.WebRootPath),StringComparison.Ordinal)))
            throw new InvalidOperationException("File mailer is allowed only in isolated loopback Development with an explicit test directory.");
        if(provider=="smtp")
        {
            if(origin is null||string.IsNullOrWhiteSpace(settings.Host)||settings.Port is <1 or >65535||string.IsNullOrWhiteSpace(settings.Username)||
                string.IsNullOrWhiteSpace(settings.Password)||string.IsNullOrWhiteSpace(settings.From)||!MailAddress.TryCreate(settings.From,out _))
                throw new InvalidOperationException("Configure complete SMTP settings and canonical origin before enabling mail.");
        }
        if(provider=="brevo"&&(origin is null||string.IsNullOrWhiteSpace(settings.ApiKey)||settings.ApiKey.Length>512||
            string.IsNullOrWhiteSpace(settings.From)||!MailAddress.TryCreate(settings.From,out _)))
            throw new InvalidOperationException("Configure complete Brevo settings and canonical origin before enabling mail.");
        if(settings.RegistrationEnabled&&!settings.Available)
            throw new InvalidOperationException("Public registration requires a verified, configured email delivery provider.");
        return settings;
    }
}
public interface IAccountMailSender
{
    Task SendLinkAsync(string recipient,string subject,string link,CancellationToken cancellationToken);
}
public sealed class AccountMailSender(AccountEmailSettings settings,IHttpClientFactory clients) : IAccountMailSender
{
    public async Task SendLinkAsync(string recipient,string subject,string link,CancellationToken cancellationToken)
    {
        if(!settings.Available)throw new InvalidOperationException("Account email disabled.");
        if(settings.Provider=="file")
        {
            // Explicit development-only synthetic inbox, never under wwwroot.
            var name=Guid.NewGuid().ToString("N")+".txt";
            await File.WriteAllTextAsync(Path.Combine(settings.TestOutbox!,name),recipient+"\n"+subject+"\n"+link,cancellationToken);
            return;
        }
        if(settings.Provider=="brevo")
        {
            using var http=clients.CreateClient("account-brevo");
            await BrevoEmailTransport.SendAsync(http,settings.From!,settings.ApiKey!,recipient,subject,link,cancellationToken);
            return;
        }
        using var message=new MailMessage(new MailAddress(settings.From!),new MailAddress(recipient))
        {
            Subject=subject,Body="ImportCost Pro\n\n"+subject+"\n"+link+"\n\nSi no solicitaste este cambio, ignora este mensaje.",
            IsBodyHtml=false
        };
        using var smtp=new SmtpClient(settings.Host!,settings.Port)
        {
            EnableSsl=true,UseDefaultCredentials=false,Credentials=new NetworkCredential(settings.Username,settings.Password),
            DeliveryMethod=SmtpDeliveryMethod.Network,Timeout=15000
        };
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await smtp.SendMailAsync(message,timeout.Token);
    }
}
// Fixed official transactional endpoint; no arbitrary URL, redirects, cookies, or response body logging.
public static class BrevoEmailTransport
{
    private static readonly Uri Endpoint=new("https://api.brevo.com/v3/smtp/email");
    public static async Task SendAsync(HttpClient http,string from,string apiKey,string recipient,string subject,string link,CancellationToken cancellationToken)
    {
        using var request=new HttpRequestMessage(HttpMethod.Post,Endpoint);
        request.Headers.Add("api-key",apiKey);
        request.Headers.Accept.ParseAdd("application/json");
        request.Content=JsonContent.Create(new{
            sender=new{email=from,name="ImportCost Pro"},to=new[]{new{email=recipient}},subject,
            textContent="ImportCost Pro\n\n"+subject+"\n"+link+"\n\nSi no solicitaste este cambio, ignora este mensaje."
        });
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var response=await http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,timeout.Token);
        if(!response.IsSuccessStatusCode)throw new HttpRequestException("Account email delivery failed.");
    }
}
// Bound memory and recipient traffic; IP endpoint rate limiting is applied separately.
public sealed class AccountEmailThrottle : IDisposable
{
    private readonly MemoryCache cache=new(new MemoryCacheOptions{SizeLimit=10000});
    private readonly object sync=new();
    public bool TryAcquire(string normalizedEmail)
    {
        var key=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(normalizedEmail)));
        lock(sync)
        {
            if(cache.TryGetValue(key,out _))return false;
            cache.Set(key,true,new MemoryCacheEntryOptions{Size=1,AbsoluteExpirationRelativeToNow=TimeSpan.FromMinutes(2)});
            return true;
        }
    }
    public void Dispose()=>cache.Dispose();
}
