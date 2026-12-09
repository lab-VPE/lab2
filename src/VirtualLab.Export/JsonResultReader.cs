using System.Text.Json;
using VirtualLab.Core;

namespace VirtualLab.Export;

/// <summary>Чтение JSON, записанного <see cref="JsonResultExporter"/>.</summary>
public static class JsonResultReader
{
    private sealed class Dto
    {
        public TorricelliParameters? Parameters { get; set; }
        public List<SimulationPoint>? Points { get; set; }
    }

    /// <exception cref="FormatException">Файл не является корректным JSON результата.</exception>
    public static ResultFile Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        Dto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<Dto>(File.ReadAllText(path), JsonFormat.Options);
        }
        catch (JsonException ex)
        {
            throw new FormatException("Файл не является корректным JSON результата: " + ex.Message, ex);
        }

        if (dto?.Points is null)
            throw new FormatException("В JSON нет массива \"points\".");

        return new ResultFile(dto.Parameters, dto.Points);
    }
}
