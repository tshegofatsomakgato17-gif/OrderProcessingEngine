namespace OrderProcessingEngine.Models;

public class SalesReport
{
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
    public int OrdersProcessed { get; set; }
    public decimal TotalSales { get; set; }
    public List<CustomerSales> TopCustomers { get; set; } = [];
    public List<DailySales> SalesPerDay { get; set; } = [];
    public List<string> ProcessingErrors { get; set; } = [];
}

public class CustomerSales
{
    public string CustomerName { get; set; } = "";
    public decimal TotalSpent { get; set; }
}

public class DailySales
{
    public DateTime Date { get; set; }
    public decimal TotalSales { get; set; }
}