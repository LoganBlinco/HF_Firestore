using Newtonsoft.Json;

namespace HF_Firestore.Authentication.Infrastructure
{
    internal sealed class FirebaseAnonymousSignInRequest
    {
        [JsonProperty("returnSecureToken")]
        public bool ReturnSecureToken => true;
    }
}
