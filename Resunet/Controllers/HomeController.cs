using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Resunet.Models;
using Resunet.BL.Auth;
using Resunet.BL.Resume;

namespace Resunet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> logger;
    private readonly ICurrentUser currentUser;
    private readonly IResume resume;

    public HomeController(ILogger<HomeController> logger,
        ICurrentUser currentUser,
        IResume resume)
    {
        this.logger = logger;
        this.currentUser = currentUser;
        this.resume = resume;
    }

    public async Task<IActionResult> Index()
    {
        var latestResume = await resume.Search(12);
        return View(latestResume);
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
}

