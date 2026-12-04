using System;
using System.Threading;
using System.Threading.Tasks;
using HF_Firestore.Authentication.Domain;
using HF_Firestore.Authentication.Infrastructure;

namespace HF_Firestore.Authentication.Application
{
    [Holdfast.Modding.ServerOnly]
    public sealed class FirebaseAuthenticationService
    {
        private readonly FirebaseAuthenticationComms _comms;
        private readonly SemaphoreSlim _sessionGate = new SemaphoreSlim(1, 1);
        private readonly FirebaseAuthenticationSession _session = new FirebaseAuthenticationSession();

        public FirebaseAuthenticationService(FirebaseCredentialConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            _comms = new FirebaseAuthenticationComms(config.ApiKey);
        }

        public async Task InitAsync(CancellationToken cancellationToken = default)
        {
            await _sessionGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (_session.RefreshToken != null) return;

                var tokens = await _comms.SignInAsync(cancellationToken).ConfigureAwait(false);
                _session.Update(tokens, DateTimeOffset.UtcNow);
            }
            finally
            {
                _sessionGate.Release();
            }
        }

        public async Task<string> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            await _sessionGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (_session.CanReuseIdToken(DateTimeOffset.UtcNow))
                {
                    return _session.IdToken;
                }

                if (_session.RefreshToken == null)
                {
                    throw new InvalidOperationException("Call InitAsync before requesting a Firebase ID token.");
                }

                _session.InvalidateIdToken();
                var tokens = await _comms.RefreshAsync(_session.RefreshToken, cancellationToken).ConfigureAwait(false);
                _session.Update(tokens, DateTimeOffset.UtcNow);
                return _session.IdToken;
            }
            finally
            {
                _sessionGate.Release();
            }
        }
    }
}
