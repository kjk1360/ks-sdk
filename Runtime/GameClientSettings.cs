using UnityEngine;

namespace Kylin.GameSDK
{
    [CreateAssetMenu(fileName = "GameClientSettings", menuName = "Kylin/Game SDK Settings")]
    public class GameClientSettings : ScriptableObject
    {
        [Header("Supabase Connection")]
        [Tooltip("Supabase project URL (e.g. https://xxxx.supabase.co)")]
        public string supabaseUrl = "";

        [Tooltip("Supabase anon (public) key")]
        public string supabaseAnonKey = "";

        [Header("Edge Functions")]
        [Tooltip("Base URL for Edge Functions. Leave empty to auto-derive from supabaseUrl.")]
        public string functionsBaseUrl = "";

        [Header("Timeouts")]
        [Tooltip("Default request timeout in seconds")]
        public int requestTimeoutSeconds = 30;

        [Header("Auth")]
        [Tooltip("Auto-refresh token before expiry")]
        public bool autoRefreshToken = true;

        public string GetFunctionsBaseUrl()
        {
            if (!string.IsNullOrEmpty(functionsBaseUrl))
                return functionsBaseUrl.TrimEnd('/');

            return supabaseUrl.TrimEnd('/') + "/functions/v1";
        }

        public string GetAuthUrl()
        {
            return supabaseUrl.TrimEnd('/') + "/auth/v1";
        }
    }
}
