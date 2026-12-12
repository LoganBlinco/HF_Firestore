namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreInteger : FirestoreValue
    {
        public int Value { get; }

        public FirestoreInteger(int value)
        {
            Value = value;
        }
    }
}
