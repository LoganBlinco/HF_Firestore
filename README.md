# HF_Firestore

Firestore types, JSON serialization, and authenticated document requests for the Holdfast SDK.

The consuming mod supplies Unity assembly definitions and references. Unity generates local `.meta` files for each checkout. Keep them out of Git so multiple mods can share one Unity project. Compile Firestore value types and serialization with Newtonsoft.Json.dll. Route `Src/Authentication` and `Src/Rest` to the mod’s server assembly.

## Authentication

Enable **Anonymous** under **Authentication → Sign-in method** in the Firebase console. Create one `FirebaseAuthenticationService` from `HF_Firestore.Authentication.Application` per server process. Its `FirebaseCredentialConfig` requires the Firebase Web API key.

```csharp
var config = new FirebaseCredentialConfig(apiKey);
var authentication = new FirebaseAuthenticationService(config);
await authentication.InitAsync();
```

`InitAsync()` creates an anonymous Firebase session in memory. `GetTokenAsync()` returns the cached ID token and uses the refresh token to renew the session as expiry approaches. The refresh window starts up to 60 seconds before expiry. Firestore Security Rules determine what the anonymous account can access. [Firebase anonymous sign-in](https://firebase.google.com/docs/reference/rest/auth/#section-sign-in-anonymously)

## Firestore document requests

Create `FirestoreDocumentCommsService` with a `FirebaseAuthenticationService` and an `ICommsService` from HF_Loom. Pass a full Firestore HTTPS URL to each request method. Firestore document and value types live in `HF_Firestore.FirestoreAPI.Domain`.

The service obtains a valid token before sending each request once and returns the framework's `CommsResponse`. Check `IsSuccess` before parsing its body. `FirestoreDocumentJson` handles typed document fields when needed. [Firestore REST authorization](https://firebase.google.com/docs/firestore/use-rest-api)
