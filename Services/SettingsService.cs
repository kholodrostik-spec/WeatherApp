using WeatherApp.Models;

namespace WeatherApp.Services;

public sealed class SettingsService
{
    private const string TemperatureKey = "temperature_unit";
    private const string WindKey = "wind_speed_unit";
    private const string LocationKey = "default_location_id";
    private const string ThemeKey = "theme";

    private AppSettings? _current;

    public static SettingsService Instance { get; } = new();

    public event EventHandler? Changed;

    public AppSettings Current => _current ??= Load();

    private static AppSettings Load() => new()
    {
        TemperatureUnit = Preferences.Default.Get(TemperatureKey, SettingValues.Celsius),
        WindSpeedUnit = Preferences.Default.Get(WindKey, SettingValues.KilometresPerHour),
        DefaultLocationId = Preferences.Default.Get(LocationKey, "galway"),
        Theme = Preferences.Default.Get(ThemeKey, SettingValues.FollowSystem)
    };

    public void Save(AppSettings settings)
    {
        Preferences.Default.Set(TemperatureKey, settings.TemperatureUnit);
        Preferences.Default.Set(WindKey, settings.WindSpeedUnit);
        Preferences.Default.Set(LocationKey, settings.DefaultLocationId);
        Preferences.Default.Set(ThemeKey, settings.Theme);

        _current = settings;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Update(Action<AppSettings> change)
    {
        AppSettings settings = Current;
        change(settings);
        Save(settings);
    }
}