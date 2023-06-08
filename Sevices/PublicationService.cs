using Instagram.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace Instagram.Sevices
{
    public class PublicationService
    {
        private InstagramContext _context;
        private IMemoryCache _memoryCache;

        public PublicationService(InstagramContext context, IMemoryCache memoryCache)
        {
            _context = context;
            _memoryCache = memoryCache;
        }

        public List<Publication?> GetPublication(int userIdCheck)
        {
            if (!_memoryCache.TryGetValue(userIdCheck, out List<Publication?> publication))
            {
                List<int?> subscriptionsUsers = _context.Subscriptions.Where(s => s.CheckUserId == userIdCheck).Select(p => p.SubscriptionUserId).ToList();

                publication = _context.Publications.Where(x => subscriptionsUsers.Contains(x.UserId)).OrderByDescending(s => s.CreateDate).ToList();

                if (publication != null)
                {
                    Console.WriteLine("Из базыданных");
                    _memoryCache.Set(userIdCheck, publication, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)});
                }
            }
            else
            {
                Console.WriteLine("Из кэша");
            }
            return publication;
        }
    }
}
