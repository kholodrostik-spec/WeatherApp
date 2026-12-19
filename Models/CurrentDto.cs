using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class CurrentDto
{
    [JsonPropertyName("time")] public string Time { get; set; } = "";
    [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
    [JsonPropertyName("apparent_temperature")] public double FeelsLike { get; set; }
    [JsonPropertyName("relative_humidity_2m")] public int Humidity { get; set; }
    [JsonPropertyName("precipitation")] public double Precipitation { get; set; }
    [JsonPropertyName("weather_code")] public int Code { get; set; }
    [JsonPropertyName("wind_speed_10m")] public double Wind { get; set; }
    [JsonPropertyName("surface_pressure")] public double Pressure { get; set; }
}