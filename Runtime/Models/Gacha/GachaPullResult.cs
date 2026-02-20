using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaPullResult
    {
        [Key(0)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(1)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [Key(2)]
        [JsonProperty("is_pity_hit")]
        public bool IsPityHit { get; set; }

        [Key(3)]
        [JsonProperty("pity_counter")]
        public int PityCounter { get; set; }

        [Key(4)]
        [JsonProperty("inventory_entry_id")]
        public string InventoryEntryId { get; set; }
    }
}
