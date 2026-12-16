namespace WeatherApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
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
