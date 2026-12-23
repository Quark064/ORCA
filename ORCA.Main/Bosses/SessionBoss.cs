using Microsoft.Extensions.Caching.Memory;
using NSA.Security.Core;
using NSA.Security.Core.Attestation.Constants;
using ORCA.Main.Models;

namespace ORCA.Main.Bosses;

public class SessionBoss(IMemoryCache cache, EnvInfo envInfo)
{
    public Version Version { get; } = envInfo.Version;
    public GenPlatform Platform { get; } = envInfo.Platform;

    private readonly IMemoryCache _cache = cache;
    private readonly Lock _sGenerationLock = new();

    public Session GetSession(ulong discordId)
    {
        lock (_sGenerationLock)
        {
            return _cache.GetOrCreate(discordId, entry =>
            {
                entry.SetSlidingExpiration(TimeSpan.FromHours(1));

                return new Session(Platform, Version);

            }) ?? throw new InvalidOperationException("Failed to generate or retrieve Session.");
        }
    }
}
