using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaPoolRates
    {
        [Key(0)]
        [JsonProperty("rarity_rates")]
        public List<GachaRarityRate> RarityRates { get; set; }

        [Key(1)]
        [JsonProperty("item_rates")]
        public List<GachaRate> ItemRates { get; set; }
    }
}
