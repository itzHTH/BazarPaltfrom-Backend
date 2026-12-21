using System.Text.Json;
using System.Text.Json.Serialization;
using BazarPlatform.Application.Common;

namespace BazarPlatfrom.Api.Json;

public class OptionalJsonConverterFactory :  JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert.IsGenericType &&
               typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>); // if json prob is type of Optional
    }

    public override JsonConverter CreateConverter(
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var valueType = typeToConvert.GetGenericArguments()[0];

        var converterType = typeof(OptionalJsonConverter<>)
            .MakeGenericType(valueType);

        return (JsonConverter)Activator.CreateInstance(
            converterType,
            nonPublic: true)!;
    }

    private sealed class OptionalJsonConverter<T>
        : JsonConverter<Optional<T>>
    {
        public override bool HandleNull => true; // to receive null values and handel it here

        public override Optional<T> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            // Case 1: Prop exists and its value is null
            if (reader.TokenType == JsonTokenType.Null)
            {
                return new Optional<T>(true, default);
            }

            // Case 2: Prop exists and has a value
            var value = JsonSerializer.Deserialize<T>(
                ref reader,
                options);
            
            return new Optional<T>(true, value);
            
            // Case 3: Prob not Exist, So let the default value handel it (isSet = false, Value = Null)

        }

        public override void Write(
            Utf8JsonWriter writer,
            Optional<T> value,
            JsonSerializerOptions options)
        {
            if (!value.IsSet || value.Value is null)
            {
                writer.WriteNullValue();
                return;
            }

            JsonSerializer.Serialize(writer, value.Value, options);
        }
    }
}