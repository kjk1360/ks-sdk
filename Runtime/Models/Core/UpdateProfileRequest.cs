using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class UpdateProfileRequest
    {
        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        [JsonProperty("avatar_id", NullValueHandling = NullValueHandling.Ignore)]
        public int? AvatarId { get; set; }
    }
}
