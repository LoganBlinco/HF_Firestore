using System;
using System.Collections.Generic;
using HF_Firestore.FirestoreAPI.Domain;

namespace HF_Firestore.Examples
{
    public sealed record ExampleFields
    {
        public FirestoreString Text { get; }
        public FirestoreBoolean Boolean { get; }
        public FirestoreInteger Integer { get; }
        public FirestoreDouble Double { get; }
        public FirestoreFloat Float { get; }
        public FirestoreTimestamp Timestamp { get; }
        public FirestoreBytes Bytes { get; }
        public FirestoreArray Array { get; }
        public FirestoreMap Map { get; }

        public ExampleFields(FirestoreString text, FirestoreBoolean boolean, FirestoreInteger integer,
            FirestoreDouble @double, FirestoreFloat @float, FirestoreTimestamp timestamp, FirestoreBytes bytes,
            FirestoreArray array, FirestoreMap map)
        {
            Text = text ?? throw new ArgumentNullException(nameof(text));
            Boolean = boolean ?? throw new ArgumentNullException(nameof(boolean));
            Integer = integer ?? throw new ArgumentNullException(nameof(integer));
            Double = @double ?? throw new ArgumentNullException(nameof(@double));
            Float = @float ?? throw new ArgumentNullException(nameof(@float));
            Timestamp = timestamp ?? throw new ArgumentNullException(nameof(timestamp));
            Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
            Array = array ?? throw new ArgumentNullException(nameof(array));
            Map = map ?? throw new ArgumentNullException(nameof(map));
        }
    }

    public sealed class ExampleDocument : FirestoreDocument<ExampleFields>
    {
        public ExampleDocument(ExampleFields fields) : base(fields)
        {
        }

        public static ExampleDocument CreateSample()
        {
            var loadout = new FirestoreMap(new Dictionary<string, FirestoreValue>
            {
                ["class"] = new FirestoreString("Infantry"),
                ["equipment"] = new FirestoreArray(new FirestoreValue[]
                {
                    new FirestoreString("Musket"),
                    new FirestoreString("Bayonet")
                })
            });

            var array = new FirestoreArray(new FirestoreValue[]
            {
                new FirestoreString("Musket"),
                new FirestoreInteger(7),
                new FirestoreBoolean(false),
                loadout
            });

            var map = new FirestoreMap(new Dictionary<string, FirestoreValue>
            {
                ["faction"] = new FirestoreString("British"),
                ["active"] = new FirestoreBoolean(true)
            });

            return new ExampleDocument(new ExampleFields(
                new FirestoreString("Logan \"Falcon\" Reid"),
                new FirestoreBoolean(true),
                new FirestoreInteger(9007199254740993L),
                new FirestoreDouble(82.75),
                new FirestoreFloat(0.625f),
                new FirestoreTimestamp(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero)),
                new FirestoreBytes(new byte[] { 0, 1, 255 }),
                array,
                map));
        }
    }
}
