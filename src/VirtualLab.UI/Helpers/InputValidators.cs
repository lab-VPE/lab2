using System.Globalization;

namespace VirtualLab.UI.Helpers;

/// <summary>Результат проверки одного поля ввода.</summary>
public readonly record struct FieldCheck(bool Valid, string Message);

/// <summary>Проверяет, что введено число. Физический смысл проверяет Core.</summary>
public static class InputValidators
{
    /// <summary>Разбирает число; разделителем может быть запятая или точка.</summary>
    public static bool TryParse(string? text, out double value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        string normalized = text.Trim().Replace(',', '.');

        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && double.IsFinite(value);
    }

    public static FieldCheck Check(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new FieldCheck(false, "Введите число");

        if (!TryParse(text, out _))
            return new FieldCheck(false, "Введите число, например 0,5");

        return new FieldCheck(true, "");
    }
}
