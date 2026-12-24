using System.Net.Http;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    public sealed class FirebaseAuthenticationRejectedException : HttpRequestException
    {
        public FirebaseAuthenticationRejectedException() : base("Firebase rejected authentication.")
        {
        }
    }
}
