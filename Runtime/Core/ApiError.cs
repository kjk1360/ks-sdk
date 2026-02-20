using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK
{
    [MessagePackObject]
    public class ApiError
    {
        [Key(0)]
        [JsonProperty("code")]
        public string Code { get; set; }

        [Key(1)]
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
