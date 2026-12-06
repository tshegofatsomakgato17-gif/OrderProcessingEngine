
using OrderProcessingEngine.Services;

var projectDirectory = FindProjectDirectory();

var inputPath = Path.Combine(AppContext.BaseDirectory, "orders.json");

if (!File.Exists(inputPath))
{
    inputPath = Path.Combine(projectDirectory, "orders.json");
}

var reportsDirectory = Path.Combine(projectDirectory, "Reports");
var reportPath = Path.Combine(reportsDirectory, "sales-report.json");

var fileService = new JsonFileService();
var processor = new OrderProcessor();
var reportGenerator = new ReportGenerator();

try
{
    if (!File.Exists(inputPath))
    {
        Console.WriteLine($"Input file was not found: {inputPath}");
        return;
    }

    var inputOrders = fileService.ReadOrders(inputPath);

    var processingResult = processor.ProcessOrders(inputOrders);

    var report = reportGenerator.GenerateReport(
        processingResult.Orders,
        processingResult.Errors);

    fileService.SaveReport(reportPath, report);

    Console.WriteLine("Order processing completed.");
    Console.WriteLine($"Orders processed: {report.OrdersProcessed}");
    Console.WriteLine($"Total sales: {report.TotalSales:C}");
    Console.WriteLine($"Report saved to: {reportPath}");

    if (report.ProcessingErrors.Count > 0)
    {
        Console.WriteLine(
            $"Orders skipped due to invalid data: {report.ProcessingErrors.Count}");
    }
}
catch (System.Text.Json.JsonException)
{
    Console.WriteLine("The input file contains invalid JSON.");
}
catch (FileNotFoundException)
{
    Console.WriteLine("The required input file could not be found.");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("The application does not have permission to access a file.");
}
catch (IOException ex)
{
    Console.WriteLine($"A file error occurred: {ex.Message}");
}

static string FindProjectDirectory()
{
    DirectoryInfo? directory = new(AppContext.BaseDirectory);

    while (directory is not null)
    {
        if (File.Exists(Path.Combine(
            directory.FullName, "OrderProcessingEngine.csproj")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return Directory.GetCurrentDirectory();
}
