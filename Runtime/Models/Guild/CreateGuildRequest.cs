using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class CreateGuildRequest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("is_public", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPublic { get; set; }

        [JsonProperty("min_level", NullValueHandling = NullValueHandling.Ignore)]
        public int? MinLevel { get; set; }
    }
}
