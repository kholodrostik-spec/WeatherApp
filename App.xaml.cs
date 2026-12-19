using WeatherApp.Services;

namespace WeatherApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark;

        SettingsService settings = SettingsService.Instance;
        ThemeService.Apply(settings.Current.Theme);
        settings.Changed += (_, _) => ThemeService.Apply(settings.Current.Theme);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}