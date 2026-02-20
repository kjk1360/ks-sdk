using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ClaimResult
    {
        [Key(0)]
        [JsonProperty("mail_id")]
        public string MailId { get; set; }

        [Key(1)]
        [JsonProperty("claimed_items")]
        public List<ClaimedItem> ClaimedItems { get; set; }

        [Key(2)]
        [JsonProperty("claimed_currencies")]
        public List<ClaimedCurrency> ClaimedCurrencies { get; set; }
    }
}
