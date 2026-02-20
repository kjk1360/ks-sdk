using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class SellRequest
    {
        [JsonProperty("inventory_id")]
        public string InventoryId { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }
}
