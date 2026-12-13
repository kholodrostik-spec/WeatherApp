using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class WeatherResponse
{
    [JsonPropertyName("current")] public CurrentDto Current { get; set; } = new();
    [JsonPropertyName("hourly")] public HourlyDto Hourly { get; set; } = new();
    [JsonPropertyName("daily")] public DailyDto Daily { get; set; } = new();
}

public class CurrentDto
{
    [JsonPropertyName("time")] public string Time { get; set; } = "";
    [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
    [JsonPropertyName("relative_humidity_2m")] public int Humidity { get; set; }
    [JsonPropertyName("weather_code")] public int Code { get; set; }
    [JsonPropertyName("wind_speed_10m")] public double Wind { get; set; }
}

public class HourlyDto
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("temperature_2m")] public List<double> Temp { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int> Code { get; set; } = new();
}

public class DailyDto
{
    [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
    [JsonPropertyName("weather_code")] public List<int> Code { get; set; } = new();
    [JsonPropertyName("temperature_2m_max")] public List<double> Max { get; set; } = new();
    [JsonPropertyName("temperature_2m_min")] public List<double> Min { get; set; } = new();
}
