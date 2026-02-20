using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class CurrencyTransaction
    {
        [Key(0)]
        [JsonProperty("id")]
        public long Id { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [Key(3)]
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [Key(4)]
        [JsonProperty("balance_after")]
        public long BalanceAfter { get; set; }

        [Key(5)]
        [JsonProperty("reason")]
        public string Reason { get; set; }

        [Key(6)]
        [JsonProperty("reference_id")]
        public string ReferenceId { get; set; }

        [Key(7)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
