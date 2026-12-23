using WeatherApp.Services;
using WeatherApp.Models;

namespace WeatherApp;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        ShowUnits();
        ShowRefresh();
    }

    private async void Location_Tapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChangeLocationPage));
    }

    private async void Theme_Tapped(object? sender, TappedEventArgs e)
    {
        string? choice = await DisplayActionSheetAsync("Theme", "Cancel", null, "System", "Light", "Dark");
        if (choice is null or "Cancel") return;

        SettingsService.Instance.Update(s => s.Theme = choice switch
        {
            "Light" => SettingValues.Light,
            "Dark" => SettingValues.Dark,
            _ => SettingValues.FollowSystem
        });

        ThemeValue.Text = choice;
    }

        private void ShowUnits()
    {
        bool imperial = SettingsService.Instance.Current.TemperatureUnit == SettingValues.Fahrenheit;
        UnitsValue.Text = imperial ? "Imperial (°F, mph)" : "Metric (°C, km/h)";
    }

    private async void Units_Tapped(object? sender, TappedEventArgs e)
    {
        string? choice = await DisplayActionSheetAsync(
            "Units", "Cancel", null, "Metric (°C, km/h)", "Imperial (°F, mph)");
        if (choice is null or "Cancel") return;

        bool imperial = choice.StartsWith("Imperial");

        SettingsService.Instance.Update(s =>
        {
            s.TemperatureUnit = imperial ? SettingValues.Fahrenheit : SettingValues.Celsius;
            s.WindSpeedUnit = imperial ? SettingValues.MilesPerHour : SettingValues.KilometresPerHour;
        });

        ShowUnits();
    }

    private void ShowRefresh()
    {
        RefreshValue.Text = $"{Preferences.Default.Get("RefreshMinutes", 30)} minutes";
    }

    private async void Refresh_Tapped(object? sender, TappedEventArgs e)
    {
        string? choice = await DisplayActionSheetAsync(
            "Refresh interval", "Cancel", null, "30 minutes", "60 minutes", "120 minutes");
        if (choice is null or "Cancel") return;

        Preferences.Default.Set("RefreshMinutes", int.Parse(choice.Split(' ')[0]));
        ShowRefresh();
    }
}