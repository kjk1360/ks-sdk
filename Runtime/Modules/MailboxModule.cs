using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class MailboxModule
    {
        private const string Module = "mailbox";
        private readonly ApiClient _api;

        public MailboxModule(ApiClient api) => _api = api;

        /// <summary>List mail with optional filters.</summary>
        public UniTask<List<PlayerMail>> ListAsync(
            int limit = 50, int offset = 0, bool unreadOnly = false)
        {
            var query = new Dictionary<string, string>
            {
                ["limit"] = limit.ToString(),
                ["offset"] = offset.ToString()
            };
            if (unreadOnly)
                query["unread_only"] = "true";

            return _api.GetAsync<List<PlayerMail>>(Module, "/list", query);
        }

        /// <summary>Get unread mail count.</summary>
        public UniTask<UnreadCount> GetUnreadCountAsync()
        {
            return _api.GetAsync<UnreadCount>(Module, "/unread-count");
        }

        /// <summary>Get mail detail (also marks as read).</summary>
        public UniTask<PlayerMailDetail> GetMailAsync(string mailId)
        {
            return _api.GetAsync<PlayerMailDetail>(Module, $"/{mailId}");
        }

        /// <summary>Claim attachments from a single mail.</summary>
        public UniTask<ClaimResult> ClaimAsync(string mailId)
        {
            return _api.PostAsync<ClaimResult>(Module, "/claim", new { mail_id = mailId });
        }

        /// <summary>Claim attachments from all unclaimed mails.</summary>
        public UniTask<List<ClaimResult>> ClaimAllAsync()
        {
            return _api.PostAsync<List<ClaimResult>>(Module, "/claim-all");
        }
    }
}
