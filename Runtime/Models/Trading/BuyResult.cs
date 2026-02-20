using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class BuyResult
    {
        [Key(0)]
        [JsonProperty("trade_id")]
        public string TradeId { get; set; }

        [Key(1)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(2)]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [Key(3)]
        [JsonProperty("price_paid")]
        public long PricePaid { get; set; }

        [Key(4)]
        [JsonProperty("tax")]
        public long Tax { get; set; }

        [Key(5)]
        [JsonProperty("buyer_new_balance")]
        public long BuyerNewBalance { get; set; }

        [Key(6)]
        [JsonProperty("inventory_entry_id")]
        public string InventoryEntryId { get; set; }
    }
}
