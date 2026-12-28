using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Web.Models;

namespace InventoryManagement.Web.Controllers;

public class HomeController : Controller
{
    [HttpGet("/not-ready/{slug}")]
    public IActionResult NotReady(string slug)
    {
        var link = Navigation.Find(slug);
        return link is null ? NotFound() : View(link);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
