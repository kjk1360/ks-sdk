using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK
{
    [MessagePackObject]
    public class ApiResponse<T>
    {
        [Key(0)]
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [Key(1)]
        [JsonProperty("data")]
        public T Data { get; set; }

        [Key(2)]
        [JsonProperty("error")]
        public ApiError Error { get; set; }
    }

    [MessagePackObject]
    public class ApiResponse
    {
        [Key(0)]
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [Key(1)]
        [JsonProperty("error")]
        public ApiError Error { get; set; }
    }
}
