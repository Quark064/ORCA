using Microsoft.Extensions.Caching.Memory;
using NSA.Security.Core;
using NSA.Security.Core.Attestation.Constants;
using ORCA.Main.Models;

namespace ORCA.Main.Bosses;

public class SessionBoss(IMemoryCache cache, EnvInfo appProfile)
{
    public Version Version { get; } = appProfile.Version;
    public GenPlatform Platform { get; } = appProfile.Platform;

    private readonly IMemoryCache _sCache = cache;
    private readonly Lock _sGenerationLock = new();

    public Session GetSession(ulong discordId)
    {
        lock (_sGenerationLock)
        {
            return _sCache.GetOrCreate(discordId, entry =>
            {
                entry.SetSlidingExpiration(TimeSpan.FromHours(1));

                return new Session(Platform, Version);

            }) ?? throw new InvalidOperationException("Failed to generate or retrieve Session.");
        }
    }
}
