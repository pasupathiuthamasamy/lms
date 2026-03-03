using System.Text.Json;
using System.Text.Json.Serialization;

namespace LoanManagementSystem.Web.Options;

public static class JsonOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new KycStatusConverter(),
            new JsonStringEnumConverter(),
        },
    };
}
