using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Makitii.Domain.Common;

namespace Makitii.Infrastructure.Serialization
{
    /// <summary>
    /// Custom JSON converter that ensures all DateTime values are handled as UTC.
    /// This prevents PostgreSQL timezone errors when deserializing DateTimes from JSON.
    /// </summary>
    public class UtcDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Unexpected token type: {reader.TokenType}");
            }

            var dateTimeString = reader.GetString();
            if (string.IsNullOrEmpty(dateTimeString))
            {
                throw new JsonException("DateTime string cannot be null or empty");
            }

            // Parse the DateTime and ensure it's in UTC
            if (DateTime.TryParse(dateTimeString, out var dateTime))
            {
                return DateTimeUtility.EnsureUtc(dateTime);
            }

            throw new JsonException($"Unable to parse '{dateTimeString}' as DateTime");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            // Always write DateTime as UTC in ISO 8601 format
            var utcValue = DateTimeUtility.EnsureUtc(value);
            writer.WriteStringValue(utcValue.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
        }
    }

    /// <summary>
    /// Custom JSON converter for nullable DateTime values that ensures UTC handling.
    /// </summary>
    public class UtcNullableDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Unexpected token type: {reader.TokenType}");
            }

            var dateTimeString = reader.GetString();
            if (string.IsNullOrEmpty(dateTimeString))
            {
                return null;
            }

            // Parse the DateTime and ensure it's in UTC
            if (DateTime.TryParse(dateTimeString, out var dateTime))
            {
                return DateTimeUtility.EnsureUtc(dateTime);
            }

            throw new JsonException($"Unable to parse '{dateTimeString}' as DateTime");
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                // Always write DateTime as UTC in ISO 8601 format
                var utcValue = DateTimeUtility.EnsureUtc(value.Value);
                writer.WriteStringValue(utcValue.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}