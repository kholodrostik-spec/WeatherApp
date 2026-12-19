using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class HourlyDto
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("temperature_2m")] public List<double> Temp { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int> Code { get; set; } = new();
}