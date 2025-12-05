using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GBC_Ticketing_Group_101.Models;

namespace GBC_Ticketing_Group_101.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult HandleStatusCode(int code)
    {
        if (code == 404)
        {
            return View("Error404");
        }

        return View("Error");
    }

    public IActionResult Error500()
    {
        return View("Error500");
    }
}
