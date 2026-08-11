using ECommercePortal.Models;
using Microsoft.AspNetCore.Mvc;
namespace ECommercePortal.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products= new List<Product >()
        {
            new Product {Id=1,Name="Laptop",Price=55000},
            new Product {Id=2,Name="Mobile",Price=25000},
            new Product {Id=3,Name="Tablet",Price=35000},
            new Product {Id=4,Name="Smart Watch",Price=15000}
        };
        public IActionResult List()
        {
            return View(products);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Product? product =products.FirstOrDefault(p => p.Id==id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult Insert()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Insert(Product product)
        {
            products.Add(product);
            return RedirectToAction("List");
        }
        


        public IActionResult Update(int id)
        {
            Product? product = products.FirstOrDefault(p=>p.Id==id);
            if(product== null)
            {
                return NotFound();
            }
            return View(product);
        }
         [HttpPost]
         public IActionResult Update(Product product)
        {
       Product? existingProduct =products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name=product.Name;
                existingProduct.Price=product.Price;
            }
            return View(product);
        }
        [HttpGet]
        public IActionResult Remove(int id)
        {
            Product? product =products.FirstOrDefault(p=> p.Id==id);
            if(product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Remove(Product product)
        {
            Product? existingProduct=products.FirstOrDefault(p=>p.Id==product.Id);
            if(existingProduct != null)
            {
                products.Remove(existingProduct);
            }
            return RedirectToAction("List");
        }
    }
}