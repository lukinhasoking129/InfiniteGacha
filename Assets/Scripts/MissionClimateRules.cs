public static class MissionClimateRules
{
    public static string Name(MissionRun run)
    {
        if (run == null) return "CLIMA DESCONHECIDO";
        return WeatherName(run.weather) + " • " + TimeName(run.timeOfDay);
    }

    public static string WeatherName(MissionWeather weather)
    {
        switch (weather)
        {
            case MissionWeather.Sunny: return "SOL";
            case MissionWeather.Rain: return "CHUVA";
            case MissionWeather.Storm: return "TEMPESTADE";
            case MissionWeather.Fog: return "NEBLINA";
            default: return "CÉU LIMPO";
        }
    }

    public static string TimeName(MissionTimeOfDay time)
    {
        switch (time)
        {
            case MissionTimeOfDay.Night: return "NOITE";
            case MissionTimeOfDay.Dawn: return "AMANHECER";
            case MissionTimeOfDay.Dusk: return "ENTARDECER";
            default: return "DIA";
        }
    }
}
