using System;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreString : FirestoreValue
    {
        public string Value { get; }

        public FirestoreString(string value)
        {
            Value = value ?? throw new ArgumentNullException(nameof(value));
        }
    }
}
