using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerInventoryItem
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(3)]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [Key(4)]
        [JsonProperty("enhance_level")]
        public int EnhanceLevel { get; set; }

        [Key(5)]
        [JsonProperty("custom_data")]
        public JToken CustomData { get; set; }

        [Key(6)]
        [JsonProperty("acquired_at")]
        public string AcquiredAt { get; set; }

        [Key(7)]
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }

        [Key(8)]
        [JsonProperty("item")]
        public ItemInfo Item { get; set; }
    }
}
