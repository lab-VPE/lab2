using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>Содержимое JSON-файла результата.</summary>
/// <param name="Parameters">Параметры расчёта (null, если они не сохранялись).</param>
/// <param name="Points">Точки результата.</param>
public sealed record ResultFile(
    TorricelliParameters? Parameters,
    IReadOnlyList<SimulationPoint> Points);
