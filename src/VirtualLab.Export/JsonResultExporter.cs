using System.Text;
using System.Text.Json;
using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>
/// Экспорт в JSON: объект с массивом <c>points</c> и, если переданы, полем <c>parameters</c>
/// (параметры расчёта). Поля в camelCase, числа с десятичной точкой, UTF-8 без BOM.
/// </summary>
public sealed class JsonResultExporter : IResultExporter
{
    private readonly TorricelliParameters? _parameters;

    /// <param name="parameters">Параметры расчёта для записи в файл; null — сохранить только точки.</param>
    public JsonResultExporter(TorricelliParameters? parameters = null)
    {
        _parameters = parameters;
    }

    public void Export(IReadOnlyList<SimulationPoint> points, string path)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var document = new ResultFile(_parameters, points);
        string json = JsonSerializer.Serialize(document, JsonFormat.Options);

        File.WriteAllText(path, json + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }
}
