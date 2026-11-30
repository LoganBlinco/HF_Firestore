namespace HF_Firestore.Domain
{
    public sealed record FirestoreFloat : FirestoreValue
    {
        public float Value { get; }

        public FirestoreFloat(float value)
        {
            Value = value;
        }
    }
}
