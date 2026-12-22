namespace WeatherApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ChangeLocationPage), typeof(ChangeLocationPage));
        Routing.RegisterRoute(nameof(ActivityEditPage), typeof(ActivityEditPage));
    }
}
