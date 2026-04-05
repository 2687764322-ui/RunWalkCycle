namespace MauiApp1;

public static class WorkoutSessionData
{
    public static string ActivityType { get; set; } = "";

    public static string TimeText { get; set; } = "00:00";
    public static int TimeSeconds { get; set; } = 0;

    public static string DistanceText { get; set; } = "00.00 km";
    public static string AvgPaceText { get; set; } = "00.00 min/km";
    public static string DateText { get; set; } = "";

    public static string RouteName { get; set; } = "";
    public static double RouteDistanceKm { get; set; } = 0;
    public static string RouteMapImage { get; set; } = "";
}