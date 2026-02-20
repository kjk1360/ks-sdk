using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class TradeHistory
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("listing_id")]
        public string ListingId { get; set; }

        [Key(2)]
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }

        [Key(3)]
        [JsonProperty("buyer_id")]
        public string BuyerId { get; set; }

        [Key(4)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(5)]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [Key(6)]
        [JsonProperty("price_currency")]
        public string PriceCurrency { get; set; }

        [Key(7)]
        [JsonProperty("price_amount")]
        public long PriceAmount { get; set; }

        [Key(8)]
        [JsonProperty("tax_amount")]
        public long TaxAmount { get; set; }

        [Key(9)]
        [JsonProperty("seller_proceeds")]
        public long SellerProceeds { get; set; }

        [Key(10)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
