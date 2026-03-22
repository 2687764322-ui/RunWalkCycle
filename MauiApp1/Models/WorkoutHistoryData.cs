namespace MauiApp1;

public static class WorkoutHistoryData
{
    public static int RunTotalSeconds { get; set; } = 0;
    public static int WalkTotalSeconds { get; set; } = 0;
    public static int CycleTotalSeconds { get; set; } = 0;

    public static string FormatTime(int totalSeconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
        return $"{time.Minutes:D2}:{time.Seconds:D2} min";
    }
}