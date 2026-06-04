using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Converters
{
    //    [JsonConverter(typeof(CurrentValueConverter))]
    //public object CurrentValue { get; set; }
    public class ObjectToBasicTypeConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.Number when reader.TryGetInt32(out int intVal) => intVal,
                JsonTokenType.Number when reader.TryGetInt16(out short shortVal) => shortVal,
                JsonTokenType.Number when reader.TryGetSingle(out float floatVal) => floatVal,
                JsonTokenType.Number when reader.TryGetDouble(out double doubleVal) => doubleVal,
                JsonTokenType.True => true,
                JsonTokenType.False => false,
                JsonTokenType.String => reader.GetString(),
                _ => JsonDocument.ParseValue(ref reader).RootElement.Clone()
            };
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value, options);
    }

}
