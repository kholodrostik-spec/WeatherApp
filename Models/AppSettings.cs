namespace WeatherApp.Models;

public sealed class AppSettings
{
    public string TemperatureUnit { get; set; } = SettingValues.Celsius;
    public string WindSpeedUnit { get; set; } = SettingValues.KilometresPerHour;
    public string DefaultLocationId { get; set; } = "galway";
    public string Theme { get; set; } = SettingValues.FollowSystem;
}