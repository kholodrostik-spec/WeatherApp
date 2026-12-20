using System.Text.Json;

namespace WeatherApp.Services;

public sealed class JsonFileStorageService
{
    private static readonly JsonSerializerOptions Options =
        new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private static string PathFor(string fileName) =>
        Path.Combine(FileSystem.Current.AppDataDirectory, fileName);

    public async Task SaveAsync<T>(string fileName, T value)
    {
        await using FileStream stream = File.Create(PathFor(fileName));
        await JsonSerializer.SerializeAsync(stream, value, Options);
    }

    public async Task<T?> LoadAsync<T>(string fileName)
    {
        string path = PathFor(fileName);
        if (!File.Exists(path)) return default;

        try
        {
            await using FileStream stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, Options);
        }
        catch (JsonException)
        {
            return default;
        }
    }
}