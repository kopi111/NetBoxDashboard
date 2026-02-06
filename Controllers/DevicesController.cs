using Microsoft.AspNetCore.Mvc;
using NetBoxDashboard.Services;

namespace NetBoxDashboard.Controllers;

public class DevicesController : Controller
{
    private readonly INetBoxService _netBoxService;
    private readonly ILogger<DevicesController> _logger;

    public DevicesController(INetBoxService netBoxService, ILogger<DevicesController> logger)
    {
        _netBoxService = netBoxService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var response = await _netBoxService.GetDevicesAsync();
        return View(response.Results);
    }

    public async Task<IActionResult> Details(int id)
    {
        var device = await _netBoxService.GetDeviceAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        return View(device);
    }
}
