using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class GeoResponse
{
    [JsonPropertyName("results")] public List<GeoResult>? Results { get; set; }
}

public class GeoResult
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("country")] public string Country { get; set; } = "";
    [JsonPropertyName("latitude")] public double Latitude { get; set; }
    [JsonPropertyName("longitude")] public double Longitude { get; set; }

    public override string ToString() => $"{Name}, {Country}";
}
