namespace WeatherApp.Models;

public sealed record LocationModel(
    string Id,
    string Name,
    string Country,
    double Latitude,
    double Longitude);