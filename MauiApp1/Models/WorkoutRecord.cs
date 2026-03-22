using SQLite;

namespace MauiApp1;

public class WorkoutRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string ActivityType { get; set; } = "";   // Run / Walk / Cycle
    public DateTime WorkoutDate { get; set; }

    public int DurationSeconds { get; set; }
    public double DistanceKm { get; set; }
    public double AvgPace { get; set; }
}