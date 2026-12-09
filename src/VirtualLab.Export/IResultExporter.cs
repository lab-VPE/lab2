using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>Сохраняет результат расчёта в файл.</summary>
public interface IResultExporter
{
    /// <summary>Записывает точки в файл по указанному пути (существующий файл перезаписывается).</summary>
    void Export(IReadOnlyList<SimulationPoint> points, string path);
}
