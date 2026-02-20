using System;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK
{
    public class AuthManager
    {
        private readonly GameClientSettings _settings;
        private readonly TokenStorage _tokenStorage;
        private AuthSession _currentSession;

        public bool IsLoggedIn => _currentSession != null && !string.IsNullOrEmpty(_tokenStorage.AccessToken);
        public AuthSession CurrentSession => _currentSession;
        public string UserId => _currentSession?.User?.Id;

        public AuthManager(GameClientSettings settings, TokenStorage tokenStorage)
        {
            _settings = settings;
            _tokenStorage = tokenStorage;
        }

        public async UniTask<AuthSession> SignUpAsync(string email, string password)
        {
            var body = new { email, password };
            var session = await AuthPostAsync<AuthSession>("/signup", body);
            StoreSession(session);
            return session;
        }

        public async UniTask<AuthSession> LoginAsync(string email, string password)
        {
            var body = new { email, password, grant_type = "password" };
            var session = await AuthPostAsync<AuthSession>("/token?grant_type=password", body);
            StoreSession(session);
            return session;
        }

        public async UniTask<AuthSession> LoginWithOtpAsync(string email)
        {
            var body = new { email };
            await AuthPostRawAsync("/otp", body);
            return null;
        }

        public async UniTask<AuthSession> VerifyOtpAsync(string email, string token)
        {
            var body = new { email, token, type = "email" };
            var session = await AuthPostAsync<AuthSession>("/verify", body);
            StoreSession(session);
            return session;
        }

        public async UniTask<AuthSession> RefreshSessionAsync()
        {
            var refreshToken = _tokenStorage.RefreshToken;
            if (string.IsNullOrEmpty(refreshToken))
                throw new GameException(ErrorCode.Unauthorized, "No refresh token available");

            var body = new { refresh_token = refreshToken };
            var session = await AuthPostAsync<AuthSession>("/token?grant_type=refresh_token", body);
            StoreSession(session);
            return session;
        }

        public async UniTask<bool> RestoreSessionAsync()
        {
            if (!_tokenStorage.HasSession)
                return false;

            try
            {
                await RefreshSessionAsync();
                return true;
            }
            catch
            {
                _tokenStorage.Clear();
                _currentSession = null;
                return false;
            }
        }

        public async UniTask LogoutAsync()
        {
            try
            {
                var token = _tokenStorage.AccessToken;
                if (!string.IsNullOrEmpty(token))
                {
                    var url = _settings.GetAuthUrl() + "/logout";
                    using var request = new UnityWebRequest(url, "POST");
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.SetRequestHeader("Authorization", $"Bearer {token}");
                    request.SetRequestHeader("apikey", _settings.supabaseAnonKey);
                    await request.SendWebRequest();
                }
            }
            catch
            {
                // Best-effort logout
            }
            finally
            {
                _tokenStorage.Clear();
                _currentSession = null;
            }
        }

        public async UniTask<AuthSession> SignInAnonymouslyAsync()
        {
            var body = new { };
            var session = await AuthPostAsync<AuthSession>("/signup", body);
            StoreSession(session);
            return session;
        }

        private void StoreSession(AuthSession session)
        {
            _currentSession = session;
            _tokenStorage.AccessToken = session?.AccessToken;
            _tokenStorage.RefreshToken = session?.RefreshToken;
        }

        private async UniTask<T> AuthPostAsync<T>(string path, object body)
        {
            var url = _settings.GetAuthUrl() + path;
            var json = JsonConvert.SerializeObject(body);

            using var request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", _settings.supabaseAnonKey);
            request.timeout = _settings.requestTimeoutSeconds;

            try
            {
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException)
            {
                // Handled below
            }

            var responseText = request.downloadHandler?.text;

            if (request.result != UnityWebRequest.Result.Success)
            {
                if (!string.IsNullOrEmpty(responseText))
                {
                    try
                    {
                        var err = JsonConvert.DeserializeObject<AuthErrorResponse>(responseText);
                        throw new GameException(
                            err?.ErrorCode ?? ErrorCode.Unauthorized,
                            err?.Message ?? "Authentication failed",
                            (int)request.responseCode);
                    }
                    catch (GameException) { throw; }
                    catch { }
                }
                throw new GameException(ErrorCode.Unauthorized, "Authentication failed", (int)request.responseCode);
            }

            return JsonConvert.DeserializeObject<T>(responseText);
        }

        private async UniTask AuthPostRawAsync(string path, object body)
        {
            var url = _settings.GetAuthUrl() + path;
            var json = JsonConvert.SerializeObject(body);

            using var request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("apikey", _settings.supabaseAnonKey);
            request.timeout = _settings.requestTimeoutSeconds;

            try
            {
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException)
            {
                // Handled below
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                var responseText = request.downloadHandler?.text;
                if (!string.IsNullOrEmpty(responseText))
                {
                    try
                    {
                        var err = JsonConvert.DeserializeObject<AuthErrorResponse>(responseText);
                        throw new GameException(
                            err?.ErrorCode ?? ErrorCode.InternalError,
                            err?.Message ?? "Request failed",
                            (int)request.responseCode);
                    }
                    catch (GameException) { throw; }
                    catch { }
                }
                throw new GameException(ErrorCode.InternalError, "Request failed", (int)request.responseCode);
            }
        }

        private class AuthErrorResponse
        {
            [JsonProperty("error")]
            public string Error { get; set; }

            [JsonProperty("error_code")]
            public string ErrorCode { get; set; }

            [JsonProperty("msg")]
            public string Message { get; set; }
        }
    }
}
