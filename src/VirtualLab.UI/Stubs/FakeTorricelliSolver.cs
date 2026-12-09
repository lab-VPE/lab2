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
        var errors = Validate(parameters);
        if (errors.Count > 0)
            throw new ParameterValidationException(errors);

        // 1e-9 — запас на погрешность деления дробных чисел
        double steps = Math.Floor(
            (parameters.InitialHeight - parameters.HoleHeight) / parameters.HeightStep + 1e-9);

        // Защита от нулевого, отрицательного и слишком мелкого шага
        if (!(steps >= 0 && steps < MaxPoints))
            throw new InvalidOperationException(
                "Шаг по высоте должен быть больше нуля и не слишком мал");

        var points = new List<SimulationPoint>();

        for (int i = 0; i <= (int)steps; i++)
        {
            double height = parameters.InitialHeight - i * parameters.HeightStep;
            double time = i * parameters.TimeStep;
            double head = Math.Max(0, height - parameters.HoleHeight);
            double velocity = Math.Sqrt(2 * parameters.Gravity * head);

            points.Add(new SimulationPoint(time, height, velocity));
        }

        return points;
    }
}
