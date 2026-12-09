namespace VirtualLab.Export.Tests;

public class CsvReadTests
{
    [Fact]
    public void Read_AcceptsCrLfAndBlankLines()
    {
        using var file = new TempFile();
        file.WriteAllText("time,height,velocity\r\n0,1,4.2\r\n\r\n0.1,0.99,4.1766\r\n");

        var points = CsvResultReader.Read(file.Path);

        Assert.Equal(2, points.Count);
        Assert.Equal(0.99, points[1].Height);
    }

    [Fact]
    public void Read_WrongHeader_Throws()
    {
        using var file = new TempFile();
        file.WriteAllText("t,h,v\n0,1,2\n");

        Assert.Throws<FormatException>(() => CsvResultReader.Read(file.Path));
    }

    [Fact]
    public void Read_EmptyFile_Throws()
    {
        using var file = new TempFile();
        file.WriteAllText("");

        Assert.Throws<FormatException>(() => CsvResultReader.Read(file.Path));
    }

    [Fact]
    public void Read_WrongColumnCount_ThrowsWithLineNumber()
    {
        using var file = new TempFile();
        file.WriteAllText("time,height,velocity\n0,1,2\n0.1,0.99\n");

        var ex = Assert.Throws<FormatException>(() => CsvResultReader.Read(file.Path));
        Assert.Contains("3", ex.Message);
    }

    [Fact]
    public void Read_DecimalComma_IsRejected()
    {
        using var file = new TempFile();
        file.WriteAllText("time,height,velocity\n0,1;4,2\n");

        Assert.Throws<FormatException>(() => CsvResultReader.Read(file.Path));
    }

    [Fact]
    public void Read_NotANumber_Throws()
    {
        using var file = new TempFile();
        file.WriteAllText("time,height,velocity\n0,abc,2\n");

        Assert.Throws<FormatException>(() => CsvResultReader.Read(file.Path));
    }
}
