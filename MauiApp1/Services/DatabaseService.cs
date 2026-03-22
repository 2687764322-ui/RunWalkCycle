using SQLite;

namespace MauiApp1;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database != null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "walkruncycle.db");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<UserProfile>();
        await _database.CreateTableAsync<WorkoutRecord>();
    }

    // ---------- Profile ----------
    public async Task SaveProfileAsync(UserProfile profile)
    {
        await InitAsync();

        if (profile.Id != 0)
            await _database!.UpdateAsync(profile);
        else
            await _database!.InsertAsync(profile);
    }

    public async Task<UserProfile?> GetProfileAsync()
    {
        await InitAsync();
        return await _database!.Table<UserProfile>().FirstOrDefaultAsync();
    }

    // ---------- Workout Records ----------
    public async Task SaveWorkoutAsync(WorkoutRecord record)
    {
        await InitAsync();
        await _database!.InsertAsync(record);
    }

    public async Task<List<WorkoutRecord>> GetAllWorkoutsAsync()
    {
        await InitAsync();
        return await _database!.Table<WorkoutRecord>()
            .OrderByDescending(x => x.WorkoutDate)
            .ToListAsync();
    }

    public async Task<List<WorkoutRecord>> GetWorkoutsByDateAsync(DateTime date)
    {
        await InitAsync();

        DateTime start = date.Date;
        DateTime end = start.AddDays(1);

        return await _database!.Table<WorkoutRecord>()
            .Where(x => x.WorkoutDate >= start && x.WorkoutDate < end)
            .ToListAsync();
    }
}