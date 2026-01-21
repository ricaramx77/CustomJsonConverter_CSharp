using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JsonConverter
{
    public class CompanyHandlerConverter : JsonConverter<CompanyHandle>
    {
        public override CompanyHandle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return typeToConvert == typeof(CompanyHandle) &&
                    reader.TokenType == JsonTokenType.String &&
                   CompanyHandle.TryParse(reader.GetString(), out var handle)
                ? handle
                : throw new JsonException("Invalid company handle");
        }

        public override void Write(Utf8JsonWriter writer, CompanyHandle value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }
}
