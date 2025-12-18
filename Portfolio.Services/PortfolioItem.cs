using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;



    namespace Portfolio.Services
    {
        public class PortfolioItem
        {
            public string Name { get; set; }
            public string Language { get; set; }
            public int Stars { get; set; }
            public int PullRequestsCount { get; set; }
            public DateTime LastCommit { get; set; }
            public string Url { get; set; }
        }
    }
