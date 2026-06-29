using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ParkingManagement.Json
{
    // Reads/writes enums as their string names. On an INVALID name it throws a
    // JsonException with a clear, user-facing message listing the allowed values.
    // [ApiController] surfaces that message in the 400 ProblemDetails response.
    public class FriendlyEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
    {
        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;

            if (value != null
                && Enum.TryParse<TEnum>(value, ignoreCase: true, out var result)
                && Enum.IsDefined(result))
            {
                return result;
            }

            var allowed = string.Join(", ", Enum.GetNames<TEnum>());
            throw new JsonException(
                $"'{value}' is not a valid {typeof(TEnum).Name}. Allowed values are: {allowed}.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.ToString());
    }

    // Applies FriendlyEnumConverter<T> to every enum type automatically, so both
    // VehicleType and FeeType (and any future enum) get the friendly behaviour.
    public class FriendlyEnumConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert) => typeToConvert.IsEnum;

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var converterType = typeof(FriendlyEnumConverter<>).MakeGenericType(typeToConvert);
            return (JsonConverter)Activator.CreateInstance(converterType);
        }
    }
}