using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class RankingEntry
    {
        [Key(0)]
        [JsonProperty("leaderboard_id")]
        public string LeaderboardId { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(3)]
        [JsonProperty("score")]
        public long Score { get; set; }

        [Key(4)]
        [JsonProperty("metadata")]
        public JToken Metadata { get; set; }

        [Key(5)]
        [JsonProperty("rank")]
        public long Rank { get; set; }
    }
}
