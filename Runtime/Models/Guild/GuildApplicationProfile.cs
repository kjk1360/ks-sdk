using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GuildApplicationProfile
    {
        [Key(0)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }
    }
}
