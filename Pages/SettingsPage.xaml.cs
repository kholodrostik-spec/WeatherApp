using WeatherApp.Services;
using WeatherApp.Models;

namespace WeatherApp;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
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
}