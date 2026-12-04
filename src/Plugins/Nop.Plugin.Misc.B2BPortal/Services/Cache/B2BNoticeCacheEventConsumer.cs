using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Services.Caching;

namespace Nop.Plugin.Misc.B2BPortal.Services.Cache;
public class B2BNoticeCacheEventConsumer : CacheEventConsumer<B2BNotice>
{
    protected override async Task ClearCacheAsync(B2BNotice entity)
    {
        await RemoveByPrefixAsync(B2BPortalDefaults.NoticesPrefix);
    }
}
