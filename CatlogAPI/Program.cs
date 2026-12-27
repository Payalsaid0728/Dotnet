using CatalogAPI.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Products> products = new List<Products>()
    {
        new Products { Id = 1, Name = "Laptop", Price = 55000 },
        new Products { Id = 2, Name = "Mobile", Price = 25000 },
        new Products { Id = 3, Name = "Keyboard", Price = 1500 },
        new Products { Id = 4, Name = "Mouse", Price = 500 },
        new Products { Id = 5, Name = "Monitor", Price = 12000 }
    };


app.MapGet("/", () => "Hello World!");

app.MapGet("/api/products", () =>
{
    return  products ;
});

app.MapGet("/api/products/{id}", (int id) =>
{
    var product = products.Find(p => p.Id == id);
    return product is not null
        ? Results.Ok(product) : Results.NotFound("Product not found");
});


app.MapPost("/api/products", (Products product) =>
{
    Console.WriteLine("New Product");
    Console.WriteLine(product.Name + " "+ product.Price);
});

// UPDATE - Modify existing product
app.MapPut("/products/{id}", (int id, Products updatedProduct) =>
{
    var product = products.Find(p => p.Id == id);
    if (product is null)
        return Results.NotFound("Product not found");

    product.Name = updatedProduct.Name;
    product.Price = updatedProduct.Price;
    return Results.Ok(product);
});

// DELETE - Remove product
app.MapDelete("/products/{id}", (int id) =>
{
    var product = products.Find(p => p.Id == id);
    if (product is null)
        return Results.NotFound("Product not found");

    products.Remove(product);
    return Results.Ok("Product deleted successfully");
});

app.Run();