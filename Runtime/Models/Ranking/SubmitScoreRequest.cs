using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    public class SubmitScoreRequest
    {
        [JsonProperty("leaderboard_id")]
        public string LeaderboardId { get; set; }

        [JsonProperty("score")]
        public long Score { get; set; }

        [JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)]
        public JToken Metadata { get; set; }
    }
}
