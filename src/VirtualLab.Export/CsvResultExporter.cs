using System.Text;
using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>
/// Экспорт в CSV: заголовок <c>time,height,velocity</c>, разделитель «запятая»,
/// десятичная точка (инвариантная культура), UTF-8 без BOM, переводы строк LF.
/// </summary>
public sealed class CsvResultExporter : IResultExporter
{
    public void Export(IReadOnlyList<SimulationPoint> points, string path)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var sb = new StringBuilder();
        sb.Append(CsvFormat.Header).Append('\n');

        foreach (var p in points)
        {
            sb.Append(CsvFormat.Format(p.Time)).Append(CsvFormat.Separator)
              .Append(CsvFormat.Format(p.Height)).Append(CsvFormat.Separator)
              .Append(CsvFormat.Format(p.Velocity)).Append('\n');
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }
}
