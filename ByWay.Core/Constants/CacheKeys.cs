using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByWay.Core.Constants
{
    public static class CacheKeys
    {
        public static string Cart(string userId) => $"cart-{userId}";
        //public static string CourseDetails(string userId) => $"cart-{userId}";

    }
}
