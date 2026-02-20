using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerProfile
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(2)]
        [JsonProperty("avatar_id")]
        public int AvatarId { get; set; }

        [Key(3)]
        [JsonProperty("level")]
        public int Level { get; set; }

        [Key(4)]
        [JsonProperty("exp")]
        public long Exp { get; set; }

        [Key(5)]
        [JsonProperty("tutorial_step")]
        public int TutorialStep { get; set; }

        [Key(6)]
        [JsonProperty("last_login")]
        public string LastLogin { get; set; }

        [Key(7)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(8)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
