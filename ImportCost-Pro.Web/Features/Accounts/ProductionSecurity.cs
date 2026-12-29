using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;

namespace ImportCost_Pro.Features.Accounts;

public static class ProductionSecurity
{
    public static void Configure(WebApplicationBuilder builder,AccountEmailSettings settings,ProxyTrust proxyTrust)
    {
        var config=builder.Configuration;
        var production=!builder.Environment.IsDevelopment();
        var keyDir=config["Accounts:DataProtection:KeyDirectory"];
        var storage=(config["Accounts:DataProtection:Storage"]??(string.IsNullOrWhiteSpace(keyDir)?(production?"database":"development"):"file")).ToLowerInvariant();
        if(storage is not ("database" or "file" or "development") || (production&&storage=="development"))
            throw new InvalidOperationException("Configure persistent Data Protection storage.");
        if(storage!="development")
        {
            var keys=builder.Services.AddDataProtection().SetApplicationName("ImportCostPro-v2");
            if(storage=="database")keys.PersistKeysToDbContext<AccountsDbContext>();
            else
            {
                if(string.IsNullOrWhiteSpace(keyDir)||!Path.IsPathFullyQualified(keyDir)||!Directory.Exists(keyDir))
                    throw new InvalidOperationException("Configure an existing absolute persistent Data Protection key directory.");
                if(Path.GetFullPath(keyDir).StartsWith(Path.GetFullPath(builder.Environment.WebRootPath),StringComparison.Ordinal))
                    throw new InvalidOperationException("Data Protection keys must not be in public web files.");
                keys.PersistKeysToFileSystem(new DirectoryInfo(keyDir));
            }
            if(production)
            {
                var certificatePath=config["Accounts:DataProtection:CertificatePath"];
                var certificateBase64=config["Accounts:DataProtection:CertificateBase64"];
                var password=config["Accounts:DataProtection:CertificatePassword"];
                if(string.IsNullOrEmpty(password)||string.IsNullOrWhiteSpace(certificatePath)==string.IsNullOrWhiteSpace(certificateBase64))
                    throw new InvalidOperationException("Configure exactly one protected Data Protection certificate source.");
                X509Certificate2 certificate;
                if(!string.IsNullOrWhiteSpace(certificateBase64))
                {
                    if(certificateBase64.Length>131072)throw new InvalidOperationException("Data Protection certificate is too large.");
                    certificate=X509CertificateLoader.LoadPkcs12(Convert.FromBase64String(certificateBase64),password,X509KeyStorageFlags.EphemeralKeySet);
                }
                else
                {
                    if(!Path.IsPathFullyQualified(certificatePath!)||!File.Exists(certificatePath)||
                        Path.GetFullPath(certificatePath!).StartsWith(Path.GetFullPath(builder.Environment.WebRootPath),StringComparison.Ordinal))
                        throw new InvalidOperationException("Configure a private Data Protection certificate path.");
                    certificate=X509CertificateLoader.LoadPkcs12FromFile(certificatePath!,password,X509KeyStorageFlags.EphemeralKeySet);
                }
                if(!certificate.HasPrivateKey||certificate.NotAfter.ToUniversalTime()<=DateTime.UtcNow)
                    throw new InvalidOperationException("Data Protection certificate must have a valid private key.");
                keys.ProtectKeysWithCertificate(certificate);
            }
        }
        var proxies=config.GetSection("Accounts:TrustedProxies").Get<string[]>()??[];
        var networks=config.GetSection("Accounts:TrustedProxyNetworks").Get<string[]>()??[];
        if(proxies.Length+networks.Length>32)throw new InvalidOperationException("Too many trusted reverse proxy entries.");
        if(proxyTrust.Standard&&proxies.Length+networks.Length>0)
        {
            builder.Services.Configure<ForwardedHeadersOptions>(options=>{
                options.ForwardedHeaders=ForwardedHeaders.XForwardedFor|ForwardedHeaders.XForwardedProto;
                options.ForwardLimit=1;options.RequireHeaderSymmetry=true;
                options.KnownProxies.Clear();options.KnownIPNetworks.Clear();
                foreach(var raw in proxies)options.KnownProxies.Add(IPAddress.Parse(raw));
                foreach(var raw in networks)
                {
                    var network=System.Net.IPNetwork.Parse(raw);
                    if(network.PrefixLength==0)throw new InvalidOperationException("Trusting every reverse proxy is forbidden.");
                    options.KnownIPNetworks.Add(network);
                }
            });
        }
        builder.Services.AddSingleton(settings);
    }
}
