using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaRate
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("pool_id")]
        public string PoolId { get; set; }

        [Key(2)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(3)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [Key(4)]
        [JsonProperty("weight")]
        public int Weight { get; set; }

        [Key(5)]
        [JsonProperty("is_featured")]
        public bool IsFeatured { get; set; }

        [Key(6)]
        [JsonProperty("item")]
        public ItemInfo Item { get; set; }
    }
}
