using Microsoft.AspNetCore.Mvc;

namespace WmsMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}