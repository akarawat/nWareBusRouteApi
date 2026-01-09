namespace nWareBusRouteApi.Converters
{
    using System;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class NullableDoubleConverter : JsonConverter<double?>
    {
        public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var s = reader.GetString();
                if (string.IsNullOrWhiteSpace(s)) return null;

                if (double.TryParse(s, out var d))
                    return d;

                return null;
            }

            if (reader.TokenType == JsonTokenType.Number)
                return reader.GetDouble();

            return null;
        }

        public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }

}
