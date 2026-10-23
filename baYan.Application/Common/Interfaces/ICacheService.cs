using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Interfaces
{
    public interface ICacheService
    {

        T? Get<T>(string key);
        void Set<T>(string key, T value, DateTimeOffset? expiration = null);
        void Remove(string key);


    }
}
