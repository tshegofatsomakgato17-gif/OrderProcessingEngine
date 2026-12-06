using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class ReportGenerator
{
    public SalesReport GenerateReport(
        List<ProcessedOrder> orders,
        List<string>? errors = null)
    {
        return new SalesReport
        {
            OrdersProcessed = orders.Count,
            TotalSales = orders.Sum(order => order.Total),

            TopCustomers = orders
                .GroupBy(order => order.CustomerName)
                .Select(group => new CustomerSales
                {
                    CustomerName = group.Key,
                    TotalSpent = group.Sum(order => order.Total)
                })
                .OrderByDescending(customer => customer.TotalSpent)
                .ThenBy(customer => customer.CustomerName)
                .Take(5)
                .ToList(),

            SalesPerDay = orders
                .GroupBy(order => order.OrderDate.Date)
                .Select(group => new DailySales
                {
                    Date = group.Key,
                    TotalSales = group.Sum(order => order.Total)
                })
                .OrderBy(day => day.Date)
                .ToList(),

            ProcessingErrors = errors ?? []
        };
    }
}