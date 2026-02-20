using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class LeaderboardResult
    {
        [Key(0)]
        [JsonProperty("leaderboard_id")]
        public string LeaderboardId { get; set; }

        [Key(1)]
        [JsonProperty("rankings")]
        public List<RankingEntry> Rankings { get; set; }

        [Key(2)]
        [JsonProperty("limit")]
        public int Limit { get; set; }

        [Key(3)]
        [JsonProperty("offset")]
        public int Offset { get; set; }
    }
}
