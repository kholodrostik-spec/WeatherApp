using WeatherApp.Models;

namespace WeatherApp.Services;

public sealed class ActivityService
{
    private const string FileName = "activities.json";

    private readonly JsonFileStorageService _files = new();
    private List<PlannedActivity>? _items;

    public static ActivityService Instance { get; } = new();

    public async Task<List<PlannedActivity>> LoadAsync()
    {
        _items ??= await _files.LoadAsync<List<PlannedActivity>>(FileName)
                   ?? new List<PlannedActivity>();
        return _items;
    }

    public async Task SaveAsync(PlannedActivity activity)
    {
        List<PlannedActivity> items = await LoadAsync();

        int index = items.FindIndex(x => x.Id == activity.Id);
        if (index >= 0)
            items[index] = activity;
        else
            items.Add(activity);

        await PersistAsync(items);
    }

    public async Task DeleteAsync(Guid id)
    {
        List<PlannedActivity> items = await LoadAsync();
        items.RemoveAll(x => x.Id == id);
        await PersistAsync(items);
    }

    public async Task SetCompletedAsync(Guid id, bool completed)
    {
        List<PlannedActivity> items = await LoadAsync();
        PlannedActivity? item = items.FirstOrDefault(x => x.Id == id);
        if (item is null) return;

        item.IsCompleted = completed;
        await PersistAsync(items);
    }

    private Task PersistAsync(List<PlannedActivity> items) =>
        _files.SaveAsync(FileName, items);
}