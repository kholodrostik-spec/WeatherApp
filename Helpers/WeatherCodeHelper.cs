namespace WeatherApp.Helpers;

public static class WeatherCodeHelper
{
    public static string Icon(int code) => code switch
    {
        0 => "☼",
        1 or 2 or 3 => "☁",
        45 or 48 => "≋",
        >= 51 and <= 67 => "☂",
        >= 71 and <= 77 => "✻",
        >= 80 and <= 82 => "☂",
        85 or 86 => "✻",
        >= 95 => "↯",
        _ => "?"
    };

    public static string Description(int code) => code switch
    {
        0 => "Clear sky",
        1 => "Mainly clear",
        2 => "Partly cloudy",
        3 => "Overcast",
        45 or 48 => "Fog",
        >= 51 and <= 57 => "Drizzle",
        >= 61 and <= 67 => "Rain",
        >= 71 and <= 77 => "Snow",
        >= 80 and <= 82 => "Rain showers",
        85 or 86 => "Snow showers",
        >= 95 => "Thunderstorm",
        _ => "Unknown"
    };
}