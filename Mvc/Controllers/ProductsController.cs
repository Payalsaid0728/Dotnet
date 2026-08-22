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
        return View();
    }

[HttpPost]
    public IActionResult Create(Products product)
    {
        return View();
    }
}