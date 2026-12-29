using System.Net;
using System.Security.Cryptography;
using Microsoft.Extensions.Primitives;

namespace ImportCost_Pro.Features.Accounts;

/// <summary>
/// Railway uses X-Real-IP and X-Forwarded-Proto. Never accept either header alone:
/// authenticate the immediate socket peer, or an explicitly configured authenticated gateway.
/// </summary>
public sealed class ProxyTrust
{
    public const string GatewaySecretHeader="X-ImportCost-Gateway-Secret";
    public const string GatewayClientHeader="X-ImportCost-Gateway-Client-IP";
    private readonly string mode;
    private readonly HashSet<IPAddress> peers;
    private readonly byte[]? gatewaySecret;
    private readonly Uri? gatewayOrigin;
    private readonly string gatewayClientHeader;
    public bool Standard => mode=="forwarded";
    public bool Gateway => mode=="authenticated-gateway";
    public bool RailwayExact => mode=="railway-exact";

    private ProxyTrust(string mode,HashSet<IPAddress> peers,byte[]? gatewaySecret,Uri? gatewayOrigin,string gatewayClientHeader=GatewayClientHeader)
    {
        this.mode=mode;this.peers=peers;this.gatewaySecret=gatewaySecret;this.gatewayOrigin=gatewayOrigin;this.gatewayClientHeader=gatewayClientHeader;
    }

    public static ProxyTrust Load(IConfiguration config)
    {
        var mode=(config["Accounts:ProxyMode"]??"forwarded").ToLowerInvariant();
        var rawPeers=config.GetSection("Accounts:TrustedProxies").Get<string[]>()??[];
        var networks=config.GetSection("Accounts:TrustedProxyNetworks").Get<string[]>()??[];
        if(rawPeers.Length+networks.Length>32)throw new InvalidOperationException("Too many proxy entries.");
        if(mode=="forwarded")return new(mode,[],null,null);
        if(mode=="railway-exact")
        {
            if(rawPeers.Length==0||networks.Length!=0)throw new InvalidOperationException("Railway exact mode requires verified individual socket peer IPs, not networks.");
            var peers=new HashSet<IPAddress>();
            foreach(var raw in rawPeers)
            {
                if(!IPAddress.TryParse(raw,out var ip)||Unusable(ip))throw new InvalidOperationException("Invalid trusted Railway socket peer.");
                peers.Add(Normalize(ip));
            }
            return new(mode,peers,null,null);
        }
        if(mode=="authenticated-gateway")
        {
            if(rawPeers.Length+networks.Length>0)throw new InvalidOperationException("Gateway mode must not be combined with forwarded proxy trust.");
            var secret=config["Accounts:AuthenticatedGateway:Secret"];
            if(!TrySecret(secret,out var key))throw new InvalidOperationException("Configure a randomly generated 32-byte hex gateway secret.");
            if(!Uri.TryCreate(config["Accounts:AuthenticatedGateway:Origin"],UriKind.Absolute,out var origin)||
                origin.Scheme!="https"||origin.AbsolutePath!="/"||!string.IsNullOrEmpty(origin.UserInfo)||!string.IsNullOrEmpty(origin.Fragment)||!string.IsNullOrEmpty(origin.Query)||origin.IsLoopback)
                throw new InvalidOperationException("Configure the exact HTTPS Railway backend origin.");
            var provider=(config["Accounts:AuthenticatedGateway:Provider"]??"cloudflare-worker").ToLowerInvariant();
            var clientHeader=provider switch {
                "cloudflare-worker"=>GatewayClientHeader,
                "vercel-rewrite"=>"X-Vercel-Forwarded-For",
                _=>throw new InvalidOperationException("Unknown authenticated gateway provider.")
            };
            return new(mode,[],key,origin,clientHeader);
        }
        throw new InvalidOperationException("Unknown proxy trust mode.");
    }

