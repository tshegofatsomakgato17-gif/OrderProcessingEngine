namespace OrderProcessingEngine.Models;

public class ProcessedOrder
{
    public string OrderId { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string CustomerType { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal BulkDiscount { get; set; }
    public decimal PremiumDiscount { get; set; }
    public decimal Total { get; set; }
}

public class ProcessingResult
{
    public List<ProcessedOrder> Orders { get; set; } = [];
    public List<string> Errors { get; set; } = [];
}