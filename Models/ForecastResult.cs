namespace WeatherApp.Models;

public sealed class ForecastResult
{
    public WeatherResponse Data { get; init; } = new();
    public DateTime RetrievedAtUtc { get; init; }
    public bool IsOffline { get; init; }

    public string UpdatedText => IsOffline
        ? $"Offline data from {RetrievedAtUtc.ToLocalTime():dd MMM HH:mm}"
        : $"Updated {RetrievedAtUtc.ToLocalTime():dd MMM HH:mm}";
}