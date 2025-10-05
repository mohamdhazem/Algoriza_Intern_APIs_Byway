using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByWay.Core.Services.Contracts
{
    public interface ICacheService
    {
        void SetCache<T>(string key, T value, TimeSpan? duration = null);
        T? GetCache<T>(string key);
        void RemoveCache(string key);
        void RemoveByPrefix(string prefix);
    }
}
