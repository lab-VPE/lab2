using VirtualLab.Core;
using VirtualLab.UI.Stubs;

namespace VirtualLab.UI.Services;

/// <summary>Единственное место, где выбирается реализация расчёта.</summary>
public static class SolverProvider
{
    /// <summary>true — заглушка, false — настоящий расчёт из Core.</summary>
    public static bool UseStub { get; set; } = false;

    public static ITorricelliSolver Create()
    {
        if (UseStub)
            return new FakeTorricelliSolver();

        return new TorricelliSolver();
    }
}
