using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ClaimedItem
    {
        [Key(0)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(1)]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [Key(2)]
        [JsonProperty("inventory_entry_id")]
        public string InventoryEntryId { get; set; }
    }
}
