using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerRank
    {
        [Key(0)]
        [JsonProperty("rank")]
        public long Rank { get; set; }

        [Key(1)]
        [JsonProperty("score")]
        public long Score { get; set; }

        [Key(2)]
        [JsonProperty("total_players")]
        public long TotalPlayers { get; set; }
    }
}
