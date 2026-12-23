using Microsoft.Extensions.Caching.Hybrid;

namespace ORCA.Main.Bosses;

public class ImageBoss(HybridCache cache, NetworkingBoss nw)
{
    private readonly HybridCache _cache = cache;
    private readonly NetworkingBoss _nw = nw;

    public Task<byte[]> GetImage(string url)
    {
        var fileName = Path.GetFileName(new Uri(url).AbsolutePath);
        return _cache.GetOrCreateAsync<byte[]>(fileName, async _ => await _nw.GetImage(url)).AsTask();
    }
}
