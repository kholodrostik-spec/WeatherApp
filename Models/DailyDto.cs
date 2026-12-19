using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class DailyDto
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int> Code { get; set; } = new();
    [JsonPropertyName("temperature_2m_max")] public List<double> Max { get; set; } = new();
    [JsonPropertyName("temperature_2m_min")] public List<double> Min { get; set; } = new();
    [JsonPropertyName("precipitation_probability_max")] public List<int?> PrecipitationProbabilityMax { get; set; } = new();
    [JsonPropertyName("wind_speed_10m_max")] public List<double> WindSpeedMax { get; set; } = new();
}