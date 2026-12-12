using System;
using System.Collections.Generic;

namespace HF_Firestore.FirestoreAPI.Domain
{
    public sealed record FirestoreArray : FirestoreValue
    {
        public IReadOnlyList<FirestoreValue> Values { get; }

        public FirestoreArray(IEnumerable<FirestoreValue> values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));

            var copy = new List<FirestoreValue>();
            foreach (var value in values)
            {
                if (value == null || value is FirestoreArray)
                {
                    throw new ArgumentException(
                        "A Firestore array element must be a non-null value and cannot be another array.",
                        nameof(values));
                }

                copy.Add(value);
            }

            Values = copy.AsReadOnly();
        }
    }
}
