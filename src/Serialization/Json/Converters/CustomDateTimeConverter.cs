using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>Configures JSON parsing and formatting for DateTime and DateTimeOffset values.</summary>
public sealed class CustomDateTimeConverter : JsonConverterFactory
{
    #region Properties
    /// <summary>Gets or sets the exact input and output format. Empty selects flexible parsing and ISO output.</summary>
    public string DateTimeFormat { get; set; } = string.Empty;
    /// <summary>Gets or sets the culture for parsing and custom formatting. Defaults to invariant culture.</summary>
    public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;
    /// <summary>Gets or sets parsing flags. AdjustToUniversal also converts output to UTC.</summary>
    public DateTimeStyles DateTimeStyles { get; set; } = DateTimeStyles.RoundtripKind;
    #endregion

    #region Methods
    /// <summary>Matches DateTime and DateTimeOffset; the serializer handles nullable wrappers.</summary>
    public override bool CanConvert(Type typeToConvert) => typeToConvert == typeof(DateTime) || typeToConvert == typeof(DateTimeOffset);
    /// <summary>Creates the date or offset converter sharing this factory's format settings.</summary>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => typeToConvert == typeof(DateTime) ? new DateConverter(this) : new OffsetConverter(this);
    #endregion

    #region Nested Types
    /// <summary>Reads and writes DateTime strings with the configured kind handling.</summary>
    private sealed class DateConverter(CustomDateTimeConverter format) : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String) throw new JsonException();
            DateTime value;
            bool parsed = string.IsNullOrEmpty(format.DateTimeFormat)
                ? DateTime.TryParse(reader.GetString(), format.Culture, format.DateTimeStyles, out value)
                : DateTime.TryParseExact(reader.GetString(), format.DateTimeFormat, format.Culture, format.DateTimeStyles, out value);
            return parsed ? value : throw new JsonException("Invalid date.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            if ((format.DateTimeStyles & DateTimeStyles.AdjustToUniversal) != 0) value = value.ToUniversalTime();
            if (string.IsNullOrEmpty(format.DateTimeFormat)) writer.WriteStringValue(value);
            else writer.WriteStringValue(value.ToString(format.DateTimeFormat, format.Culture));
        }
    }

    /// <summary>Preserves explicit offsets unless UTC adjustment is requested.</summary>
    private sealed class OffsetConverter(CustomDateTimeConverter format) : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String) throw new JsonException();
            var styles = format.DateTimeStyles & ~DateTimeStyles.RoundtripKind;
            DateTimeOffset value;
            bool parsed = string.IsNullOrEmpty(format.DateTimeFormat)
                ? DateTimeOffset.TryParse(reader.GetString(), format.Culture, styles, out value)
                : DateTimeOffset.TryParseExact(reader.GetString(), format.DateTimeFormat, format.Culture, styles, out value);
            return parsed ? value : throw new JsonException("Invalid date offset.");
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
        {
            if ((format.DateTimeStyles & DateTimeStyles.AdjustToUniversal) != 0) value = value.ToUniversalTime();
            if (string.IsNullOrEmpty(format.DateTimeFormat)) writer.WriteStringValue(value);
            else writer.WriteStringValue(value.ToString(format.DateTimeFormat, format.Culture));
        }
    }
    #endregion
}
