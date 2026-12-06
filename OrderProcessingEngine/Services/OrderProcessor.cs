using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class OrderProcessor
{
    private const decimal PremiumDiscountRate = 0.10m;
    private const decimal BulkDiscountRate = 0.05m;
    private const int BulkQuantityThreshold = 10;

    public ProcessingResult ProcessOrders(List<OrderInput?>? inputOrders)
    {
        var result = new ProcessingResult();

        if (inputOrders is null)
        {
            result.Errors.Add("The input file did not contain an order list.");
            return result;
        }

        foreach (var order in inputOrders)
        {
            if (order is null)
            {
                result.Errors.Add("A null order was skipped.");
                continue;
            }

            var validationError = ValidateOrder(order);
            if (validationError is not null)
            {
                result.Errors.Add($"Order '{order.OrderId ?? "unknown"}' skipped: {validationError}");
                continue;
            }

            decimal subtotal = 0;
            decimal bulkDiscount = 0;

            foreach (var item in order.Items!)
            {
                var lineTotal = item.Quantity * item.UnitPrice;
                subtotal += lineTotal;

                if (item.Quantity >= BulkQuantityThreshold)
                {
                    bulkDiscount += lineTotal * BulkDiscountRate;
                }
            }

            var afterBulkDiscount = subtotal - bulkDiscount;
            var premiumDiscount = string.Equals(
                order.CustomerType, "Premium", StringComparison.OrdinalIgnoreCase)
                ? afterBulkDiscount * PremiumDiscountRate
                : 0m;

            var total = Math.Round(
                afterBulkDiscount - premiumDiscount, 2, MidpointRounding.AwayFromZero);

            result.Orders.Add(new ProcessedOrder
            {
                OrderId = order.OrderId!.Trim(),
                CustomerName = order.CustomerName!.Trim(),
                CustomerType = order.CustomerType!.Trim(),
                OrderDate = order.OrderDate!.Value.Date,
                Subtotal = Math.Round(subtotal, 2),
                BulkDiscount = Math.Round(bulkDiscount, 2),
                PremiumDiscount = Math.Round(premiumDiscount, 2),
                Total = total
            });
        }

        return result;
    }

    private static string? ValidateOrder(OrderInput order)
    {
        if (string.IsNullOrWhiteSpace(order.OrderId))
            return "Missing order ID.";

        if (string.IsNullOrWhiteSpace(order.CustomerName))
            return "Missing customer name.";

        if (string.IsNullOrWhiteSpace(order.CustomerType))
            return "Missing customer type.";

        if (order.OrderDate is null)
            return "Missing order date.";

        if (order.Items is null || order.Items.Count == 0)
            return "Order has no items.";

        foreach (var item in order.Items)
        {
            if (item is null)
                return "Order contains a missing item.";

            if (string.IsNullOrWhiteSpace(item.ProductName))
                return "An item is missing its product name.";

            if (item.Quantity <= 0)
                return $"Invalid quantity for '{item.ProductName}'.";

            if (item.UnitPrice < 0)
                return $"Invalid unit price for '{item.ProductName}'.";
        }

        return null;
    }
}