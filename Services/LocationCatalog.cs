using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public static class LocationCatalog
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static List<LocationModel> _all = new();

    public static IReadOnlyList<LocationModel> All => _all;

    public static async Task LoadAsync()
    {
        if (_all.Count > 0) return;

        using Stream stream = await FileSystem.OpenAppPackageFileAsync("locations.json");
        List<LocationModel>? list =
            await JsonSerializer.DeserializeAsync<List<LocationModel>>(stream, Options);

        if (list is null || list.Count == 0)
            throw new InvalidOperationException("locations.json is empty or invalid.");

        _all = list;
    }

    public static LocationModel Find(string id) =>
        _all.FirstOrDefault(x => x.Id == id) ?? _all[0];
}