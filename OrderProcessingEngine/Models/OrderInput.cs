namespace OrderProcessingEngine.Models;

public class OrderInput
{
    public string? OrderId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerType { get; set; }
    public DateTime? OrderDate { get; set; }
    public List<OrderItemInput>? Items { get; set; }
}

public class OrderItemInput
{
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}