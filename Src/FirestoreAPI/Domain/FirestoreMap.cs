using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreMap : FirestoreValue
    {
        public IReadOnlyDictionary<string, FirestoreValue> Fields { get; }

        public FirestoreMap(IEnumerable<KeyValuePair<string, FirestoreValue>> fields)
        {
            if (fields == null) throw new ArgumentNullException(nameof(fields));

            var copy = new Dictionary<string, FirestoreValue>(StringComparer.Ordinal);
            foreach (var field in fields)
            {
                if (string.IsNullOrEmpty(field.Key) || field.Value == null)
                {
                    throw new ArgumentException("A Firestore map needs non-empty keys and non-null values.",
                        nameof(fields));
                }

                copy.Add(field.Key, field.Value);
            }

            Fields = new ReadOnlyDictionary<string, FirestoreValue>(copy);
        }
    }
}
