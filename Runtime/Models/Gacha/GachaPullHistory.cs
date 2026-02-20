using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaPullHistory
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("pool_id")]
        public string PoolId { get; set; }

        [Key(3)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(4)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [Key(5)]
        [JsonProperty("pity_count")]
        public int PityCount { get; set; }

        [Key(6)]
        [JsonProperty("is_pity_hit")]
        public bool IsPityHit { get; set; }

        [Key(7)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
