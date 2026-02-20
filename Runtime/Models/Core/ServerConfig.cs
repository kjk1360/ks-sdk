using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ServerConfig
    {
        [Key(0)]
        [JsonProperty("key")]
        public string Key { get; set; }

        [Key(1)]
        [JsonProperty("value")]
        public JToken Value { get; set; }

        [Key(2)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Key(3)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
