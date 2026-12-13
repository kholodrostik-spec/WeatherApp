namespace WeatherApp.Helpers;

public static class WeatherCodeHelper
{
    public static string Icon(int code) => code switch
    {
        0 => "☀️",
        1 or 2 => "🌤️",
        3 => "☁️",
        45 or 48 => "🌫️",
        >= 51 and <= 57 => "🌦️",
        >= 61 and <= 67 => "🌧️",
        >= 71 and <= 77 => "❄️",
        >= 80 and <= 82 => "🌧️",
        >= 95 => "⛈️",
        _ => "❔"
    };

    public static string Description(int code) => code switch
    {
        0 => "Clear sky",
        1 or 2 => "Partly cloudy",
        3 => "Overcast",
        45 or 48 => "Fog",
        >= 51 and <= 57 => "Drizzle",
        >= 61 and <= 67 => "Rain",
        >= 71 and <= 77 => "Snow",
        >= 80 and <= 82 => "Showers",
        >= 95 => "Thunderstorm",
        _ => "Unknown"
    };

    public static (Color Top, Color Bottom) Gradient(int code) => code switch
    {
        0 => (Color.FromArgb("#2F80ED"), Color.FromArgb("#87CEFA")),
        1 or 2 => (Color.FromArgb("#4A7FB5"), Color.FromArgb("#B0C4DE")),
        3 or 45 or 48 => (Color.FromArgb("#5F6F7F"), Color.FromArgb("#A9B4BF")),
        >= 51 and <= 67 or >= 80 and <= 82 => (Color.FromArgb("#35444D"), Color.FromArgb("#607D8B")),
        >= 71 and <= 77 => (Color.FromArgb("#78909C"), Color.FromArgb("#CFD8DC")),
        >= 95 => (Color.FromArgb("#2D1B4E"), Color.FromArgb("#5C3D8F")),
        _ => (Color.FromArgb("#2F80ED"), Color.FromArgb("#87CEFA"))
    };
}
