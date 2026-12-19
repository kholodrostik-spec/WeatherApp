namespace WeatherApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        ApplyBackground();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyBackground();
        Application.Current!.RequestedThemeChanged += OnThemeChanged;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Application.Current!.RequestedThemeChanged -= OnThemeChanged;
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
}