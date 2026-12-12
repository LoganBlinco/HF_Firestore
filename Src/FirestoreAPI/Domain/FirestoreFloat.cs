namespace HF_Firestore.FirestoreAPI.Domain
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
