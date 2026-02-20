using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildListResult
    {
        [Key(0)]
        [JsonProperty("guilds")]
        public List<Guild> Guilds { get; set; }

        [Key(1)]
        [JsonProperty("total")]
        public int? Total { get; set; }

        [Key(2)]
        [JsonProperty("page")]
        public int Page { get; set; }

        [Key(3)]
        [JsonProperty("limit")]
        public int Limit { get; set; }
    }
}
