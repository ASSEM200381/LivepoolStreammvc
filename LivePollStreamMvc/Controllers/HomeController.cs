// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;

namespace LivePollStreamMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Poll");
    }
}