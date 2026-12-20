using System.Globalization;
using WeatherApp.Helpers;
using WeatherApp.Models;

namespace WeatherApp.Services;

public static class ForecastDayBuilder
{
    public static List<ForecastDay> Build(WeatherResponse data, int maxDays = 7)
    {
        CultureInfo ci = CultureInfo.InvariantCulture;
        DailyDto d = data.Daily;

        int count = Math.Min(
            Math.Min(d.Time.Count, d.Code.Count),
            Math.Min(Math.Min(d.Max.Count, d.Min.Count), d.WindSpeedMax.Count));
        count = Math.Min(count, maxDays);

        var days = new List<ForecastDay>();

        for (int i = 0; i < count; i++)
        {
            DateTime date = DateTime.ParseExact(d.Time[i], "yyyy-MM-dd", ci);
            int? rain = i < d.PrecipitationProbabilityMax.Count
                ? d.PrecipitationProbabilityMax[i]
                : null;

            days.Add(new ForecastDay
            {
                Date = date,
                DateText = i == 0 ? "Today" : date.ToString("ddd, d MMM", ci),
                Icon = WeatherCodeHelper.Icon(d.Code[i]),
                Description = WeatherCodeHelper.Description(d.Code[i]),
                HighText = UnitFormatter.Temperature(d.Max[i]),
                LowText = UnitFormatter.Temperature(d.Min[i]),
                RainText = rain is null ? "Rain: –" : $"Rain: {rain}%",
                WindText = UnitFormatter.Wind(d.WindSpeedMax[i])
            });
        }

        return days;
    }
}