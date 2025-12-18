using Microsoft.Extensions.Caching.Memory;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;
        private readonly IGitHubClient _client;

        private const string CacheKey = "PortfolioData";
        private const string LastFetchTimeKey = "LastFetchTime";

        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache, IGitHubClient client)
        {
            _innerService = innerService;
            _cache = cache;
            _client = client;
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            var user = await _client.User.Current();

            var apiOptions = new ApiOptions { PageSize = 1, PageCount = 1 };
            var events = await _client.Activity.Events.GetAllUserPerformed(user.Login, apiOptions);

            var latestEvent = events.FirstOrDefault();

            bool shouldRefresh = false;

            if (latestEvent != null && _cache.TryGetValue(LastFetchTimeKey, out DateTimeOffset lastFetchTime))
            {
                if (latestEvent.CreatedAt > lastFetchTime)
                {
                    _cache.Remove(CacheKey);
                    shouldRefresh = true;
                }
            }

            if (!shouldRefresh && _cache.TryGetValue(CacheKey, out List<PortfolioItem> cachedPortfolio))
            {
                return cachedPortfolio;
            }

            var freshPortfolio = await _innerService.GetPortfolioAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

            _cache.Set(CacheKey, freshPortfolio, cacheOptions);

            _cache.Set(LastFetchTimeKey, DateTimeOffset.UtcNow);

            return freshPortfolio;
        }

        public Task<List<PortfolioItem>> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        {
            return _innerService.SearchRepositoriesAsync(repoName, language, userName);
        }
    }
}