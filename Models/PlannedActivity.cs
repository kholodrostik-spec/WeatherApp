namespace WeatherApp.Models;

public sealed class PlannedActivity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Today;
    public string LocationId { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool IsCompleted { get; set; }
}