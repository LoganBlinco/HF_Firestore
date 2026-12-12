using System;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreBytes : FirestoreValue
    {
        private readonly byte[] _value;

        public byte[] Value
        {
            get { return (byte[])_value.Clone(); }
        }

        public FirestoreBytes(byte[] value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            _value = (byte[])value.Clone();
        }
    }
}
