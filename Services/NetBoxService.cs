using System.Net.Http.Headers;
using System.Text.Json;
using NetBoxDashboard.Models;

namespace NetBoxDashboard.Services;

public class NetBoxService : INetBoxService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NetBoxService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public NetBoxService(HttpClient httpClient, ILogger<NetBoxService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<ApiResponse<Device>> GetDevicesAsync()
    {
        try
        {
            var allDevices = new List<Device>();
            string? nextUrl = "api/dcim/devices/?limit=1000";

            while (!string.IsNullOrEmpty(nextUrl))
            {
                var response = await _httpClient.GetAsync(nextUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<Device>>(content, _jsonOptions);

                if (result != null)
                {
                    allDevices.AddRange(result.Results);
                    nextUrl = result.Next;

                    if (!string.IsNullOrEmpty(nextUrl) && nextUrl.StartsWith("http"))
                    {
                        var uri = new Uri(nextUrl);
                        nextUrl = uri.PathAndQuery.TrimStart('/');
                    }
                }
                else
                {
                    break;
                }
            }

            return new ApiResponse<Device>
            {
                Count = allDevices.Count,
                Results = allDevices
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching devices from NetBox");
            return new ApiResponse<Device>();
        }
    }

    public async Task<Device?> GetDeviceAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/dcim/devices/{id}/");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Device>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching device {DeviceId} from NetBox", id);
            return null;
        }
    }

    public async Task<ApiResponse<Rack>> GetRacksAsync()
    {
        try
        {
            var allRacks = new List<Rack>();
            string? nextUrl = "api/dcim/racks/?limit=1000";

            while (!string.IsNullOrEmpty(nextUrl))
            {
                var response = await _httpClient.GetAsync(nextUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<Rack>>(content, _jsonOptions);

                if (result != null)
                {
                    allRacks.AddRange(result.Results);
                    nextUrl = result.Next;

                    if (!string.IsNullOrEmpty(nextUrl) && nextUrl.StartsWith("http"))
                    {
                        var uri = new Uri(nextUrl);
                        nextUrl = uri.PathAndQuery.TrimStart('/');
                    }
                }
                else
                {
                    break;
                }
            }

            return new ApiResponse<Rack>
            {
                Count = allRacks.Count,
                Results = allRacks
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching racks from NetBox");
            return new ApiResponse<Rack>();
        }
    }

    public async Task<Rack?> GetRackAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/dcim/racks/{id}/");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Rack>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching rack {RackId} from NetBox", id);
            return null;
        }
    }

    public async Task<ApiResponse<SiteDetail>> GetSitesAsync()
    {
        try
        {
            var allSites = new List<SiteDetail>();
            string? nextUrl = "api/dcim/sites/?limit=1000";

            while (!string.IsNullOrEmpty(nextUrl))
            {
                var response = await _httpClient.GetAsync(nextUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<SiteDetail>>(content, _jsonOptions);

                if (result != null)
                {
                    allSites.AddRange(result.Results);
                    nextUrl = result.Next;

                    if (!string.IsNullOrEmpty(nextUrl) && nextUrl.StartsWith("http"))
                    {
                        var uri = new Uri(nextUrl);
                        nextUrl = uri.PathAndQuery.TrimStart('/');
                    }
                }
                else
                {
                    break;
                }
            }

            return new ApiResponse<SiteDetail>
            {
                Count = allSites.Count,
                Results = allSites
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching sites from NetBox");
            return new ApiResponse<SiteDetail>();
        }
    }

    public async Task<SiteDetail?> GetSiteAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/dcim/sites/{id}/");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SiteDetail>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching site {SiteId} from NetBox", id);
            return null;
        }
    }

    public async Task<SiteDetail?> GetSiteBySlugAsync(string slug)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/dcim/sites/?slug={slug}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResponse<SiteDetail>>(content, _jsonOptions);

            return result?.Results.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching site by slug {Slug} from NetBox", slug);
            return null;
        }
    }
}
