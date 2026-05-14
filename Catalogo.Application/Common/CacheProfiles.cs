using Microsoft.Extensions.Caching.Memory;
using System;

namespace Catalogo.Application.Common
{
    internal static class CacheProfiles
    {
        public static MemoryCacheEntryOptions Default =>
            new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(15))
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(30))
                .SetPriority(CacheItemPriority.High);
    }
}
