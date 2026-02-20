using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ServerTime
    {
        [Key(0)]
        [JsonProperty("server_time")]
        public string ServerTimeUtc { get; set; }
    }
}
