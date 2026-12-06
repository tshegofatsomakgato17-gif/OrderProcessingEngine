
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

namespace OrderProcessingEngine.Tests;

public class OrderProcessorTests
{
    private readonly OrderProcessor _processor = new();

    [Fact]
    public void ProcessOrders_AppliesBulkAndPremiumDiscounts()
    {
        var orders = new List<OrderInput?>
        {
            new()
            {
                OrderId = "ORD-1",
                CustomerName = "Amina",
                CustomerType = "Premium",
                OrderDate = new DateTime(2026, 12, 1),
                Items =
                [
                    new OrderItemInput
                    {
                        ProductName = "Notebook",
                        Quantity = 10,
                        UnitPrice = 10m
                    }
                ]
            }
        };

        var result = _processor.ProcessOrders(orders);

        Assert.Single(result.Orders);
        Assert.Equal(100m, result.Orders[0].Subtotal);
        Assert.Equal(5m, result.Orders[0].BulkDiscount);
        Assert.Equal(9.5m, result.Orders[0].PremiumDiscount);
        Assert.Equal(85.5m, result.Orders[0].Total);
    }

    [Fact]
    public void ProcessOrders_SkipsOrderWithInvalidQuantity()
    {
        var orders = new List<OrderInput?>
        {
            new()
            {
                OrderId = "ORD-2",
                CustomerName = "David",
                CustomerType = "Standard",
                OrderDate = DateTime.Today,
                Items =
                [
                    new OrderItemInput
                    {
                        ProductName = "Pen",
                        Quantity = 0,
                        UnitPrice = 10m
                    }
                ]
            }
        };

        var result = _processor.ProcessOrders(orders);

        Assert.Empty(result.Orders);
        Assert.Single(result.Errors);
    }

    [Fact]
    public void ProcessOrders_HandlesNullInput()
    {
        var result = _processor.ProcessOrders(null);

        Assert.Empty(result.Orders);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void ReportGenerator_GroupsSalesByCustomerAndDay()
    {
        var orders = new List<ProcessedOrder>
        {
            new()
            {
                OrderId = "ORD-1",
                CustomerName = "Amina",
                OrderDate = new DateTime(2026, 12, 1),
                Total = 100m
            },
            new()
            {
                OrderId = "ORD-2",
                CustomerName = "Amina",
                OrderDate = new DateTime(2026, 12, 1),
                Total = 50m
            },
            new()
            {
                OrderId = "ORD-3",
                CustomerName = "David",
                OrderDate = new DateTime(2026, 12, 2),
                Total = 75m
            }
        };

        var report = new ReportGenerator().GenerateReport(orders);

        Assert.Equal(225m, report.TotalSales);
        Assert.Equal(2, report.TopCustomers.Count);
        Assert.Equal("Amina", report.TopCustomers[0].CustomerName);
        Assert.Equal(150m, report.TopCustomers[0].TotalSpent);
        Assert.Equal(2, report.SalesPerDay.Count);
        Assert.Equal(150m, report.SalesPerDay[0].TotalSales);
    }
    [Fact]
    public void ProcessOrders_SkipsOrderWithNegativeUnitPrice()
    {
        var orders = new List<OrderInput?>
    {
        new()
        {
            OrderId = "ORD-3",
            CustomerName = "Lebo",
            CustomerType = "Standard",
            OrderDate = DateTime.Today,
            Items =
            [
                new OrderItemInput
                {
                    ProductName = "Calculator",
                    Quantity = 1,
                    UnitPrice = -50m
                }
            ]
        }
    };

        var result = _processor.ProcessOrders(orders);

        Assert.Empty(result.Orders);
        Assert.Single(result.Errors);
    }
}
