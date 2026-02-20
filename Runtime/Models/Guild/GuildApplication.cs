using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildApplication
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("guild_id")]
        public string GuildId { get; set; }

        [Key(2)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(3)]
        [JsonProperty("message")]
        public string Message { get; set; }

        [Key(4)]
        [JsonProperty("status")]
        public string Status { get; set; }

        [Key(5)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(6)]
        [JsonProperty("reviewed_by")]
        public string ReviewedBy { get; set; }

        [Key(7)]
        [JsonProperty("reviewed_at")]
        public string ReviewedAt { get; set; }

        [Key(8)]
        [JsonProperty("player_profiles")]
        public GuildApplicationProfile PlayerProfile { get; set; }
    }
}
