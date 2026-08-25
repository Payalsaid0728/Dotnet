using Microsoft.AspNetCore.Mvc;
using Mvc.Models;
namespace Mvc.Controllers;
public class ProductsController:Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Create()
   {    
        Products theproduct = new Products();
        theproduct.Id = 1;
        theproduct.Name = "Laptop";
        theproduct.Price = 1000;
        theproduct.Description = "High-performance laptop";
        return View(theproduct);
    }

[HttpPost]
    public IActionResult Create(Products product)
    {
        return View();
    }
}