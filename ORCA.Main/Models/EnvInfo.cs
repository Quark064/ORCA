using NSA.Security.Core.Attestation.Constants;

namespace ORCA.Main.Models;

public sealed record EnvInfo(string Identifier, Version Version, GenPlatform Platform, string OsVersion, string Device)
{
    public string APIv1UserAgent => $"Dalvik/2.1.0 (Linux; U; {Platform} {OsVersion}; {Device})";

    public string APIv2UserAgent => $"NASDKAPI; {Platform}";

    public string AppUserAgent => $"{Identifier}/{Version}({Platform}/{OsVersion})";

    public string WebViewUserAgent =>
        $"Mozilla/5.0 (Linux; {Platform} {OsVersion}; {Device}; wv) AppleWebKit/537.36 (KHTML, like Gecko) " +
        "Version/4.0 Chrome/125.0.0.0 Mobile Safari/537.36";
}
