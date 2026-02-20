using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class MarketplaceListing
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }

        [Key(2)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(3)]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [Key(4)]
        [JsonProperty("price_currency")]
        public string PriceCurrency { get; set; }

        [Key(5)]
        [JsonProperty("price_amount")]
        public long PriceAmount { get; set; }

        [Key(6)]
        [JsonProperty("status")]
        public string Status { get; set; }

        [Key(7)]
        [JsonProperty("enhance_level")]
        public int EnhanceLevel { get; set; }

        [Key(8)]
        [JsonProperty("custom_data")]
        public JToken CustomData { get; set; }

        [Key(9)]
        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        [Key(10)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(11)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
