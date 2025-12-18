using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public interface IGitHubService
    {
        Task<List<PortfolioItem>> GetPortfolioAsync();
        Task<List<PortfolioItem>> SearchRepositoriesAsync(string repoName = null, string language = null, string userName = null);
    }
}
