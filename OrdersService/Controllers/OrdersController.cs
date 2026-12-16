using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace OrdersService.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ILogger<OrdersController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateOrderRequest req,
        IHttpClientFactory httpClientFactory,
        IPublishEndpoint publishEndpoint)
    {
        _logger.LogInformation("ORDER REQUEST → Customer={Customer}, Items={Items}",
            req.Customer,
            string.Join(", ", req.Items.Select(i => $"(ProductId={i.ProductId},Qty={i.Qty})")));

        var inventory = httpClientFactory.CreateClient("inventory");

        foreach (var item in req.Items)
        {
            var resp = await inventory.PostAsJsonAsync(
                "/reserve",
                new { productId = item.ProductId, qty = item.Qty });

            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("RESERVE FAILED → ProductId={ProductId}, Qty={Qty}",
                    item.ProductId, item.Qty);

                return Conflict($"Reserve failed for product {item.ProductId}");
            }
        }

        var orderId = Guid.NewGuid();

        _logger.LogInformation("ORDER CREATED → OrderId={OrderId}, Customer={Customer}",
            orderId, req.Customer);

        await publishEndpoint.Publish(
            new OrderCreated(orderId, req.Customer, DateTime.UtcNow));

        _logger.LogInformation("ORDER PUBLISHED TO RABBITMQ → OrderId={OrderId}", orderId);

        return Ok(new { orderId, status = "Created" });
    }
}

public record CreateOrderRequest(string Customer, List<OrderItem> Items);
public record OrderItem(int ProductId, int Qty);
