using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.Helpers;

public static class UnitFormatter
{
    private static AppSettings Settings => SettingsService.Instance.Current;

    public static string Temperature(double celsius)
    {
        return Settings.TemperatureUnit == SettingValues.Fahrenheit
            ? $"{celsius * 9 / 5 + 32:0}°F"
            : $"{celsius:0}°C";
    }

    public static string Wind(double kmh) => Settings.WindSpeedUnit switch
    {
        SettingValues.MetresPerSecond => $"{kmh / 3.6:0} m/s",
        SettingValues.MilesPerHour => $"{kmh * 0.621371:0} mph",
        _ => $"{kmh:0} km/h"
    };
}