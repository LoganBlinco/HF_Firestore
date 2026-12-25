using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HF_Firestore.Authentication.Domain;
using Newtonsoft.Json;

namespace HF_Firestore.Authentication.Infrastructure
{
    [Holdfast.Modding.ServerOnly]
    internal sealed class FirebaseAuthenticationComms
    {
        private static readonly HttpClient SharedClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private readonly Uri _refreshEndpoint;
        private readonly Uri _signInEndpoint;

        public FirebaseAuthenticationComms(string apiKey)
        {
            var key = Uri.EscapeDataString(apiKey);
            _refreshEndpoint = new Uri("https://securetoken.googleapis.com/v1/token?key=" + key);
            _signInEndpoint = new Uri("https://identitytoolkit.googleapis.com/v1/accounts:signUp?key=" + key);
        }

        public async Task<FirebaseSessionTokens> RefreshAsync(string refreshToken,
            CancellationToken cancellationToken)
        {
            var request = new FirebaseTokenRefreshRequest(refreshToken);
            using var content = request.ToFormContent();
            const string operation = "token refresh";
            var token = await PostAsync<FirebaseTokenRefreshResponse>(_refreshEndpoint, content, operation, cancellationToken);
            ValidateToken(token.IdToken, token.ExpiresInSeconds, operation);
            return new FirebaseSessionTokens(token.IdToken, token.RefreshToken, token.ExpiresInSeconds);
        }

        public async Task<FirebaseSessionTokens> SignInAsync(CancellationToken cancellationToken)
        {
            var request = new FirebaseAnonymousSignInRequest();
            using var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            const string operation = "anonymous sign-in";
            var token = await PostAsync<FirebaseAnonymousSignInResponse>(_signInEndpoint, content, operation, cancellationToken);
            ValidateToken(token.IdToken, token.ExpiresInSeconds, operation);
            if (string.IsNullOrWhiteSpace(token.RefreshToken))
                throw new FormatException("Firebase anonymous sign-in did not return a refresh token.");

            return new FirebaseSessionTokens(token.IdToken, token.RefreshToken, token.ExpiresInSeconds);
        }

        private static async Task<TResponse> PostAsync<TResponse>(Uri endpoint, HttpContent content, string operation,
            CancellationToken cancellationToken) where TResponse : class
        {
            HttpResponseMessage response;
            try
            {
                response = await SharedClient.PostAsync(endpoint, content, cancellationToken);
            }
            catch (HttpRequestException)
            {
                throw new HttpRequestException("The Firebase token request failed before a response was received.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("The Firebase token request timed out.");
            }

            using (response)
            {
                // A denied token request is distinct from timeouts, throttling and service outages.
                int status = (int)response.StatusCode;
                if (status == 400 || status == 401 || status == 403)
                {
                    throw new FirebaseAuthenticationRejectedException();
                }
                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException($"Firebase {operation} failed with HTTP {(int)response.StatusCode}.");

                var body = await response.Content.ReadAsStringAsync();
                try
                {
                    var token = JsonConvert.DeserializeObject<TResponse>(body);
                    if (token != null) return token;
                }
                catch (JsonException)
                {
                    // Firebase responses can contain credentials.
                }

                throw new FormatException($"Firebase returned an invalid {operation} response.");
            }
        }

        private static void ValidateToken(string idToken, int expiresInSeconds, string operation)
        {
            if (string.IsNullOrWhiteSpace(idToken) || expiresInSeconds <= 0)
                throw new FormatException($"Firebase returned an invalid {operation} response.");
        }
    }
}