    /// <summary>Called before HTTPS/auth/rate limiting. False means reject, not fall back to trusting headers.</summary>
    public bool Apply(HttpContext context,Uri? publicOrigin)
    {
        if(Standard)return true;
        if(context.Request.Path=="/healthz"&&HttpMethods.IsGet(context.Request.Method))
        {
            StripProof(context);
            return true;
        }
        if(RailwayExact)
        {
            var peer=context.Connection.RemoteIpAddress;
            // Direct TLS is already secure; strip untrusted proof headers but never trust their IP.
            if(context.Request.IsHttps){StripProof(context);return true;}
            if(peer is null||!peers.Contains(Normalize(peer))||
                !Single(context.Request.Headers["X-Forwarded-Proto"],out var proto)||proto!="https"||
                !Single(context.Request.Headers["X-Real-IP"],out var remote)||!ParseClient(remote,out var client))
            {
                StripProof(context);return false;
            }
            context.Connection.RemoteIpAddress=client;
            context.Request.Scheme="https";
            StripProof(context);return true;
        }

        // Every non-health route in gateway mode requires authenticated origin access,
        // even when an attacker connects to Railway's public backend with valid TLS.
        var host=context.Request.Host;
        var goodHost=string.Equals(host.Host,gatewayOrigin!.Host,StringComparison.OrdinalIgnoreCase)&&
            (host.Port??443)==gatewayOrigin.Port;
        bool valid=publicOrigin is not null&&goodHost&&
            Single(context.Request.Headers[GatewaySecretHeader],out var supplied)&&TrySecret(supplied,out var received)&&
            CryptographicOperations.FixedTimeEquals(gatewaySecret!,received!)&&
            Single(context.Request.Headers["X-Forwarded-Proto"],out var scheme)&&scheme=="https"&&
            Single(context.Request.Headers[gatewayClientHeader],out var ip)&&ParseClient(ip,out var realClient);
        if(!valid){StripProof(context);return false;}
        // Only an authenticated gateway can establish the canonical external host.
        context.Request.Host=HostString.FromUriComponent(publicOrigin!.Authority);
        context.Request.Scheme="https";
        // Parse again after validation, without using an untrusted forwarding chain.
        _=ParseClient(context.Request.Headers[gatewayClientHeader].ToString(),out var clientIp);
        context.Connection.RemoteIpAddress=clientIp;
        StripProof(context);return true;
    }

    private static void StripProof(HttpContext context)
    {
        foreach(string name in new[]{GatewaySecretHeader,GatewayClientHeader,"X-Vercel-Forwarded-For","X-Forwarded-Proto","X-Forwarded-For","X-Forwarded-Host","X-Real-IP","Forwarded"})
            context.Request.Headers.Remove(name);
    }
    private static bool Single(StringValues values,out string value)
    {
        value=values.Count==1?(values[0]??""):"";
        return value.Length is >0 and <=128 && !value.Contains(',')&&value==value.Trim();
    }
    private static bool TrySecret(string? raw,out byte[]? bytes)
    {
        bytes=null;if(raw?.Length!=64||!raw.All(Uri.IsHexDigit))return false;
        bytes=Convert.FromHexString(raw);return true;
    }
    private static IPAddress Normalize(IPAddress ip)=>ip.IsIPv4MappedToIPv6?ip.MapToIPv4():ip;
    private static bool Unusable(IPAddress ip)
    {
        ip=Normalize(ip);
        return ip.Equals(IPAddress.Any)||ip.Equals(IPAddress.IPv6Any)||ip.Equals(IPAddress.None)||ip.Equals(IPAddress.IPv6None)||
            ip.IsIPv6Multicast||ip.IsIPv6LinkLocal||ip.GetAddressBytes()[0] is >=224 and <=239 && ip.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork;
    }
    private static bool ParseClient(string raw,out IPAddress? ip)
    {
        if(!IPAddress.TryParse(raw,out var parsed)||Unusable(parsed)||IPAddress.IsLoopback(parsed)){ip=null;return false;}
        ip=Normalize(parsed);return true;
    }
}
