using System.Collections.Concurrent;
using CatalogAPIMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogAPIMVC.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly ConcurrentDictionary<int, Product> Products = new(
        new[]
        {
            new Product { Id = 1, ProductName = "Laptop", Price = 55000, Quantity = 10, Category = "Electronics" },
            new Product { Id = 2, ProductName = "Mobile", Price = 25000, Quantity = 20, Category = "Electronics" },
            new Product { Id = 3, ProductName = "Keyboard", Price = 1500, Quantity = 30, Category = "Accessories" },
            new Product { Id = 4, ProductName = "Mouse", Price = 500, Quantity = 40, Category = "Accessories" },
            new Product { Id = 5, ProductName = "Monitor", Price = 12000, Quantity = 15, Category = "Electronics" }
        }.ToDictionary(product => product.Id));
    private static int _nextId = 5;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return Ok(Products.Values.OrderBy(product => product.Id));
    }

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        return Products.TryGetValue(id, out var product) ? Ok(product) : NotFound();
    }

    [HttpPost]
    public ActionResult<Product> Insert(Product product)
    {
        product.Id = Interlocked.Increment(ref _nextId);
        Products[product.Id] = product;
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Product productToUpdate)
    {
        if (productToUpdate.Id != 0 && productToUpdate.Id != id)
        {
            return BadRequest("The route ID must match the product ID.");
        }

        if (!Products.TryGetValue(id, out var existingProduct))
        {
            return NotFound();
        }

        var updatedProduct = new Product
        {
            Id = id,
            ProductName = productToUpdate.ProductName,
            Price = productToUpdate.Price,
            Quantity = productToUpdate.Quantity,
            Category = productToUpdate.Category
        };

        return Products.TryUpdate(id, updatedProduct, existingProduct) ? NoContent() : Conflict();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remove(int id)
    {
        return Products.TryRemove(id, out _) ? NoContent() : NotFound();
    }
}
