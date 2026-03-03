using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgricultureApi.Utilities;

public static class JsonSerializer
{
    private static readonly JsonSerializerOptions _defaultOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    private static readonly JsonSerializerOptions _prettyOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    public static string Serialize<T>(T obj)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Serialize(obj, _defaultOptions);
        }
        catch (Exception ex)
        {
            return $"{{\"error\":\"Serialization failed: {ex.Message}\"}}";
        }
    }

    public static string SerializePretty<T>(T obj)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Serialize(obj, _prettyOptions);
        }
        catch (Exception ex)
        {
            return $"{{\n  \"error\": \"Serialization failed: {ex.Message}\"\n}}";
        }
    }

    public static T? Deserialize<T>(string json)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, _defaultOptions);
        }
        catch
        {
            return default;
        }
    }

    public static string SerializeForLogging<T>(T obj, params string[] sensitiveFields)
    {
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(obj, _defaultOptions);

            if (sensitiveFields.Length > 0)
            {
                var document = JsonDocument.Parse(json);
                var sanitized = SanitizeSensitiveData(document.RootElement, sensitiveFields);
                return System.Text.Json.JsonSerializer.Serialize(sanitized, _defaultOptions);
            }

            return json;
        }
        catch (Exception ex)
        {
            return $"{{\"error\":\"Logging serialization failed: {ex.Message}\"}}";
        }
    }

    private static object? SanitizeSensitiveData(JsonElement element, string[] sensitiveFields)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var dict = new Dictionary<string, object?>();
                foreach (var property in element.EnumerateObject())
                {
                    var value = sensitiveFields.Contains(property.Name, StringComparer.OrdinalIgnoreCase)
                        ? "***REDACTED***"
                        : SanitizeSensitiveData(property.Value, sensitiveFields);
                    dict[property.Name] = value;
                }
                return dict;

            case JsonValueKind.Array:
                return element.EnumerateArray()
                    .Select(item => SanitizeSensitiveData(item, sensitiveFields))
                    .ToList();

            case JsonValueKind.String:
                return element.GetString();

            case JsonValueKind.Number:
                return element.TryGetInt64(out var longValue) ? longValue : element.GetDouble();

            case JsonValueKind.True:
                return true;

            case JsonValueKind.False:
                return false;

            case JsonValueKind.Null:
                return null;

            default:
                return element.ToString();
        }
    }
}
