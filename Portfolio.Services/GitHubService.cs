using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Octokit;

namespace Portfolio.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly IGitHubClient _client;

        public GitHubService(IGitHubClient client)
        {
            _client = client;
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            var currentUser = await _client.User.Current();
            var repositories = await _client.Repository.GetAllForUser(currentUser.Login);
            var portfolio = new List<PortfolioItem>();

            foreach (var repo in repositories)
            {
                portfolio.Add(new PortfolioItem
                {
                    Name = repo.Name,
                    Language = repo.Language ?? "Unknown",
                    Stars = repo.StargazersCount,
                    Url = repo.HtmlUrl,
                    LastCommit = repo.PushedAt?.DateTime ?? repo.UpdatedAt.DateTime,
                    PullRequestsCount = 0
                });
            }
            return portfolio;
        }

        public async Task<List<PortfolioItem>> SearchRepositoriesAsync(string? repoName = null, string? language = null, string? userName = null)
        {
            try
            {
                var term = string.IsNullOrWhiteSpace(repoName) ? "stars:>1" : repoName;
                var request = new SearchRepositoriesRequest(term);

                if (!string.IsNullOrWhiteSpace(language))
                {
                    if (Enum.TryParse(typeof(Language), language, true, out var result1))
                        request.Language = (Language)result1;
                }

                if (!string.IsNullOrWhiteSpace(userName)) request.User = userName;

                var result = await _client.Search.SearchRepo(request);

                return result.Items.Select(repo => new PortfolioItem
                {
                    Name = repo.Name,
                    Language = repo.Language ?? "Unknown",
                    Stars = repo.StargazersCount,
                    Url = repo.HtmlUrl,
                    LastCommit = repo.PushedAt?.DateTime ?? repo.UpdatedAt.DateTime,
                    PullRequestsCount = 0
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Search failed: {ex.Message}");
                return new List<PortfolioItem>();
            }
        }
    }
}