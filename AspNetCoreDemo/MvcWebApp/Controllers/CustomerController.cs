using Microsoft.AspNetCore.Mvc;
using MvcWebApp.Models;

namespace MvcWebApp.Controllers;

public class CustomerController : Controller
{
 
public IActionResult Index(){
       List<Customer> Customers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Payal Said", Email = "payal.said@example.com", PhoneNumber = "123-456-7890" },
        new Customer { Id = 2, Name = "Prachi Madane", Email = "prachi.madane@example.com", PhoneNumber = "123-456-7890" },
        new Customer { Id = 3, Name = "Ishwari Karale", Email = "ishwari.karale@example.com", PhoneNumber = "123-456-7890" }
};
       return View(Customers); 
    }
}
