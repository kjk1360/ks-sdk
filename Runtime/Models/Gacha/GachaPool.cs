using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class GachaPool
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("name")]
        public string Name { get; set; }

        [Key(2)]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Key(3)]
        [JsonProperty("cost_currency")]
        public string CostCurrency { get; set; }

        [Key(4)]
        [JsonProperty("cost_amount")]
        public long CostAmount { get; set; }

        [Key(5)]
        [JsonProperty("cost_amount_10")]
        public long CostAmount10 { get; set; }

        [Key(6)]
        [JsonProperty("pity_threshold")]
        public int PityThreshold { get; set; }

        [Key(7)]
        [JsonProperty("soft_pity_start")]
        public int SoftPityStart { get; set; }

        [Key(8)]
        [JsonProperty("soft_pity_rate_bonus")]
        public float SoftPityRateBonus { get; set; }

        [Key(9)]
        [JsonProperty("is_active")]
        public bool IsActive { get; set; }

        [Key(10)]
        [JsonProperty("starts_at")]
        public string StartsAt { get; set; }

        [Key(11)]
        [JsonProperty("ends_at")]
        public string EndsAt { get; set; }

        [Key(12)]
        [JsonProperty("banner_image_id")]
        public string BannerImageId { get; set; }

        [Key(13)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }
}
