using System;
using System.Collections.Generic;
using System.Globalization;
using HF_Firestore.FirestoreAPI.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HF_Firestore.Serialization
{
    public static class FirestoreValueJson
    {
        private static readonly JsonSerializerSettings ParseSettings = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None,
            CheckAdditionalContent = true
        };

        private static readonly string[] TimestampFormats =
        {
            "yyyy-MM-dd'T'HH:mm:ss'Z'",
            "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'",
            "yyyy-MM-dd'T'HH:mm:sszzz",
            "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz"
        };

        public static JObject Write(FirestoreValue value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            switch (value)
            {
                case FirestoreString text:
                    return new JObject { ["stringValue"] = text.Value };
                case FirestoreBoolean boolean:
                    return new JObject { ["booleanValue"] = boolean.Value };
                case FirestoreInteger integer:
                    return new JObject { ["integerValue"] = integer.Value.ToString(CultureInfo.InvariantCulture) };
                case FirestoreDouble number:
                    return new JObject { ["doubleValue"] = WriteNumber(number.Value) };
                case FirestoreFloat single:
                    return new JObject { ["doubleValue"] = WriteNumber(single.Value) };
                case FirestoreTimestamp timestamp:
                    return new JObject
                    {
                        ["timestampValue"] = timestamp.Value.UtcDateTime.ToString("O", CultureInfo.InvariantCulture)
                    };
                case FirestoreBytes bytes:
                    return new JObject { ["bytesValue"] = Convert.ToBase64String(bytes.Value) };
                case FirestoreArray array:
                    var values = new JArray();
                    foreach (var element in array.Values) values.Add(Write(element));
                    return new JObject { ["arrayValue"] = new JObject { ["values"] = values } };
                case FirestoreMap map:
                    var fields = new JObject();
                    foreach (var field in map.Fields) fields.Add(field.Key, Write(field.Value));
                    return new JObject { ["mapValue"] = new JObject { ["fields"] = fields } };
                default:
                    throw new NotSupportedException("Unsupported Firestore value type.");
            }
        }

        public static FirestoreValue Read(JObject json)
        {
            return Read(json, typeof(FirestoreValue));
        }

        public static FirestoreValue Parse(string json)
        {
            return Read(ParseObject(json));
        }

        internal static JObject ParseObject(string json)
        {
            return JsonConvert.DeserializeObject<JObject>(json, ParseSettings)
                ?? throw new FormatException("Expected a Firestore JSON object.");
        }

        public static JObject WriteString(FirestoreString value)
        {
            return Write(value);
        }

        public static FirestoreString ReadString(JObject json)
        {
            return (FirestoreString)Read(json, typeof(FirestoreString));
        }

        internal static FirestoreValue Read(JObject json, Type expectedType)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));

            if (json.Count != 1 || !(json.First is JProperty property))
            {
                throw new FormatException("Expected one Firestore value property.");
            }

            var token = property.Value;
            FirestoreValue result = property.Name switch
            {
                "stringValue" => new FirestoreString(ReadText(token)),
                "booleanValue" => new FirestoreBoolean((bool)Require(token, JTokenType.Boolean)),
                "integerValue" => new FirestoreInteger(ReadInteger(token)),
                "doubleValue" when expectedType == typeof(FirestoreFloat) => new FirestoreFloat(ReadFloat(token)),
                "doubleValue" => new FirestoreDouble(ReadNumber(token)),
                "timestampValue" => new FirestoreTimestamp(ReadTimestamp(token)),
                "bytesValue" => new FirestoreBytes(Convert.FromBase64String(ReadText(token))),
                "arrayValue" => ReadArray((JObject)Require(token, JTokenType.Object)),
                "mapValue" => ReadMap((JObject)Require(token, JTokenType.Object)),
                _ => throw new FormatException($"Unsupported Firestore property '{property.Name}'.")
            };

            if (expectedType != typeof(FirestoreValue) && result.GetType() != expectedType)
            {
                throw new FormatException($"'{property.Name}' does not match the requested Firestore value type.");
            }

            return result;
        }

        private static long ReadInteger(JToken token)
        {
            if (long.TryParse(ReadText(token), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            throw new FormatException("Expected a signed 64-bit integer string.");
        }

        private static JValue WriteNumber(double value)
        {
            if (double.IsNaN(value)) return new JValue("NaN");
            if (double.IsPositiveInfinity(value)) return new JValue("Infinity");
            if (double.IsNegativeInfinity(value)) return new JValue("-Infinity");
            return new JValue(value);
        }

        private static double ReadNumber(JToken token)
        {
            if (token.Type == JTokenType.Float || token.Type == JTokenType.Integer) return (double)token;

            return ReadText(token) switch
            {
                "NaN" => double.NaN,
                "Infinity" => double.PositiveInfinity,
                "-Infinity" => double.NegativeInfinity,
                _ => throw new FormatException("Expected a Firestore double.")
            };
        }

        private static float ReadFloat(JToken token)
        {
            var value = ReadNumber(token);
            if (!double.IsInfinity(value) && Math.Abs(value) > float.MaxValue)
            {
                throw new FormatException("The Firestore double is outside the C# float range.");
            }

            return (float)value;
        }

        private static DateTimeOffset ReadTimestamp(JToken token)
        {
            // Json.NET may already have converted a timestamp string when the caller parsed the document.
            if (token is JValue timestamp)
            {
                if (timestamp.Value is DateTimeOffset offset) return offset;
                if (timestamp.Value is DateTime time && time.Kind != DateTimeKind.Unspecified)
                {
                    return new DateTimeOffset(time);
                }
            }

            if (DateTimeOffset.TryParseExact(ReadText(token), TimestampFormats, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal, out var value))
            {
                return value;
            }

            throw new FormatException("Expected a Firestore timestamp with a time zone.");
        }

        private static FirestoreArray ReadArray(JObject json)
        {
            var values = new List<FirestoreValue>();
            if (json.TryGetValue("values", out var token))
            {
                foreach (var item in (JArray)Require(token, JTokenType.Array))
                {
                    values.Add(Read((JObject)Require(item, JTokenType.Object)));
                }
            }

            return new FirestoreArray(values);
        }

        private static FirestoreMap ReadMap(JObject json)
        {
            var fields = new Dictionary<string, FirestoreValue>(StringComparer.Ordinal);
            if (json.TryGetValue("fields", out var token))
            {
                foreach (var field in ((JObject)Require(token, JTokenType.Object)).Properties())
                {
                    fields.Add(field.Name, Read((JObject)Require(field.Value, JTokenType.Object)));
                }
            }

            return new FirestoreMap(fields);
        }

        private static string ReadText(JToken token)
        {
            return (string)Require(token, JTokenType.String);
        }

        private static JToken Require(JToken token, JTokenType type)
        {
            if (token.Type != type) throw new FormatException($"Expected a JSON token of type '{type}'.");
            return token;
        }
    }
}
