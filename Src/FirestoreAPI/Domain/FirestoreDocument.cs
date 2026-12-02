using System;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public class FirestoreDocument<TFields> where TFields : class
    {
        public TFields Fields { get; }

        public FirestoreDocument(TFields fields)
        {
            Fields = fields ?? throw new ArgumentNullException(nameof(fields));
        }
    }
}
