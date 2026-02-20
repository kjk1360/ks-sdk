using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Kylin.GameSDK
{
    public class ApiClient
    {
        private readonly GameClientSettings _settings;
        private readonly TokenStorage _tokenStorage;

        public ApiClient(GameClientSettings settings, TokenStorage tokenStorage)
        {
            _settings = settings;
            _tokenStorage = tokenStorage;
        }

        public async UniTask<T> GetAsync<T>(string module, string path,
            Dictionary<string, string> queryParams = null)
        {
            var url = BuildUrl(module, path, queryParams);
            using var request = UnityWebRequest.Get(url);
            return await SendAsync<T>(request);
        }

        public async UniTask<T> PostAsync<T>(string module, string path, object body = null)
        {
            var url = BuildUrl(module, path);
            var json = body != null ? JsonConvert.SerializeObject(body) : "{}";
            using var request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            return await SendAsync<T>(request);
        }

        public async UniTask<T> PatchAsync<T>(string module, string path, object body = null)
        {
            var url = BuildUrl(module, path);
            var json = body != null ? JsonConvert.SerializeObject(body) : "{}";
            using var request = new UnityWebRequest(url, "PATCH");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            return await SendAsync<T>(request);
        }

        public async UniTask<T> DeleteAsync<T>(string module, string path)
        {
            var url = BuildUrl(module, path);
            using var request = UnityWebRequest.Delete(url);
            request.downloadHandler = new DownloadHandlerBuffer();
            return await SendAsync<T>(request);
        }

        private async UniTask<T> SendAsync<T>(UnityWebRequest request)
        {
            // Auth header
            var token = _tokenStorage.AccessToken;
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", $"Bearer {token}");
            }

            // Anon key
            request.SetRequestHeader("apikey", _settings.supabaseAnonKey);

            request.timeout = _settings.requestTimeoutSeconds;

            try
            {
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException)
            {
                // Will be handled below
            }

            var responseText = request.downloadHandler?.text;

            if (string.IsNullOrEmpty(responseText))
            {
                throw new GameException(
                    ErrorCode.InternalError,
                    $"Empty response from server (HTTP {request.responseCode})",
                    (int)request.responseCode);
            }

            var response = JsonConvert.DeserializeObject<ApiResponse<T>>(responseText);

            if (response == null)
            {
                throw new GameException(
                    ErrorCode.InternalError,
                    "Failed to deserialize server response",
                    (int)request.responseCode);
            }

            if (!response.Ok)
            {
                var error = response.Error ?? new ApiError
                {
                    Code = ErrorCode.InternalError,
                    Message = "Unknown error"
                };
                throw new GameException(error.Code, error.Message, (int)request.responseCode);
            }

            return response.Data;
        }

        private string BuildUrl(string module, string path,
            Dictionary<string, string> queryParams = null)
        {
            var baseUrl = _settings.GetFunctionsBaseUrl();
            var url = $"{baseUrl}/{module}{path}";

            if (queryParams != null && queryParams.Count > 0)
            {
                var sb = new StringBuilder(url);
                sb.Append('?');
                var first = true;
                foreach (var kv in queryParams)
                {
                    if (!first) sb.Append('&');
                    sb.Append(Uri.EscapeDataString(kv.Key));
                    sb.Append('=');
                    sb.Append(Uri.EscapeDataString(kv.Value));
                    first = false;
                }
                url = sb.ToString();
            }

            return url;
        }
    }
}
