using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class GuildModule
    {
        private const string Module = "guild";
        private readonly ApiClient _api;

        public GuildModule(ApiClient api) => _api = api;

        /// <summary>List guilds with optional search.</summary>
        public UniTask<GuildListResult> ListAsync(int page = 1, int limit = 20, string search = null)
        {
            var query = new Dictionary<string, string>
            {
                ["page"] = page.ToString(),
                ["limit"] = limit.ToString()
            };
            if (!string.IsNullOrEmpty(search))
                query["search"] = search;

            return _api.GetAsync<GuildListResult>(Module, "/list", query);
        }

        /// <summary>Get the current player's guild membership.</summary>
        public UniTask<GuildMembership> GetMyGuildAsync()
        {
            return _api.GetAsync<GuildMembership>(Module, "/my");
        }

        /// <summary>Get guild detail with members.</summary>
        public UniTask<GuildDetail> GetGuildAsync(string guildId)
        {
            return _api.GetAsync<GuildDetail>(Module, $"/{guildId}");
        }

        /// <summary>Get pending applications for the current guild (leader only).</summary>
        public UniTask<List<GuildApplication>> GetApplicationsAsync()
        {
            return _api.GetAsync<List<GuildApplication>>(Module, "/applications");
        }

        /// <summary>Create a new guild.</summary>
        public UniTask<Guild> CreateAsync(string name, string description = null,
            bool? isPublic = null, int? minLevel = null)
        {
            var body = new CreateGuildRequest
            {
                Name = name,
                Description = description,
                IsPublic = isPublic,
                MinLevel = minLevel
            };
            return _api.PostAsync<Guild>(Module, "/create", body);
        }

        /// <summary>Join a public guild directly.</summary>
        public UniTask<GuildMember> JoinAsync(string guildId)
        {
            return _api.PostAsync<GuildMember>(Module, "/join", new { guild_id = guildId });
        }

        /// <summary>Apply to a private guild.</summary>
        public UniTask<GuildApplication> ApplyAsync(string guildId, string message = null)
        {
            return _api.PostAsync<GuildApplication>(Module, "/apply",
                new { guild_id = guildId, message });
        }

        /// <summary>Accept or reject a guild application (leader/officer).</summary>
        public UniTask<GuildApplication> ReviewApplicationAsync(string applicationId, bool accept)
        {
            var body = new ReviewApplicationRequest
            {
                ApplicationId = applicationId,
                Accept = accept
            };
            return _api.PostAsync<GuildApplication>(Module, "/review-application", body);
        }

        /// <summary>Leave the current guild.</summary>
        public UniTask<bool> LeaveAsync()
        {
            return _api.PostAsync<bool>(Module, "/leave");
        }

        /// <summary>Disband the current guild (leader only).</summary>
        public UniTask<bool> DisbandAsync()
        {
            return _api.PostAsync<bool>(Module, "/disband");
        }
    }
}
