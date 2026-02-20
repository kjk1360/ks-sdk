using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace Kylin.GameSDK.Models
{
    [MessagePackObject]
    public class PlayerMailDetail
    {
        [Key(0)]
        [JsonProperty("id")]
        public string Id { get; set; }

        [Key(1)]
        [JsonProperty("player_id")]
        public string PlayerId { get; set; }

        [Key(2)]
        [JsonProperty("mail_type")]
        public string MailType { get; set; }

        [Key(3)]
        [JsonProperty("sender_name")]
        public string SenderName { get; set; }

        [Key(4)]
        [JsonProperty("title")]
        public string Title { get; set; }

        [Key(5)]
        [JsonProperty("body")]
        public string Body { get; set; }

        [Key(6)]
        [JsonProperty("is_read")]
        public bool IsRead { get; set; }

        [Key(7)]
        [JsonProperty("is_claimed")]
        public bool IsClaimed { get; set; }

        [Key(8)]
        [JsonProperty("has_attachments")]
        public bool HasAttachments { get; set; }

        [Key(9)]
        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        [Key(10)]
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [Key(11)]
        [JsonProperty("attachments")]
        public List<MailAttachment> Attachments { get; set; }
    }
}
