using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerCurrency
    {
        [Key(0)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(1)]
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [Key(2)]
        [JsonProperty("amount")]
        public long Amount { get; set; }

        [Key(3)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
