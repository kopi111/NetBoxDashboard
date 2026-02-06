using System.Text.Json.Serialization;

namespace NetBoxDashboard.Models;

public class Device
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }

    [JsonPropertyName("device_type")]
    public DeviceType? DeviceType { get; set; }

    [JsonPropertyName("site")]
    public Site? Site { get; set; }

    [JsonPropertyName("rack")]
    public RackRef? Rack { get; set; }

    [JsonPropertyName("position")]
    public double? Position { get; set; }

    [JsonPropertyName("status")]
    public Status? Status { get; set; }

    [JsonPropertyName("primary_ip")]
    public PrimaryIp? PrimaryIp { get; set; }

    [JsonPropertyName("serial")]
    public string? Serial { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }
}

public class DeviceType
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }

    [JsonPropertyName("manufacturer")]
    public Manufacturer? Manufacturer { get; set; }

    [JsonPropertyName("model")]
    public string? Model { get; set; }
}

public class Manufacturer
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }
}

public class Site
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }
}

public class RackRef
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }
}

public class Status
{
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }
}

public class PrimaryIp
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("display")]
    public string? Display { get; set; }
}
