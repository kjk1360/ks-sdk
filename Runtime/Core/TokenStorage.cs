using UnityEngine;

namespace Kylin.GameSDK
{
    public class TokenStorage
    {
        private const string AccessTokenKey = "sgsk_access_token";
        private const string RefreshTokenKey = "sgsk_refresh_token";

        public string AccessToken
        {
            get => PlayerPrefs.GetString(AccessTokenKey, null);
            set
            {
                if (string.IsNullOrEmpty(value))
                    PlayerPrefs.DeleteKey(AccessTokenKey);
                else
                    PlayerPrefs.SetString(AccessTokenKey, value);
                PlayerPrefs.Save();
            }
        }

        public string RefreshToken
        {
            get => PlayerPrefs.GetString(RefreshTokenKey, null);
            set
            {
                if (string.IsNullOrEmpty(value))
                    PlayerPrefs.DeleteKey(RefreshTokenKey);
                else
                    PlayerPrefs.SetString(RefreshTokenKey, value);
                PlayerPrefs.Save();
            }
        }

        public bool HasSession => !string.IsNullOrEmpty(AccessToken);

        public void Clear()
        {
            PlayerPrefs.DeleteKey(AccessTokenKey);
            PlayerPrefs.DeleteKey(RefreshTokenKey);
            PlayerPrefs.Save();
        }
    }
}
