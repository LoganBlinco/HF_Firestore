using System;
using System.Threading.Tasks;
using HF_Firestore.Authentication.Application;
using HoldfastLoom.Features.Comms.Application;
using HoldfastLoom.Features.Comms.Domain;

namespace HF_Firestore.Rest
{
    [Holdfast.Modding.ServerOnly]
    public sealed class FirestoreDocumentCommsService
    {
        private readonly FirebaseAuthenticationService _authentication;
        private readonly ICommsService _comms;

        public FirestoreDocumentCommsService(FirebaseAuthenticationService authentication, ICommsService comms)
        {
            _authentication = authentication ?? throw new ArgumentNullException(nameof(authentication));
            _comms = comms ?? throw new ArgumentNullException(nameof(comms));
        }

        public Task<CommsResponse> GetAsync(string url)
        {
            return SendAsync(url, token => _comms.GetAsync(url, token));
        }

        public Task<CommsResponse> PostAsync(string url, string body)
        {
            return SendAsync(url, token => _comms.PostAsync(url, body, token));
        }

        public Task<CommsResponse> PatchAsync(string url, string body)
        {
            return SendAsync(url, token => _comms.PatchAsync(url, body, token));
        }

        public Task<CommsResponse> DeleteAsync(string url)
        {
            return SendAsync(url, token => _comms.DeleteAsync(url, token));
        }

        private async Task<CommsResponse> SendAsync(string url, Func<string, Task<CommsResponse>> sendRequest)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var endpoint) || endpoint.Scheme != Uri.UriSchemeHttps ||
                endpoint.Host != "firestore.googleapis.com" || !endpoint.IsDefaultPort || endpoint.UserInfo.Length != 0)
            {
                throw new ArgumentException("A Firestore HTTPS URL is required.", nameof(url));
            }

            var token = await _authentication.GetTokenAsync().ConfigureAwait(false);
            return await sendRequest(token).ConfigureAwait(false);
        }
    }
}
