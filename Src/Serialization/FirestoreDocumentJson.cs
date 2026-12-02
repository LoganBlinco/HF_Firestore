using System;
using HF_Firestore.FirestoreAPI.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace HF_Firestore.Serialization
{
    public static class FirestoreDocumentJson
    {
        private const string FieldsProperty = "fields";
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy()
            },
            Converters = { new FirestoreValueConverter() }
        };

        public static JObject Write<TFields>(FirestoreDocument<TFields> document) where TFields : class
        {
            if (document == null) throw new ArgumentNullException(nameof(document));

            var fields = JObject.FromObject(document.Fields, JsonSerializer.Create(Settings));
            foreach (var field in fields.Properties())
            {
                if (!(field.Value is JObject value) || value.Count != 1)
                {
                    throw new JsonSerializationException(
                        $"Field '{field.Name}' must serialize to a Firestore value.");
                }
            }

            return new JObject
            {
                [FieldsProperty] = fields
            };
        }

        public static FirestoreDocument<TFields> Parse<TFields>(string json) where TFields : class
        {
            return Read<TFields>(FirestoreValueJson.ParseObject(json));
        }

        public static FirestoreDocument<TFields> Read<TFields>(JObject json) where TFields : class
        {
            if (json == null) throw new ArgumentNullException(nameof(json));

            if (!(json[FieldsProperty] is JObject fields))
            {
                throw new FormatException("Expected a Firestore document with a fields object.");
            }

            var record = fields.ToObject<TFields>(JsonSerializer.Create(Settings));
            return new FirestoreDocument<TFields>(record);
        }

        private sealed class FirestoreValueConverter : JsonConverter<FirestoreValue>
        {
            public override void WriteJson(JsonWriter writer, FirestoreValue value, JsonSerializer serializer)
            {
                FirestoreValueJson.Write(value).WriteTo(writer);
            }

            public override FirestoreValue ReadJson(JsonReader reader, Type objectType, FirestoreValue existingValue,
                bool hasExistingValue, JsonSerializer serializer)
            {
                return FirestoreValueJson.Read(JObject.Load(reader), objectType);
            }
        }
    }
}
