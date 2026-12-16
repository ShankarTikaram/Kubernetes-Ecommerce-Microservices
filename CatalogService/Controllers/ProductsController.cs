using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products = new()
    {
        new Product(1, "Keyboard", 25),
        new Product(2, "Mouse", 15)
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
        => Ok(Products);

    [HttpPost]
    public ActionResult<Product> Create(ProductCreate req)
    {
        var id = Products.Max(p => p.Id) + 1;
        var product = new Product(id, req.Name, req.Price);
        Products.Add(product);
        return Created($"/products/{id}", product);
    }
}

public record Product(int Id, string Name, decimal Price);
public record ProductCreate(string Name, decimal Price);
