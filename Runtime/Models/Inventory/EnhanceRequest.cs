using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class EnhanceRequest
    {
        [JsonProperty("inventory_id")]
        public string InventoryId { get; set; }

        [JsonProperty("cost_currency")]
        public string CostCurrency { get; set; }

        [JsonProperty("cost_amount")]
        public long CostAmount { get; set; }
    }
}
