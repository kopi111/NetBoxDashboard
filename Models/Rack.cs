using System.Text.Json.Serialization;

namespace NetBoxDashboard.Models;

public class Rack
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }

    [JsonPropertyName("facility_id")]
    public string? FacilityId { get; set; }

    [JsonPropertyName("site")]
    public Site? Site { get; set; }

    [JsonPropertyName("location")]
    public Location? Location { get; set; }

    [JsonPropertyName("status")]
    public Status? Status { get; set; }

    [JsonPropertyName("u_height")]
    public int UHeight { get; set; }

    [JsonPropertyName("desc_units")]
    public bool DescUnits { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    [JsonPropertyName("device_count")]
    public int DeviceCount { get; set; }
}

public class Location
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }
}
