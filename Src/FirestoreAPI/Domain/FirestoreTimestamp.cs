using System;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreTimestamp : FirestoreValue
    {
        public DateTimeOffset Value { get; }

        public FirestoreTimestamp(DateTimeOffset value)
        {
            Value = value.ToUniversalTime();
        }
    }
}
