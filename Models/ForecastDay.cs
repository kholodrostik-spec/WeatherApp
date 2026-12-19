namespace WeatherApp.Models;

public sealed class ForecastDay
{
    public DateTime Date { get; init; }
    public string DateText { get; init; } = "";
    public string Icon { get; init; } = "";
    public string Description { get; init; } = "";
    public string HighText { get; init; } = "";
    public string LowText { get; init; } = "";
    public string RainText { get; init; } = "";
    public string WindText { get; init; } = "";
}