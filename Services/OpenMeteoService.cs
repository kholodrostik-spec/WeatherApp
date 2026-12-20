using System.Globalization;
using System.Net.Http.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public sealed class OpenMeteoService
{
    private const int ForecastDays = 10;

    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    static OpenMeteoService()
    {
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0");
    }

    public async Task<WeatherResponse> GetForecastAsync(
        LocationModel location,
        CancellationToken cancellationToken = default)
    {
        CultureInfo ci = CultureInfo.InvariantCulture;

        string url =
            "v1/forecast" +
            $"?latitude={location.Latitude.ToString(ci)}" +
            $"&longitude={location.Longitude.ToString(ci)}" +
            "&current=temperature_2m,relative_humidity_2m,apparent_temperature," +
            "precipitation,weather_code,wind_speed_10m,surface_pressure" +
            "&hourly=temperature_2m,weather_code" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min," +
            "precipitation_probability_max,wind_speed_10m_max" +
            "&timezone=auto" +
            $"&forecast_days={ForecastDays}";

        using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        WeatherResponse? result = await response.Content
            .ReadFromJsonAsync<WeatherResponse>(cancellationToken: cancellationToken);

        return result ?? throw new InvalidOperationException("Open-Meteo returned an empty response.");
    }
}