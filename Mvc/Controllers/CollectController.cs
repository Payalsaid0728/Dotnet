using Microsoft.AspNetCore.Mvc;
using Mvc.Models.Formdata;

public class CollectController:Controller{
public IActionResult Index()
{
    return View();
}

[HttpPost]
public IActionResult Index(Formdata formdata)
{
        if (ModelState.IsValid)
        {
            return View("Result",formdata);
        }
        return View(formdata);
}
public IActionResult Result(Formdata formdata)
    {
        return View(formdata);
    }
public IActionResult Select()
    {
        List<string> items=new List<string>
        {
            "Windows",
            "Linux",
            "Ubantu",
        };
        ViewBag.Items=items;
        return View();
    }
[HttpPost]
public IActionResult Select(Formdata formdata)
    {
        if (ModelState.IsValid)
        {
            return View("Result",formdata);
        }
        return View(formdata);
    }
}