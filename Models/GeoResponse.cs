using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class GeoResponse
{
    [JsonPropertyName("results")] public List<GeoResult>? Results { get; set; }
}