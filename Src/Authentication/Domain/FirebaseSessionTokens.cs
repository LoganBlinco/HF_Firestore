namespace HF_Firestore.Authentication.Domain
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseSessionTokens
    {
        public string IdToken { get; }
        public string RefreshToken { get; }
        public int ExpiresInSeconds { get; }

        public FirebaseSessionTokens(string idToken, string refreshToken, int expiresInSeconds)
        {
            IdToken = idToken;
            RefreshToken = refreshToken;
            ExpiresInSeconds = expiresInSeconds;
        }
    }
}
