using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class GachaModule
    {
        private const string Module = "gacha";
        private readonly ApiClient _api;

        public GachaModule(ApiClient api) => _api = api;

        /// <summary>Get all active gacha pools.</summary>
        public UniTask<List<GachaPool>> GetPoolsAsync()
        {
            return _api.GetAsync<List<GachaPool>>(Module, "/pools");
        }

        /// <summary>Get rarity and item rates for a specific pool.</summary>
        public UniTask<GachaPoolRates> GetPoolRatesAsync(string poolId)
        {
            return _api.GetAsync<GachaPoolRates>(Module, $"/pool/{poolId}/rates");
        }

        /// <summary>Get pity counters for all pools.</summary>
        public UniTask<List<PlayerGachaPity>> GetPityAsync()
        {
            return _api.GetAsync<List<PlayerGachaPity>>(Module, "/pity");
        }

        /// <summary>Perform a single gacha pull (blocking).</summary>
        public UniTask<GachaPullResult> PullAsync(string poolId)
        {
            return _api.PostAsync<GachaPullResult>(Module, "/pull", new { pool_id = poolId });
        }

        /// <summary>Perform a multi gacha pull (blocking).</summary>
        public UniTask<List<GachaPullResult>> PullMultiAsync(string poolId, int count = 10)
        {
            return _api.PostAsync<List<GachaPullResult>>(Module, "/pull-multi",
                new { pool_id = poolId, count });
        }

        /// <summary>Get pull history.</summary>
        public UniTask<List<GachaPullHistory>> GetHistoryAsync(int limit = 50, int offset = 0)
        {
            var query = new Dictionary<string, string>
            {
                ["limit"] = limit.ToString(),
                ["offset"] = offset.ToString()
            };
            return _api.GetAsync<List<GachaPullHistory>>(Module, "/history", query);
        }
    }
}
