using System.Globalization;
using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>Чтение CSV, записанного <see cref="CsvResultExporter"/>.</summary>
public static class CsvResultReader
{
    /// <exception cref="FormatException">Файл не соответствует формату (заголовок, число столбцов, числа).</exception>
    public static IReadOnlyList<SimulationPoint> Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var lines = File.ReadAllLines(path); // сам снимает BOM и понимает LF и CRLF
        if (lines.Length == 0 || lines[0].Trim() != CsvFormat.Header)
            throw new FormatException($"Ожидался заголовок \"{CsvFormat.Header}\".");

        var points = new List<SimulationPoint>(lines.Length - 1);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            var parts = lines[i].Split(CsvFormat.Separator);
            if (parts.Length != 3)
                throw new FormatException($"Строка {i + 1}: ожидалось 3 значения, найдено {parts.Length}.");

            points.Add(new SimulationPoint(
                ParseNumber(parts[0], i + 1),
                ParseNumber(parts[1], i + 1),
                ParseNumber(parts[2], i + 1)));
        }

        return points;
    }

    private static double ParseNumber(string text, int lineNumber)
    {
        if (!double.TryParse(text.Trim(), NumberStyles.Float, CsvFormat.Culture, out var value))
            throw new FormatException($"Строка {lineNumber}: «{text}» не является числом.");
        return value;
    }
}
