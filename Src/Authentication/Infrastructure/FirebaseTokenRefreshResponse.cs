using Newtonsoft.Json;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseTokenRefreshResponse
    {
        [JsonProperty("id_token", Required = Required.Always)]
        public string IdToken { get; private set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; private set; }

        [JsonProperty("expires_in", Required = Required.Always)]
        public int ExpiresInSeconds { get; private set; }
    }
}
