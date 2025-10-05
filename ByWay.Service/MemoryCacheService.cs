using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Services.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace ByWay.Service
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private static readonly ConcurrentDictionary<string, bool> _allKeys = new();
        public MemoryCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public T? GetCache<T>(string key)
        {
            if (_cache.TryGetValue(key, out T? value))
                return value;

            return default;
        }

        public void SetCache<T>(string key, T value, TimeSpan? time = null)
        {
            _cache.Set(key, value, time?? TimeSpan.FromHours(1));
            _allKeys.TryAdd(key, true);
        }

        public void RemoveCache(string key)
        {
            _cache.Remove(key);
            _allKeys.TryRemove(key, out _);
        }

        public void RemoveByPrefix(string prefix)
        {
            var keysToRemove = _allKeys.Keys.Where(k => k.StartsWith(prefix)).ToList();

            foreach (var key in keysToRemove)
            {
                _cache.Remove(key);
                _allKeys.TryRemove(key, out _);
            }
        }

    }
}
