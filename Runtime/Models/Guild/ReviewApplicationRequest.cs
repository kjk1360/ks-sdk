using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    public class ReviewApplicationRequest
    {
        [JsonProperty("application_id")]
        public string ApplicationId { get; set; }

        [JsonProperty("accept")]
        public bool Accept { get; set; }
    }
}
