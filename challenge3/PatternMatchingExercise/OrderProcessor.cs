namespace OrderProcessing;

// Base class for orders
public abstract class Order
{
    public string OrderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

// Different types of orders
public class StandardOrder : Order
{
    public string CustomerName { get; set; } = string.Empty;
}

public class ExpressOrder : Order
{
    public string CustomerName { get; set; } = string.Empty;
    public DateTime DeliveryTime { get; set; }
}

public class BulkOrder : Order
{
    public string CompanyName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class InternationalOrder : Order
{
    public string CustomerName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal CustomsFee { get; set; }
}

public class SuperFastOrder : Order
{
    public string CustomerName { get; set; } = string.Empty;
    public DateTime DeliveryTime { get; set; }
    public decimal CustomsFee { get; set; }
}

public class OrderProcessor
{
    public void ProcessOrders()
    {
        List<Order> orders = GetSampleOrders();

        ClassifyOrders(orders);

        foreach (Order order in orders)
        {
            // TODO: This type checking can be simplified with pattern matching!
            ProcessOrder(order);
        }
    }

    private void ProcessOrder(Order order)
    {
        Console.WriteLine(order switch
        {
            StandardOrder standardOrder =>
                $"Standard Order {standardOrder.OrderId} for {standardOrder.CustomerName}:" +
                $"${standardOrder.Amount:F2} (Fee: ${CalculateStandardFee(standardOrder):F2})",

            ExpressOrder expressOrder =>
                $"Express Order {expressOrder.OrderId} for {expressOrder.CustomerName}:" +
                $"${expressOrder.Amount:F2} (Fee: ${CalculateExpressFee(expressOrder):F2}, Delivery: {expressOrder.DeliveryTime:g})",

            BulkOrder bulkOrder =>
                $"Bulk Order {bulkOrder.OrderId} for {bulkOrder.CompanyName}:" +
                $"${bulkOrder.Amount:F2} (Fee: ${CalculateBulkFee(bulkOrder):F2}, Qty: {bulkOrder.Quantity})",

            InternationalOrder intlOrder =>
                $"International Order {intlOrder.OrderId} for {intlOrder.CustomerName} ({intlOrder.Country}):" +
                $"${intlOrder.Amount:F2} (Fee: ${CalculateInternationalFee(intlOrder):F2})",

            SuperFastOrder superFastOrder =>
                $"Super Fast Order {superFastOrder.OrderId} for {superFastOrder.CustomerName}:" +
                $"${superFastOrder.Amount:F2} (Fee: ${CalculateSuperFastFee(superFastOrder):F2}, Delivery: {superFastOrder.DeliveryTime:g})",

            _ => $"Unknown order type for {order.OrderId}"
        });
    }

    private void ClassifyOrders(List<Order> orders)
    {
        Console.WriteLine(orders switch
        {
            [] => "Order is empty",
            [_] => "Single order",
            [_, ..] => "Multiple orders"
        });
    }

    private decimal CalculateSuperFastFee(SuperFastOrder order)
    {
        TimeSpan timeUntilDelivery = order.DeliveryTime - DateTime.Now;

        return timeUntilDelivery.TotalHours switch
        {
            <= 0 => 1_000.00m,
            < 1 => 50.00m,
            < 3 => 15.00m,
            < 6 => 9.00m,
            < 12 => 7.00m,
            < 24 => 5.00m,
            _ => 10.00m
        };
    }

    private decimal CalculateStandardFee(StandardOrder order)
    {
        return order.Amount switch
        {
            < 50 => 5.00m,
            < 100 => 3.00m,
            >= 100 => 0.00m
        };
    }

    private decimal CalculateExpressFee(ExpressOrder order)
    {
        decimal baseFee = 15.00m;
        TimeSpan timeUntilDelivery = order.DeliveryTime - DateTime.Now;

        return timeUntilDelivery.TotalHours switch
        {
            < 4 => baseFee += 10.00m,
            < 24 => baseFee += 5.00m,
            _ => baseFee
        };
    }

    private decimal CalculateBulkFee(BulkOrder order)
    {
        return order.Quantity switch
        {
            < 10 => order.Amount * 0.05m,
            < 50 => order.Amount * 0.03m,
            < 100 => order.Amount * 0.02m,
            >= 100 => order.Amount * 0.01m,
        };
    }

    private decimal CalculateInternationalFee(InternationalOrder order)
    {
        decimal baseFee = order.Country switch
        {
            "Canada" or "Mexico" => 10.00m,
            "UK" or "Germany" or "France" => 15.00m,
            "Australia" or "Japan" => 25.00m,
            _ => 20.00m
        };

        return baseFee + order.CustomsFee;
    }

    private List<Order> GetSampleOrders()
    {
        return
        [
            new StandardOrder { OrderId = "S001", CustomerName = "Alice Johnson", Amount = 45.99m },
            new StandardOrder { OrderId = "S002", CustomerName = "Bob Smith", Amount = 125.50m },
            new ExpressOrder { OrderId = "E001", CustomerName = "Carol White", Amount = 89.99m, DeliveryTime = DateTime.Now.AddHours(3) },
            new ExpressOrder { OrderId = "E002", CustomerName = "David Brown", Amount = 199.00m, DeliveryTime = DateTime.Now.AddHours(12) },
            new BulkOrder { OrderId = "B001", CompanyName = "TechCorp Inc", Amount = 5000.00m, Quantity = 75 },
            new BulkOrder { OrderId = "B002", CompanyName = "Retail Plus", Amount = 15000.00m, Quantity = 150 },
            new InternationalOrder { OrderId = "I001", CustomerName = "Emma Davis", Amount = 299.99m, Country = "Canada", CustomsFee = 15.00m },
            new InternationalOrder { OrderId = "I002", CustomerName = "Frank Wilson", Amount = 450.00m, Country = "Japan", CustomsFee = 45.00m },
            new SuperFastOrder { OrderId = "SF001", CustomerName = "Helmut Flao", Amount = 149.00m, DeliveryTime = DateTime.Now.AddHours(48) },
            new SuperFastOrder { OrderId = "SF002", CustomerName = "Gertrude Bauer", Amount = 299.00m, DeliveryTime = DateTime.Now.AddHours(0) }
        ];
    }
}
