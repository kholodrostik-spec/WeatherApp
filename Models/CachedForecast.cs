namespace WeatherApp.Models;

public sealed class CachedForecast
{
    public string LocationId { get; set; } = "";
    public DateTime RetrievedAtUtc { get; set; }
    public WeatherResponse Data { get; set; } = new();
}