using Microsoft.Extensions.Caching.Memory;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Service
{
    public class CachedGitHubService:IGitHubService
    {
        private readonly IGitHubService _igitHubService;
        private readonly IMemoryCache _memoryCache;
        public CachedGitHubService(IGitHubService igitHubService, IMemoryCache memoryCache)
        {
            _igitHubService = igitHubService;
            _memoryCache = memoryCache;
        }
        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var lastActivity = await _igitHubService.GetLastActivity();
            if (_memoryCache.TryGetValue("Portfolio", out List<RepositoryInfo> portfolio)
                && _memoryCache.TryGetValue("FetchedAt", out DateTimeOffset fetchedAt)
                && (lastActivity == null ||  lastActivity<fetchedAt ))
                return portfolio;
            var now = DateTimeOffset.UtcNow;
            portfolio = await _igitHubService.GetPortfolio();
            _memoryCache.Set("Portfolio", portfolio, TimeSpan.FromMinutes(2));
            _memoryCache.Set("FetchedAt", now, TimeSpan.FromMinutes(2));

            return portfolio;
        }

        public Task<List<Repository>> SearchRepositories(string? name = null, string? language = null, string? user = null)
        {
            return _igitHubService.SearchRepositories(name,language,user);
        }
        public Task<DateTimeOffset?> GetLastActivity()
        {
            return _igitHubService.GetLastActivity();
        }
    }
}
