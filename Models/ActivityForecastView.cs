namespace WeatherApp.Models;

public sealed class ActivityForecastView
{
    public PlannedActivity Activity { get; init; } = new();

    public string WhenText { get; init; } = "";
    public string ForecastText { get; init; } = "";
    public string WarningText { get; init; } = "";

    public string Title => Activity.Title;
    public string Notes => Activity.Notes;
    public bool HasNotes => !string.IsNullOrWhiteSpace(Activity.Notes);
    public bool IsCompleted => Activity.IsCompleted;
    public bool HasWarning => WarningText.Length > 0;
    public double RowOpacity => Activity.IsCompleted ? 0.5 : 1.0;
}