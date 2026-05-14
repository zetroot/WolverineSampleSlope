using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Wolverine;
using Wolverine.Tracking;

[TestFixture]
public class OrderEndpointTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public async Task TearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Test]
    public async Task Post_Orders_PublishesPlaceOrderCommandToStartSaga()
    {
        var request = new CreateOrderRequest("Widget Pro", 3, 99.99m);

        HttpResponseMessage? response = null;
        var session = await _factory.Services.TrackActivity()
            .ExecuteAndWaitAsync((Func<IMessageContext, Task>)(async _ =>
            {
                response = await _client.PostAsJsonAsync("/orders", request);
            }));

        // HTTP-ответ — 202 Accepted с автосгенерированным OrderId
        Assert.That(response!.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));

        // PlaceOrder опубликован — это команда, которая запускает сагу
        var placeOrder = session.Sent.SingleMessage<PlaceOrder>();
        Assert.That(placeOrder.ProductName, Is.EqualTo("Widget Pro"));
        Assert.That(placeOrder.Quantity, Is.EqualTo(3));
        Assert.That(placeOrder.Price, Is.EqualTo(99.99m));
        Assert.That(placeOrder.OrderId, Is.Not.EqualTo(Guid.Empty));
    }
}