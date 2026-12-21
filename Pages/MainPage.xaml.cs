using WeatherApp.Helpers;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp;

public partial class MainPage : ContentPage
{
    private bool _isLoading;
    private LocationModel? _location;

    public MainPage()
    {
        InitializeComponent();
        ApplyBackground();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ApplyBackground();
        Application.Current!.RequestedThemeChanged += OnThemeChanged;

        await LoadAsync(forceRefresh: false);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Application.Current!.RequestedThemeChanged -= OnThemeChanged;
    }

    private async Task LoadAsync(bool forceRefresh)
    {
        if (_isLoading) return;
        SetLoading(true);

        try
        {
            await LocationCatalog.LoadAsync();

            string id = Preferences.Default.Get(
                "last_location_id", SettingsService.Instance.Current.DefaultLocationId);
            LocationModel location = LocationCatalog.Find(id);

            _location = location;

            ForecastResult result =
                await ForecastRepository.Instance.GetAsync(location, forceRefresh);

            Show(location, result);

            await UpdateFavouriteButtonAsync();

            Preferences.Default.Set("last_location_id", location.Id);
            ErrorLabel.IsVisible = false;
        }
        catch (HttpRequestException)
        {
            ShowError("No internet connection and no saved forecast for this location.");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void Show(LocationModel location, ForecastResult result)
    {
        CurrentDto c = result.Data.Current;

        LocationLabel.Text = $"⌖ {location.Name}, {location.Country}";
        TemperatureLabel.Text = UnitFormatter.Temperature(c.Temperature);
        IconLabel.Text = WeatherCodeHelper.Icon(c.Code);
        DescLabel.Text = WeatherCodeHelper.Description(c.Code);
        FeelsLikeLabel.Text = $"Feels like {UnitFormatter.Temperature(c.FeelsLike)}";

        HumidityLabel.Text = $"{c.Humidity}%";
        WindLabel.Text = UnitFormatter.Wind(c.Wind);
        PressureLabel.Text = $"{c.Pressure:0} hPa";

        int? rainToday = result.Data.Daily.PrecipitationProbabilityMax.FirstOrDefault();
        RainLabel.Text = rainToday is null ? "–" : $"{rainToday}%";

        BindableLayout.SetItemsSource(DaysLayout, ForecastDayBuilder.Build(result.Data));

        UpdatedLabel.Text = result.UpdatedText;
    }

    private void SetLoading(bool loading)
    {
        _isLoading = loading;
        LoadingIndicator.IsRunning = loading;
        LoadingIndicator.IsVisible = loading;
        RefreshButton.IsEnabled = !loading;
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void OnThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        ApplyBackground();
    }

    private void ApplyBackground()
    {
        bool dark = Application.Current?.RequestedTheme == AppTheme.Dark;

        Color top = dark ? Color.FromArgb("#142437") : Color.FromArgb("#BFD7FF");
        Color bottom = dark ? Color.FromArgb("#2B4A8B") : Color.FromArgb("#EAF2FF");

        RootGrid.Background = new LinearGradientBrush(
            new GradientStopCollection
            {
                new GradientStop(top, 0f),
                new GradientStop(bottom, 1f)
            },
            new Point(0, 0),
            new Point(0, 1));
    }

    private void Menu_Clicked(object? sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = true;
    }

    private async void Search_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChangeLocationPage));
    }

    private async void Refresh_Clicked(object? sender, EventArgs e)
    {
        await LoadAsync(forceRefresh: true);
    }

    private async void Credit_Tapped(object? sender, TappedEventArgs e)
    {
        await Launcher.Default.OpenAsync("https://open-meteo.com/");
    }

    private async Task UpdateFavouriteButtonAsync()
    {
        if (_location is null) return;

        bool isFavourite = await FavoriteService.Instance.IsFavouriteAsync(_location.Id);
        FavouriteButton.Text = isFavourite ? "★" : "☆";
    }

    private async void Favourite_Clicked(object? sender, EventArgs e)
    {
        if (_location is null) return;

        await FavoriteService.Instance.ToggleAsync(_location.Id);
        await UpdateFavouriteButtonAsync();
    }
}