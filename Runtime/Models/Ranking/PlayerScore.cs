using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerScore
    {
        [Key(0)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(1)]
        [JsonProperty("leaderboard_id")]
        public string LeaderboardId { get; set; }

        [Key(2)]
        [JsonProperty("score")]
        public long Score { get; set; }

        [Key(3)]
        [JsonProperty("metadata")]
        public JToken Metadata { get; set; }

        [Key(4)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
