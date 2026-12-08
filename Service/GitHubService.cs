using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Service
{
    public class GitHubService:IGitHubService
    {
        private readonly GithubSettings _settings;
        private readonly GitHubClient _client;

        public GitHubService(IOptions<GithubSettings> options)
        {
            _settings = options.Value;
            _client = new GitHubClient(new Octokit.ProductHeaderValue("Github-repo"));
            _client.Credentials = new Credentials(_settings.Token);
        }
        public async Task<List<RepositoryInfo>> GetPortfolio()
        {
            var repos = await _client.Repository.GetAllForCurrent();
            List<RepositoryInfo> list=new List<RepositoryInfo>();
            foreach (var repo in repos) {

                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login,repo.Name);
                var commits = await _client.Repository.Commit.GetAll(repo.Owner.Login, repo.Name);
                var pulls = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name, new PullRequestRequest { State = ItemStateFilter.All});
                list.Add(new RepositoryInfo{Name=repo.Name,
                    Stars=repo.StargazersCount,
                    Link=repo.Homepage,
                    Languages=languages.Select(s => s.Name).ToArray(),
                    LastCommit=commits.FirstOrDefault()?.Commit.Committer.Date,
                    PullRequests = pulls.Count
                });
            
            }
            return list;
        }
        public async Task<List<Repository>> SearchRepositories(string? name = null, string? language = null, string? user = null)
        {
            var request = String.IsNullOrEmpty(name)?new SearchRepositoriesRequest():new SearchRepositoriesRequest(name); 
            if (!String.IsNullOrEmpty(user))         
                request.User = user;
            if (Enum.TryParse < Language > (language, true, out var lang))
                request.Language = lang;
            var result = await _client.Search.SearchRepo(request);
            return result.Items.ToList();
        }
        public async Task<DateTimeOffset?> GetLastActivity()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed (_settings.User);
            return events.FirstOrDefault ()?.CreatedAt;
        }

    }
}
