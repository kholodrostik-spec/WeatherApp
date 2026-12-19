using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class WeatherResponse
{
    [JsonPropertyName("current")] public CurrentDto Current { get; set; } = new();
    [JsonPropertyName("hourly")] public HourlyDto Hourly { get; set; } = new();
    [JsonPropertyName("daily")] public DailyDto Daily { get; set; } = new();
}
