using System.Globalization;

namespace VirtualLab.Export;

/// <summary>Общие константы формата CSV: заголовки, разделитель, культура.</summary>
public static class CsvFormat
{
    public const string Header = "time,height,velocity";
    public const char Separator = ',';

    /// <summary>Числа всегда пишутся и читаются с десятичной точкой, независимо от региона Windows.</summary>
    public static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    /// <summary>Формат "R" даёт кратчайшую запись, которая читается обратно без потери точности.</summary>
    internal static string Format(double value) => value.ToString("R", Culture);
}
