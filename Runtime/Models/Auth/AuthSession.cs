using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class AuthSession
    {
        [Key(0)]
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [Key(1)]
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [Key(2)]
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [Key(3)]
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [Key(4)]
        [JsonProperty("expires_at")]
        public long ExpiresAt { get; set; }

        [Key(5)]
        [JsonProperty("user")]
        public AuthUser User { get; set; }
    }
}
