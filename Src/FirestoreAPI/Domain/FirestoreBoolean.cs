namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreBoolean : FirestoreValue
    {
        public bool Value { get; }

        public FirestoreBoolean(bool value)
        {
            Value = value;
        }
    }
}
