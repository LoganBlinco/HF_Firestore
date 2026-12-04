using Newtonsoft.Json;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseAnonymousSignInRequest
    {
        [JsonProperty("returnSecureToken")]
        public bool ReturnSecureToken => true;
    }
}
