using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolio();
        Task<List<Repository>> SearchRepositories(string? name=null, string? language=null, string? user=null);
        Task<DateTimeOffset?> GetLastActivity();
    }
}
