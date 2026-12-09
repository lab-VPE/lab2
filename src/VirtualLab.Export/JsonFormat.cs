using System.Text.Json;
using System.Text.Json.Serialization;

namespace VirtualLab.Export;

/// <summary>Общие настройки JSON: поля в camelCase, отступы, пропуск пустых параметров.</summary>
internal static class JsonFormat
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}
