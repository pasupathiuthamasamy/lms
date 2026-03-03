using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Web.Options;

public sealed class KycStatusConverter : JsonConverter<KycStatus>
{
    public override KycStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var number))
        {
            if (Enum.IsDefined(typeof(KycStatus), number))
            {
                return (KycStatus)number;
            }
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var raw = reader.GetString();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                if (Enum.TryParse<KycStatus>(raw, ignoreCase: true, out var parsed))
                {
                    return parsed;
                }

                var normalized = raw.Replace(" ", string.Empty);
                if (Enum.TryParse<KycStatus>(normalized, ignoreCase: true, out parsed))
                {
                    return parsed;
                }
            }
        }

        return KycStatus.Pending;
    }

    public override void Write(Utf8JsonWriter writer, KycStatus value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString());
}
