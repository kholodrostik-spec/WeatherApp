using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp;

public partial class PlannerPage : ContentPage
{
    private bool _busy;

    public PlannerPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (_busy) return;
        _busy = true;
        StatusLabel.Text = "Loading...";

        try
        {
            await LocationCatalog.LoadAsync();
            List<PlannedActivity> items = await ActivityService.Instance.LoadAsync();

            IEnumerable<PlannedActivity> visible = items
                .Where(a => ShowCompletedSwitch.IsToggled || !a.IsCompleted)
                .OrderBy(a => a.IsCompleted)
                .ThenBy(a => a.Date)
                .ThenBy(a => a.Title);

            var rows = new List<ActivityForecastView>();
            foreach (PlannedActivity activity in visible)
            {
                rows.Add(await ActivityForecastBuilder.BuildAsync(activity));
            }

            ActivityList.ItemsSource = rows;
            StatusLabel.Text = rows.Count == 0 ? "No activities yet. Tap Add to plan one." : "";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
        }
        finally
        {
            _busy = false;
        }
    }

    private async void Add_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ActivityEditPage));
    }

    private async void Row_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject view || view.BindingContext is not ActivityForecastView row)
            return;

        await Shell.Current.GoToAsync(nameof(ActivityEditPage),
            new Dictionary<string, object> { { "Activity", row.Activity } });
    }

    private async void Completed_CheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox box || box.BindingContext is not ActivityForecastView row)
            return;

        if (e.Value == row.Activity.IsCompleted) return;

        await ActivityService.Instance.SetCompletedAsync(row.Activity.Id, e.Value);
        await RefreshAsync();
    }

    private async void ShowCompletedSwitch_Toggled(object? sender, ToggledEventArgs e)
    {
        await RefreshAsync();
    }
}