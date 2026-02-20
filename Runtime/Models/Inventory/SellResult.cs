using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class SellResult
    {
        [Key(0)]
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [Key(1)]
        [JsonProperty("total_price")]
        public long TotalPrice { get; set; }

        [Key(2)]
        [JsonProperty("new_balance")]
        public long NewBalance { get; set; }
    }
}
