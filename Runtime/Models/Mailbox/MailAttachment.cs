using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class MailAttachment
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("mail_id")]
        public string MailId { get; set; }

        [Key(2)]
        [JsonProperty("attachment_type")]
        public string AttachmentType { get; set; }

        [Key(3)]
        [JsonProperty("item_id")]
        public string ItemId { get; set; }

        [Key(4)]
        [JsonProperty("item_quantity")]
        public int? ItemQuantity { get; set; }

        [Key(5)]
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [Key(6)]
        [JsonProperty("currency_amount")]
        public long? CurrencyAmount { get; set; }
    }
}
