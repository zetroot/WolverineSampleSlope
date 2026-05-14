using Wolverine;

// Messages
public record PlaceOrder(Guid OrderId, string ProductName, int Quantity, decimal Price);
public record ProcessPayment(Guid OrderId, decimal Amount);

// Saga state
public class OrderSaga : Saga
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "New";

    // Step 1: Reserve inventory — initiates the saga
    public static (OrderSaga, ProcessPayment) Start(PlaceOrder cmd, ILogger<OrderSaga> logger)
    {
        logger.LogInformation(
            "Step 1 — Reserving inventory for order {OrderId}: {Quantity}x {Product}",
            cmd.OrderId, cmd.Quantity, cmd.ProductName);

        var saga = new OrderSaga
        {
            Id = cmd.OrderId,
            ProductName = cmd.ProductName,
            Quantity = cmd.Quantity,
            Price = cmd.Price,
            Status = "InventoryReserved"
        };

        var payment = new ProcessPayment(cmd.OrderId, cmd.Price * cmd.Quantity);
        return (saga, payment);
    }

    // Step 2: Process payment — completes the saga
    public void Handle(ProcessPayment cmd, ILogger<OrderSaga> logger)
    {
        logger.LogInformation(
            "Step 2 — Processing payment {Amount:C} for order {OrderId}",
            cmd.Amount, Id);

        Status = "Completed";
        MarkCompleted();

        logger.LogInformation("Order {OrderId} saga completed successfully", Id);
    }
}