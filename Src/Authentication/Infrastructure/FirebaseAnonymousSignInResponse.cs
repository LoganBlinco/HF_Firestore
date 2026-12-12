using Newtonsoft.Json;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseAnonymousSignInResponse
    {
        [JsonProperty("idToken", Required = Required.Always)]
        public string IdToken { get; private set; }

        [JsonProperty("refreshToken", Required = Required.Always)]
        public string RefreshToken { get; private set; }

        [JsonProperty("expiresIn", Required = Required.Always)]
        public int ExpiresInSeconds { get; private set; }
    }
}
