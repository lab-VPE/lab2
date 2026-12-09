namespace VirtualLab.Export.Tests;

/// <summary>Временный файл, который удаляется после теста.</summary>
internal sealed class TempFile : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(
        System.IO.Path.GetTempPath(), "virtuallab-" + Guid.NewGuid().ToString("N") + ".tmp");

    public string ReadAllText() => File.ReadAllText(Path);

    public void WriteAllText(string text) => File.WriteAllText(Path, text);

    public void Dispose()
    {
        if (File.Exists(Path))
            File.Delete(Path);
    }
}
