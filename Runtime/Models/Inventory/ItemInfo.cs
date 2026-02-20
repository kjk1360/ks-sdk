using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ItemInfo
    {
        [Key(0)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(1)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }
    }
}
