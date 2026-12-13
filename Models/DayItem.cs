namespace WeatherApp.Models;

public class DayItem
{
    public DateTime Date { get; set; }
    public string DayName { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public string MaxText { get; set; } = "";
    public string MinText { get; set; } = "";

    public override string ToString() => $"{DayName}: {MaxText} / {MinText}";
}
