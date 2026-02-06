using NetBoxDashboard.Models;

namespace NetBoxDashboard.Services;

public interface INetBoxService
{
    Task<ApiResponse<Device>> GetDevicesAsync();
    Task<Device?> GetDeviceAsync(int id);
    Task<ApiResponse<Rack>> GetRacksAsync();
    Task<Rack?> GetRackAsync(int id);
    Task<ApiResponse<SiteDetail>> GetSitesAsync();
    Task<SiteDetail?> GetSiteAsync(int id);
    Task<SiteDetail?> GetSiteBySlugAsync(string slug);
}
