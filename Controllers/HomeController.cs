using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NetBoxDashboard.Models;
using NetBoxDashboard.Services;

namespace NetBoxDashboard.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly INetBoxService _netBoxService;

    public HomeController(ILogger<HomeController> logger, INetBoxService netBoxService)
    {
        _logger = logger;
        _netBoxService = netBoxService;
    }

    public async Task<IActionResult> Index()
    {
        var devicesTask = _netBoxService.GetDevicesAsync();
        var racksTask = _netBoxService.GetRacksAsync();

        await Task.WhenAll(devicesTask, racksTask);

        ViewBag.DeviceCount = devicesTask.Result.Count;
        ViewBag.RackCount = racksTask.Result.Count;
        ViewBag.Devices = devicesTask.Result.Results.Take(5).ToList();
        ViewBag.Racks = racksTask.Result.Results.Take(5).ToList();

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
}
