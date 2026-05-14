using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace Catalogo.Application.Interfaces
{
    public interface ICacheService
    {
        Task SetAsync<T>(string key, T value, MemoryCacheEntryOptions options);
        Task RemoveAsync(string key);
        Task<T?> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, MemoryCacheEntryOptions options);

    }
}
