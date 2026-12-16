namespace WeatherApp;

public partial class ChangeLocationPage : ContentPage
{
    public ChangeLocationPage()
    {
        InitializeComponent();
    }

    private async void City_Tapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}