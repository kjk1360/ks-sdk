using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildMember
    {
        [Key(0)]
        [JsonProperty("guild_id")]
        public string GuildId { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("role")]
        public string Role { get; set; }

        [Key(3)]
        [JsonProperty("joined_at")]
        public string JoinedAt { get; set; }

        [Key(4)]
        [JsonProperty("player_profiles")]
        public GuildMemberProfile PlayerProfile { get; set; }
    }
}
