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

        await ShowLocationsAsync();
    }

    private async Task ShowLocationsAsync()
    {
        string text = (CitySearch.Text ?? "").Trim();
        bool onlyFavourites = FavouritesSwitch.IsToggled;
        List<string> favourites = await FavoriteService.Instance.LoadAsync();

        List<LocationModel> items = LocationCatalog.All
            .Where(l => !onlyFavourites || favourites.Contains(l.Id))
            .Where(l => text.Length == 0
                     || l.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                     || l.Country.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(l => favourites.Contains(l.Id))
            .ThenBy(l => l.Name)
            .ToList();

        LocationList.ItemsSource = items;
        StatusLabel.Text = items.Count == 0
            ? (onlyFavourites ? "No favourites yet" : "No locations found")
            : "";
    }

    private async void CitySearch_TextChanged(object? sender, TextChangedEventArgs e)
    {
        await ShowLocationsAsync();
    }

    private async void LocationList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not LocationModel location) return;
        LocationList.SelectedItem = null;

        Preferences.Default.Set("last_location_id", location.Id);
        await Shell.Current.GoToAsync("..");
    }

    private async void FavouritesSwitch_Toggled(object? sender, ToggledEventArgs e)
    {
        await ShowLocationsAsync();
    }
}