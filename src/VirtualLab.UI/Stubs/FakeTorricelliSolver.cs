using System;
using System.Collections.Generic;
using VirtualLab.Core;

namespace VirtualLab.UI.Stubs;

/// <summary>
/// Временная заглушка расчёта. Папка Stubs удаляется после перехода на Core.
/// </summary>
public sealed class FakeTorricelliSolver : ITorricelliSolver
{
    private const int MaxPoints = 100_000;

    public IReadOnlyList<ValidationError> Validate(TorricelliParameters parameters)
    {
        var errors = new List<ValidationError>();

        if (parameters.Density <= 0)
            errors.Add(new ValidationError(ValidationCodes.InvalidDensity,
                nameof(TorricelliParameters.Density),
                "Плотность должна быть больше нуля"));

        if (parameters.HoleHeight >= parameters.InitialHeight)
            errors.Add(new ValidationError(ValidationCodes.HoleAboveLevel,
                nameof(TorricelliParameters.HoleHeight),
                "Отверстие должно быть ниже начального уровня"));

        return errors;
    }

    public IReadOnlyList<SimulationPoint> Solve(TorricelliParameters parameters)
    {
        // Если параметры невалидны, просто возвращаем пустой список (UI сам покажет ошибку)
        var errors = Validate(parameters);
        if (errors.Count > 0)
            return Array.Empty<SimulationPoint>();

        int steps = CountSteps(parameters);
        var points = new List<SimulationPoint>(steps + 1);

        for (int i = 0; i <= steps; i++)
        {
            double height = parameters.InitialHeight - i * parameters.HeightStep;
            double time = i * parameters.TimeStep;
            double head = Math.Max(0.0, height - parameters.HoleHeight);
            double velocity = Math.Sqrt(2.0 * parameters.Gravity * head);

            points.Add(new SimulationPoint(time, height, velocity));
        }

        return points;
    }

    internal static int CountSteps(TorricelliParameters parameters)
    {
        if (parameters.HeightStep <= 0) return 0; // Защита от деления на ноль

        double steps = Math.Floor(
            (parameters.InitialHeight - parameters.HoleHeight) / parameters.HeightStep + 1e-9);

        // Если шаг ничтожно мал, число шагов может не влезть в int
        if (steps > int.MaxValue - 1) return int.MaxValue - 1;
        if (steps < 0) return 0; // Защита от отрицательных высот

        return (int)steps;
    }
}
