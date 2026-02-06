using Microsoft.AspNetCore.Mvc;
using NetBoxDashboard.Services;

namespace NetBoxDashboard.Controllers;

public class RacksController : Controller
{
    private readonly INetBoxService _netBoxService;
    private readonly ILogger<RacksController> _logger;

    public RacksController(INetBoxService netBoxService, ILogger<RacksController> logger)
    {
        _netBoxService = netBoxService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var response = await _netBoxService.GetRacksAsync();
        return View(response.Results);
    }

    public async Task<IActionResult> Details(int id)
    {
        var rack = await _netBoxService.GetRackAsync(id);

        if (rack == null)
        {
            return NotFound();
        }

        return View(rack);
    }
}
