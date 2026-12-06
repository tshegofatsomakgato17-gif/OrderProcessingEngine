
using System.Text.Json;
using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class JsonFileService
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public List<OrderInput?>? ReadOrders(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "A valid input file path is required.",
                nameof(filePath));
        }

        var json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<OrderInput?>>(
            json, _options);
    }

    public void SaveReport(string filePath, SalesReport report)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "A valid report file path is required.",
                nameof(filePath));
        }

        ArgumentNullException.ThrowIfNull(report);

        var directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(report, _options);

        File.WriteAllText(filePath, json);
    }
}
