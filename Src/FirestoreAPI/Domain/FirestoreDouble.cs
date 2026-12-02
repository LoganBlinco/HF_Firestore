namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreDouble : FirestoreValue
    {
        public double Value { get; }

        public FirestoreDouble(double value)
        {
            Value = value;
        }
    }
}
