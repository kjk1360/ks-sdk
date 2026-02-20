using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaRarityRate
    {
        [Key(0)]
        [JsonProperty("pool_id")]
        public string PoolId { get; set; }

        [Key(1)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [Key(2)]
        [JsonProperty("weight")]
        public int Weight { get; set; }
    }
}
