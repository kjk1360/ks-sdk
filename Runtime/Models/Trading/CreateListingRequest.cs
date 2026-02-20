using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class CreateListingRequest
    {
        [JsonProperty("inventory_id")]
        public string InventoryId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("price_currency")]
        public string PriceCurrency { get; set; }

        [JsonProperty("price_amount")]
        public long PriceAmount { get; set; }

        [JsonProperty("expires_in_hours", NullValueHandling = NullValueHandling.Ignore)]
        public int? ExpiresInHours { get; set; }
    }
}
