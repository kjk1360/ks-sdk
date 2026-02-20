using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class UnreadCount
    {
        [Key(0)]
        [JsonProperty("unread_count")]
        public int Count { get; set; }
    }
}
