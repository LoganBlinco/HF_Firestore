namespace HF_Firestore.Domain
{
    public sealed record FirestoreInteger : FirestoreValue
    {
        public long Value { get; }

        public FirestoreInteger(long value)
        {
            Value = value;
        }
    }
}
