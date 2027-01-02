using System;
using System.Collections.Generic;
using System.Linq;


List<Product> products = new List<Product>()
{
    new Product { Id = 1, Name = "Mouse", Price = 500, Quantity = 10, Category = "Electronics" },
    new Product { Id = 2, Name = "Keyboard", Price = 800, Quantity = 15, Category = "Electronics" },
    new Product { Id = 3, Name = "Monitor", Price = 7000, Quantity = 5, Category = "Electronics" },
    new Product { Id = 4, Name = "Laptop", Price = 55000, Quantity = 8, Category = "Electronics" },
    new Product { Id = 5, Name = "Mobile", Price = 35000, Quantity = 12, Category = "Electronics" },
    new Product { Id = 6, Name = "Chair", Price = 3000, Quantity = 20, Category = "Furniture" },
    new Product { Id = 7, Name = "Table", Price = 5000, Quantity = 7, Category = "Furniture" }
};

var result = products.ToList();

foreach (var p in result)
{
    Console.WriteLine($"{p.Name} - ₹{p.Price}");
}