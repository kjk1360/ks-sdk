using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;
using Newtonsoft.Json.Linq;

namespace Kylin.GameSDK.Modules
{
    public class CoreModule
    {
        private const string Module = "core";
        private readonly ApiClient _api;

        public CoreModule(ApiClient api) => _api = api;

        /// <summary>Get the current player's profile.</summary>
        public UniTask<PlayerProfile> GetProfileAsync()
        {
            return _api.GetAsync<PlayerProfile>(Module, "/profile");
        }

        /// <summary>Update display name and/or avatar.</summary>
        public UniTask<PlayerProfile> UpdateProfileAsync(string displayName = null, int? avatarId = null)
        {
            var body = new UpdateProfileRequest
            {
                DisplayName = displayName,
                AvatarId = avatarId
            };
            return _api.PatchAsync<PlayerProfile>(Module, "/profile", body);
        }

        /// <summary>Get server UTC time.</summary>
        public UniTask<ServerTime> GetServerTimeAsync()
        {
            return _api.GetAsync<ServerTime>(Module, "/server-time");
        }

        /// <summary>Get all server config entries.</summary>
        public UniTask<List<ServerConfig>> GetConfigAsync()
        {
            return _api.GetAsync<List<ServerConfig>>(Module, "/config");
        }

        /// <summary>Add experience points to the player.</summary>
        public UniTask<PlayerProfile> AddExpAsync(long exp)
        {
            return _api.PostAsync<PlayerProfile>(Module, "/add-exp", new { exp });
        }
    }
}
