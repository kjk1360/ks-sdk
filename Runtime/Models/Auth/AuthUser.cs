using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class AuthUser
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("email")]
        public string Email { get; set; }

        [Key(2)]
        [JsonProperty("phone")]
        public string Phone { get; set; }

        [Key(3)]
        [JsonProperty("role")]
        public string Role { get; set; }

        [Key(4)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(5)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
