namespace WeatherApp.Services;

public static class ActivityAdvisorService
{
    public const int RainThresholdPercent = 60;
    public const double WindThresholdKmh = 40;
    public const double FrostThresholdCelsius = 0;

    public static List<string> Evaluate(int? rainChance, double windKmh, double lowCelsius)
    {
        var warnings = new List<string>();

        if (rainChance is >= RainThresholdPercent)
            warnings.Add($"Rain likely ({rainChance}%)");

        if (windKmh >= WindThresholdKmh)
            warnings.Add($"Strong wind ({windKmh:0} km/h)");

        if (lowCelsius <= FrostThresholdCelsius)
            warnings.Add("Frost possible");

        return warnings;
    }
}