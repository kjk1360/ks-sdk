using MessagePack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class ItemDefinition
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [Key(2)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Key(3)]
        [JsonProperty("category")]
        public string Category { get; set; }

        [Key(4)]
        [JsonProperty("rarity")]
        public string Rarity { get; set; }

        [Key(5)]
        [JsonProperty("max_stack")]
        public int MaxStack { get; set; }

        [Key(6)]
        [JsonProperty("sell_currency")]
        public string SellCurrency { get; set; }

        [Key(7)]
        [JsonProperty("sell_price")]
        public long SellPrice { get; set; }

        [Key(8)]
        [JsonProperty("is_tradable")]
        public bool IsTradable { get; set; }

        [Key(9)]
        [JsonProperty("icon_id")]
        public string IconId { get; set; }

        [Key(10)]
        [JsonProperty("metadata")]
        public JToken Metadata { get; set; }

        [Key(11)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
