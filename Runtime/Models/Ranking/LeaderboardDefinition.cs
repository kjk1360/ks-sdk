using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class LeaderboardDefinition
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(2)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Key(3)]
        [JsonProperty("sort_order")]
        public string SortOrder { get; set; }

        [Key(4)]
        [JsonProperty("reset_period")]
        public string ResetPeriod { get; set; }

        [Key(5)]
        [JsonProperty("season")]
        public int Season { get; set; }

        [Key(6)]
        [JsonProperty("is_active")]
        public bool IsActive { get; set; }

        [Key(7)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
