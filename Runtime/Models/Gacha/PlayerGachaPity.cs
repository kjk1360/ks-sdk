using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerGachaPity
    {
        [Key(0)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(1)]
        [JsonProperty("pool_id")]
        public string PoolId { get; set; }

        [Key(2)]
        [JsonProperty("pity_counter")]
        public int PityCounter { get; set; }

        [Key(3)]
        [JsonProperty("last_legendary_at")]
        public string LastLegendaryAt { get; set; }
    }
}
