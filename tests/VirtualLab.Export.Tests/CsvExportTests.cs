using System.Globalization;
using VirtualLab.Core;

namespace VirtualLab.Export.Tests;

public class CsvExportTests
{
    private static readonly TorricelliParameters Example = new(1000, 1.0, 0.1, 0.01, 0.1);

    private readonly CsvResultExporter _exporter = new();

    [Fact]
    public void Export_WritesHeaderAndOneLinePerPoint()
    {
        using var file = new TempFile();
        var points = new[]
        {
            new SimulationPoint(0, 1, 4.2),
            new SimulationPoint(0.1, 0.99, 4.1766),
        };

        _exporter.Export(points, file.Path);

        var lines = file.ReadAllText().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(new[] { "time,height,velocity", "0,1,4.2", "0.1,0.99,4.1766" }, lines);
    }

    [Fact]
    public void Export_EmptyList_WritesHeaderOnly()
    {
        using var file = new TempFile();

        _exporter.Export(Array.Empty<SimulationPoint>(), file.Path);

        Assert.Equal("time,height,velocity\n", file.ReadAllText());
    }

    [Fact]
    public void Export_UsesDecimalPoint_EvenWithRussianCulture()
    {
        using var file = new TempFile();
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
            _exporter.Export(new[] { new SimulationPoint(0.1, 0.99, 4.1766) }, file.Path);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        string text = file.ReadAllText();
        Assert.Contains("0.1,0.99,4.1766", text);
        Assert.DoesNotContain(';', text);
    }

    [Fact]
    public void Export_DoesNotWriteBom()
    {
        using var file = new TempFile();

        _exporter.Export(Array.Empty<SimulationPoint>(), file.Path);

        var bytes = File.ReadAllBytes(file.Path);
        Assert.Equal((byte)'t', bytes[0]);
    }

    [Fact]
    public void Export_ThenRead_ReturnsIdenticalPoints()
    {
        using var file = new TempFile();
        var points = new TorricelliSolver().Solve(Example);

        _exporter.Export(points, file.Path);
        var loaded = CsvResultReader.Read(file.Path);

        Assert.Equal(points.Count, loaded.Count);
        Assert.Equal(points, loaded); // record-равенство: числа совпадают до последнего бита
    }

    [Fact]
    public void Export_Overwrites_ExistingFile()
    {
        using var file = new TempFile();
        file.WriteAllText("старое содержимое, которое должно исчезнуть\n1,2,3,4,5\n");

        _exporter.Export(new[] { new SimulationPoint(0, 1, 2) }, file.Path);

        Assert.Equal("time,height,velocity\n0,1,2\n", file.ReadAllText());
    }

    [Fact]
    public void Export_NullPoints_Throws()
    {
        using var file = new TempFile();

        Assert.Throws<ArgumentNullException>(() => _exporter.Export(null!, file.Path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Export_EmptyPath_Throws(string path)
    {
        Assert.Throws<ArgumentException>(() => _exporter.Export(Array.Empty<SimulationPoint>(), path));
    }
}
