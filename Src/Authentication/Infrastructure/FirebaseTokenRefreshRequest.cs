using System.Collections.Generic;
using System.Net.Http;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseTokenRefreshRequest
    {
        public string GrantType => "refresh_token";
        public string RefreshToken { get; }

        public FirebaseTokenRefreshRequest(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public FormUrlEncodedContent ToFormContent()
        {
            return new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", GrantType),
                new KeyValuePair<string, string>("refresh_token", RefreshToken)
            });
        }
    }
}
