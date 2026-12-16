using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers;

[ApiController]
public class InventoryController : ControllerBase
{
    private static readonly Dictionary<int, int> Stock = new()
    {
        { 1, 10 },
        { 2, 20 }
    };

    [HttpPost("reserve")]
    public IActionResult Reserve(ReserveRequest req)
    {
        if (req.Qty <= 0)
            return BadRequest("Quantity must be positive");

        Stock.TryAdd(req.ProductId, 0);

        if (Stock[req.ProductId] < req.Qty)
            return Conflict("Not enough stock");

        Stock[req.ProductId] -= req.Qty;
        return Ok(new { reserved = true });
    }

    [HttpGet("stock/{productId}")]
    public IActionResult GetStock(int productId)
        => Ok(new
        {
            productId,
            qty = Stock.TryGetValue(productId, out var q) ? q : 0
        });
}

public record ReserveRequest(int ProductId, int Qty);
