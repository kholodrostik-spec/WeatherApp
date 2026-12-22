using System.Globalization;
using WeatherApp.Helpers;
using WeatherApp.Models;

namespace WeatherApp.Services;

public static class ActivityForecastBuilder
{
    public static async Task<ActivityForecastView> BuildAsync(PlannedActivity activity)
    {
        LocationModel location = LocationCatalog.Find(activity.LocationId);
        string when = $"{activity.Date:ddd, d MMM yyyy} · {location.Name}";

        if (activity.Date.Date < DateTime.Today)
            return Create(activity, when, "This date has already passed.", new List<string>());

        try
        {
            ForecastResult result = await ForecastRepository.Instance.GetAsync(location);
            return FromForecast(activity, when, result);
        }
        catch (Exception)
        {
            return Create(activity, when,
                "Forecast unavailable (no connection and no saved data).", new List<string>());
        }
    }

    private static ActivityForecastView FromForecast(
        PlannedActivity activity, string when, ForecastResult result)
    {
        DailyDto d = result.Data.Daily;
        string wanted = activity.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        int i = d.Time.IndexOf(wanted);

        bool valid = i >= 0
                     && i < d.Code.Count
                     && i < d.Max.Count
                     && i < d.Min.Count
                     && i < d.WindSpeedMax.Count;

        if (!valid)
            return Create(activity, when,
                "Forecast is not available for this date yet.", new List<string>());

        int? rain = i < d.PrecipitationProbabilityMax.Count
            ? d.PrecipitationProbabilityMax[i]
            : null;
        string rainText = rain is null ? "rain –" : $"rain {rain}%";

        string text =
            $"{WeatherCodeHelper.Icon(d.Code[i])} {WeatherCodeHelper.Description(d.Code[i])} · " +
            $"{UnitFormatter.Temperature(d.Max[i])} / {UnitFormatter.Temperature(d.Min[i])} · " +
            $"{rainText} · wind {UnitFormatter.Wind(d.WindSpeedMax[i])}";

        if (result.IsOffline)
            text += " (saved data)";

        List<string> warnings = ActivityAdvisorService.Evaluate(rain, d.WindSpeedMax[i], d.Min[i]);
        return Create(activity, when, text, warnings);
    }

    private static ActivityForecastView Create(
        PlannedActivity activity, string when, string forecast, List<string> warnings) => new()
    {
        Activity = activity,
        WhenText = when,
        ForecastText = forecast,
        WarningText = string.Join(" · ", warnings)
    };
}