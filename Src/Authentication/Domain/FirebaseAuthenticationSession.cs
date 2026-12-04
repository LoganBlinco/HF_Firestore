using System;

namespace HF_Firestore.Authentication.Domain
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseAuthenticationSession
    {
        private const int RefreshLeadSeconds = 60;

        private DateTimeOffset _refreshAt;

        public string IdToken { get; private set; }
        public string RefreshToken { get; private set; }

        public bool CanReuseIdToken(DateTimeOffset now)
        {
            return IdToken != null && now < _refreshAt;
        }

        public void InvalidateIdToken()
        {
            IdToken = null;
            _refreshAt = default;
        }

        public void Update(FirebaseSessionTokens tokens, DateTimeOffset receivedAt)
        {
            if (!string.IsNullOrWhiteSpace(tokens.RefreshToken)) RefreshToken = tokens.RefreshToken;

            IdToken = tokens.IdToken;
            var refreshLead = Math.Min(RefreshLeadSeconds, tokens.ExpiresInSeconds / 2d);
            _refreshAt = receivedAt.AddSeconds(tokens.ExpiresInSeconds - refreshLead);
        }
    }
}
