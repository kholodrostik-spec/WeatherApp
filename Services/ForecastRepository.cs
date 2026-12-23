using WeatherApp.Models;

namespace WeatherApp.Services;

public sealed class ForecastRepository
{
    private static TimeSpan CacheLifetime =>
        TimeSpan.FromMinutes(Preferences.Default.Get("RefreshMinutes", 30));
    private static readonly TimeSpan MinimumRefreshGap = TimeSpan.FromMinutes(1);

    private readonly OpenMeteoService _api = new();
    private readonly JsonFileStorageService _files = new();

    public static ForecastRepository Instance { get; } = new();

    public async Task<ForecastResult> GetAsync(
        LocationModel location,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        string fileName = $"forecast_{location.Id}.json";
        CachedForecast? cached = await _files.LoadAsync<CachedForecast>(fileName);

        if (cached is not null)
        {
            TimeSpan age = DateTime.UtcNow - cached.RetrievedAtUtc;
            bool fresh = age < CacheLifetime;
            bool tooSoon = age < MinimumRefreshGap;

            if ((fresh && !forceRefresh) || (forceRefresh && tooSoon))
                return ToResult(cached, isOffline: false);
        }

        try
        {
            WeatherResponse data = await _api.GetForecastAsync(location, cancellationToken);

            var newCache = new CachedForecast
            {
                LocationId = location.Id,
                RetrievedAtUtc = DateTime.UtcNow,
                Data = data
            };

            await _files.SaveAsync(fileName, newCache);
            return ToResult(newCache, isOffline: false);
        }
        catch (Exception ex) when (cached is not null && ex is not OperationCanceledException)
        {
            return ToResult(cached, isOffline: true);
        }
    }

    private static ForecastResult ToResult(CachedForecast cached, bool isOffline) => new()
    {
        Data = cached.Data,
        RetrievedAtUtc = cached.RetrievedAtUtc,
        IsOffline = isOffline
    };
}