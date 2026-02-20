using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildDetail
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("name")]
        public string Name { get; set; }

        [Key(2)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Key(3)]
        [JsonProperty("leader_id")]
        public string LeaderId { get; set; }

        [Key(4)]
        [JsonProperty("icon_id")]
        public string IconId { get; set; }

        [Key(5)]
        [JsonProperty("max_members")]
        public int MaxMembers { get; set; }

        [Key(6)]
        [JsonProperty("member_count")]
        public int MemberCount { get; set; }

        [Key(7)]
        [JsonProperty("is_public")]
        public bool IsPublic { get; set; }

        [Key(8)]
        [JsonProperty("min_level")]
        public int MinLevel { get; set; }

        [Key(9)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(10)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }

        [Key(11)]
        [JsonProperty("guild_members")]
        public List<GuildMember> Members { get; set; }
    }
}
