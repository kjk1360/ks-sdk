using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildMemberProfile
    {
        [Key(0)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(1)]
        [JsonProperty("avatar_id")]
        public int AvatarId { get; set; }

        [Key(2)]
        [JsonProperty("level")]
        public int Level { get; set; }
    }
}
