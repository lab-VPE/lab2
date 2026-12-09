using System.Globalization;
using System.Text.Json;
using VirtualLab.Core;

namespace VirtualLab.Export.Tests;

public class JsonExportTests
{
    private static readonly TorricelliParameters Example = new(1000, 1.0, 0.1, 0.01, 0.1);

    [Fact]
    public void Export_WritesCamelCasePointsArray()
    {
        using var file = new TempFile();
        var points = new[] { new SimulationPoint(0.1, 0.99, 4.1766) };

        new JsonResultExporter().Export(points, file.Path);

        using var doc = JsonDocument.Parse(file.ReadAllText());
        var point = doc.RootElement.GetProperty("points")[0];
        Assert.Equal(0.1, point.GetProperty("time").GetDouble());
        Assert.Equal(0.99, point.GetProperty("height").GetDouble());
        Assert.Equal(4.1766, point.GetProperty("velocity").GetDouble());
    }

    [Fact]
    public void Export_WithParameters_WritesParametersObject()
    {
        using var file = new TempFile();

        new JsonResultExporter(Example).Export(new[] { new SimulationPoint(0, 1, 4.2) }, file.Path);

        using var doc = JsonDocument.Parse(file.ReadAllText());
        var p = doc.RootElement.GetProperty("parameters");
        Assert.Equal(1000, p.GetProperty("density").GetDouble());
        Assert.Equal(1.0, p.GetProperty("initialHeight").GetDouble());
        Assert.Equal(0.1, p.GetProperty("holeHeight").GetDouble());
        Assert.Equal(0.01, p.GetProperty("heightStep").GetDouble());
        Assert.Equal(0.1, p.GetProperty("timeStep").GetDouble());
        Assert.Equal(9.8, p.GetProperty("gravity").GetDouble());
    }

    [Fact]
    public void Export_WithoutParameters_OmitsParametersField()
    {
        using var file = new TempFile();

        new JsonResultExporter().Export(new[] { new SimulationPoint(0, 1, 4.2) }, file.Path);

        using var doc = JsonDocument.Parse(file.ReadAllText());
        Assert.False(doc.RootElement.TryGetProperty("parameters", out _));
    }

    [Fact]
    public void Export_UsesDecimalPoint_EvenWithRussianCulture()
    {
        using var file = new TempFile();
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
            new JsonResultExporter().Export(new[] { new SimulationPoint(0.1, 0.99, 4.1766) }, file.Path);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        Assert.Contains("0.99", file.ReadAllText());
    }

    [Fact]
    public void Export_ThenRead_ReturnsIdenticalParametersAndPoints()
    {
        using var file = new TempFile();
        var points = new TorricelliSolver().Solve(Example);

        new JsonResultExporter(Example).Export(points, file.Path);
        var loaded = JsonResultReader.Read(file.Path);

        Assert.Equal(Example, loaded.Parameters);
        Assert.Equal(points, loaded.Points);
    }

    [Fact]
    public void Export_ThenRead_WithoutParameters_ReturnsNullParameters()
    {
        using var file = new TempFile();

        new JsonResultExporter().Export(Array.Empty<SimulationPoint>(), file.Path);
        var loaded = JsonResultReader.Read(file.Path);

        Assert.Null(loaded.Parameters);
        Assert.Empty(loaded.Points);
    }

    [Fact]
    public void Read_InvalidJson_Throws()
    {
        using var file = new TempFile();
        file.WriteAllText("{ это не json");

        Assert.Throws<FormatException>(() => JsonResultReader.Read(file.Path));
    }

    [Fact]
    public void Read_MissingPoints_Throws()
    {
        using var file = new TempFile();
        file.WriteAllText("{ \"parameters\": null }");

        Assert.Throws<FormatException>(() => JsonResultReader.Read(file.Path));
    }

    [Fact]
    public void Export_NullPoints_Throws()
    {
        using var file = new TempFile();

        Assert.Throws<ArgumentNullException>(() => new JsonResultExporter().Export(null!, file.Path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Export_EmptyPath_Throws(string path)
    {
        Assert.Throws<ArgumentException>(() => new JsonResultExporter().Export(Array.Empty<SimulationPoint>(), path));
    }
}
