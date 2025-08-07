using Microsoft.AspNetCore.Mvc;

namespace ClassifiedAds.BackgroundJobs.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var result = new { Message = "Hello from ClassifiedAds.BackgroundJobs!" };
        return Json(result);
    }
}