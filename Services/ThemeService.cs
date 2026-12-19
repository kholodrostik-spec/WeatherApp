using WeatherApp.Models;

namespace WeatherApp.Services;

public static class ThemeService
{
    public static void Apply(string theme)
    {
        if (Application.Current is null) return;

        Application.Current.UserAppTheme = theme switch
        {
            SettingValues.Light => AppTheme.Light,
            SettingValues.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }
}