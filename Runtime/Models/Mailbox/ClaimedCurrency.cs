using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ClaimedCurrency
    {
        [Key(0)]
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [Key(1)]
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [Key(2)]
        [JsonProperty("new_balance")]
        public long NewBalance { get; set; }
    }
}
