using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Avalonia;
using VirtualLab.Core;

namespace VirtualLab.UI.Controls;

/// <summary>График скорости истечения от времени.</summary>
public class VelocityByTimeChart : UserControl
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private readonly CartesianChart _chart;

    public VelocityByTimeChart()
    {
        // Цвета не задаём: библиотека сама подбирает их под светлую и тёмную тему
        _chart = new CartesianChart
        {
            Series = Array.Empty<ISeries>(),
            XAxes = new[] { CreateAxis("Время t, с") },
            YAxes = new[] { CreateAxis("Скорость υ, м/с") }
        };

        Content = _chart;
    }

    /// <summary>Обновляет график.</summary>
    public void SetData(IReadOnlyList<SimulationPoint> points)
    {
        var values = points
            .Select(p => new ObservablePoint(p.Time, p.Velocity))
            .ToArray();

        var line = new LineSeries<ObservablePoint>
        {
            Values = values,
            // Без маркеров и анимации: так большие ряды рисуются быстрее
            GeometrySize = 0,
            GeometryFill = null,
            GeometryStroke = null,
            Fill = null,
            LineSmoothness = 0,
            AnimationsSpeed = TimeSpan.Zero,
            // Подсказка при наведении на точку
            XToolTipLabelFormatter = point =>
                $"t = {Format(point.Coordinate.SecondaryValue)} с",
            YToolTipLabelFormatter = point =>
                $"υ = {Format(point.Coordinate.PrimaryValue)} м/с"
        };

        _chart.Series = new ISeries[] { line };
    }

    /// <summary>Очищает график.</summary>
    public void Clear() => _chart.Series = Array.Empty<ISeries>();

    private static Axis CreateAxis(string name) => new()
    {
        Name = name,
        NameTextSize = 13,
        TextSize = 12,
        Labeler = Format
    };

    private static string Format(double value) => value.ToString("0.####", Russian);
}
