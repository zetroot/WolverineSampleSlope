using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

public record CreateOrderRequest(string ProductName, int Quantity, decimal Price);

public static class OrderEndpoint
{
    [WolverinePost("/orders")]
    public static (IResult, PlaceOrder) Post([FromBody] CreateOrderRequest request)
    {
        var orderId = Guid.NewGuid();
        var order = new PlaceOrder(orderId, request.ProductName, request.Quantity, request.Price);
        return (Results.Accepted($"/orders/{orderId}", new { OrderId = orderId, Status = "Processing" }), order);
    }
}