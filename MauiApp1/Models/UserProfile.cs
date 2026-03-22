using SQLite;

namespace MauiApp1;

public class UserProfile
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Gender { get; set; } = "None";
    public double HeightCm { get; set; }
    public double WeightKg { get; set; }
    public DateTime DateOfBirth { get; set; }
    public double GoalWeightKg { get; set; }
}