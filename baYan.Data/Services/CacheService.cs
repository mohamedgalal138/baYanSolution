using baYan.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Services
{
    public class CacheService(IDistributedCache cache) : ICacheService
    {
        private readonly IDistributedCache _cache = cache;
        public T? Get<T>(string key)
        {

            var data = _cache.GetString(key);
            if (string.IsNullOrEmpty(data)) return default;
            return JsonConvert.DeserializeObject<T>(data);
        }

        public void Remove(string key)
        {
            var exist = _cache.GetString(key);
            if (!string.IsNullOrEmpty(exist))
            {
                _cache.Remove(key);
            }
        }

        public void Set<T>(string key, T value, DateTimeOffset? expiration = null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = expiration
            };
            _cache.SetString(key, JsonConvert.SerializeObject(value), options);
        }
    }
}
