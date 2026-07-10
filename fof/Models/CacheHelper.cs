// Add new file: CacheHelper.cs in Models folder
using System;
using System.Web;
using System.Runtime.Caching;

namespace fof.Models
{
    public static class CacheHelper
    {
        // Cache mein store karne ke liye (Session ki jagah)
        public static void SetSearchResult(string searchId, IAsyncResult asyncResult)
        {
            var cache = MemoryCache.Default;
            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(30) // 30 minutes expiry
            };
            cache.Set($"FlightResult_{searchId}", asyncResult, policy);
        }

        // Cache se retrieve karne ke liye
        public static IAsyncResult GetSearchResult(string searchId)
        {
            var cache = MemoryCache.Default;
            return cache.Get($"FlightResult_{searchId}") as IAsyncResult;
        }

        // Cache remove karne ke liye
        public static void RemoveSearchResult(string searchId)
        {
            var cache = MemoryCache.Default;
            cache.Remove($"FlightResult_{searchId}");
        }

        // Search details cache karne ke liye
        public static void SetSearchDetails(string searchId, object searchDetails)
        {
            var cache = MemoryCache.Default;
            var policy = new CacheItemPolicy
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(30)
            };
            cache.Set($"SearchDetails_{searchId}", searchDetails, policy);
        }

        public static object GetSearchDetails(string searchId)
        {
            var cache = MemoryCache.Default;
            return cache.Get($"SearchDetails_{searchId}");
        }
    }
}