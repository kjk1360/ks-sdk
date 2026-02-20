using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class CurrencyType
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(2)]
        [JsonProperty("icon_id")]
        public string IconId { get; set; }

        [Key(3)]
        [JsonProperty("max_amount")]
        public long MaxAmount { get; set; }

        [Key(4)]
        [JsonProperty("is_premium")]
        public bool IsPremium { get; set; }

        [Key(5)]
        [JsonProperty("sort_order")]
        public int SortOrder { get; set; }

        [Key(6)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
