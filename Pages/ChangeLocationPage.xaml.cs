using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp;

public partial class ChangeLocationPage : ContentPage
{
    public ChangeLocationPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await LocationCatalog.LoadAsync();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
            return;
        }

        ShowLocations(CitySearch.Text);
    }

    private void ShowLocations(string? filter)
    {
        string text = (filter ?? "").Trim();

        List<LocationModel> items = LocationCatalog.All
            .Where(l => text.Length == 0
                     || l.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || l.Country.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        LocationList.ItemsSource = items;
        StatusLabel.Text = items.Count == 0 ? "No locations found" : "";
    }

    private void CitySearch_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ShowLocations(e.NewTextValue);
    }

    private async void LocationList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not LocationModel location) return;
        LocationList.SelectedItem = null;

        Preferences.Default.Set("last_location_id", location.Id);
        await Shell.Current.GoToAsync("..");
    }
}