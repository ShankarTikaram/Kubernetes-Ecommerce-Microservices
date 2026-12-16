using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

public class ShopController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly ILogger<ShopController> _logger;

    public ShopController(IHttpClientFactory factory, ILogger<ShopController> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var catalog = _factory.CreateClient("catalog");
            var products = await catalog.GetFromJsonAsync<List<ProductVm>>("/products");
            return View(products ?? new List<ProductVm>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load products from Catalog service.");
            TempData["result"] = "❌ Catalog service not reachable.";
            return View(new List<ProductVm>());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Order(int productId, int qty)
    {
        if (qty <= 0) qty = 1;

        try
        {
            var orders = _factory.CreateClient("orders");

            var payload = new
            {
                customer = "Demo customer",
                items = new[] { new { productId, qty } }
            };

            var resp = await orders.PostAsJsonAsync("/orders", payload);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("Order failed. Status={Status} Body={Body}", resp.StatusCode, body);
                TempData["result"] = $"❌ Order failed: {resp.StatusCode}\n{body}";
                return RedirectToAction("Index");
            }

            _logger.LogInformation("Order created for ProductId={ProductId} Qty={Qty}. Response={Body}",
                productId, qty, body);

            TempData["result"] = body;
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Orders service not reachable.");
            TempData["result"] = "❌ Orders service not reachable.";
            return RedirectToAction("Index");
        }
    }
}

public record ProductVm(int Id, string Name, decimal Price);
