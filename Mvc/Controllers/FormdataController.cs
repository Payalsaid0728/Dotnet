using Microsoft.AspNetCore.Mvc;
using Mvc.Models.Formdata;
public class FormdataController : Controller
{
    public IActionResult Index()
    {
       
        return View();
    }
    [HttpPost]
    public IActionResult Index(Formdata formdata)
    {
        
        return View(formdata);
    }
}