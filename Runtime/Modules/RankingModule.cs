using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Modules
{
    public class RankingModule
    {
        private const string Module = "ranking";
        private readonly ApiClient _api;

        public RankingModule(ApiClient api) => _api = api;

        /// <summary>Get all active leaderboard definitions.</summary>
        public UniTask<List<LeaderboardDefinition>> GetLeaderboardsAsync()
        {
            return _api.GetAsync<List<LeaderboardDefinition>>(Module, "/leaderboards");
        }

        /// <summary>Get top rankings for a leaderboard.</summary>
        public UniTask<LeaderboardResult> GetRankingsAsync(
            string leaderboardId, int limit = 100, int offset = 0)
        {
            var query = new Dictionary<string, string>
            {
                ["limit"] = limit.ToString(),
                ["offset"] = offset.ToString()
            };
            return _api.GetAsync<LeaderboardResult>(Module, $"/{leaderboardId}", query);
        }

        /// <summary>Get the current player's rank in a leaderboard.</summary>
        public UniTask<PlayerRank> GetMyRankAsync(string leaderboardId)
        {
            return _api.GetAsync<PlayerRank>(Module, $"/{leaderboardId}/my-rank");
        }

        /// <summary>Submit a score to a leaderboard.</summary>
        public UniTask<PlayerScore> SubmitScoreAsync(
            string leaderboardId, long score, JToken metadata = null)
        {
            var body = new SubmitScoreRequest
            {
                LeaderboardId = leaderboardId,
                Score = score,
                Metadata = metadata
            };
            return _api.PostAsync<PlayerScore>(Module, "/submit", body);
        }
    }
}
