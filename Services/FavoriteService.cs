namespace WeatherApp.Services;

public sealed class FavoriteService
{
    private const string FileName = "favourites.json";

    private readonly JsonFileStorageService _files = new();
    private List<string>? _ids;

    public static FavoriteService Instance { get; } = new();

    public async Task<List<string>> LoadAsync()
    {
        _ids ??= await _files.LoadAsync<List<string>>(FileName) ?? new List<string>();
        return _ids;
    }

    public async Task<bool> IsFavouriteAsync(string locationId)
    {
        List<string> ids = await LoadAsync();
        return ids.Contains(locationId);
    }

    public async Task<bool> ToggleAsync(string locationId)
    {
        List<string> ids = await LoadAsync();

        bool added = !ids.Remove(locationId);
        if (added) ids.Add(locationId);

        await _files.SaveAsync(FileName, ids);
        return added;
    }
}