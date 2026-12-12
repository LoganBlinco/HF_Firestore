using System;

namespace HF_Firestore.Authentication.Application
{
    [Holdfast.Modding.ServerOnly]
    public sealed class FirebaseCredentialConfig
    {
        public string ApiKey { get; }

        public FirebaseCredentialConfig(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("A Firebase Web API key is required.", nameof(apiKey));

            ApiKey = apiKey.Trim();
        }
    }
}
