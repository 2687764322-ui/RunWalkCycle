using MauiApp1.Services;

namespace MauiApp1;

public partial class WeeklyStatsPage : ContentPage
{
    public WeeklyStatsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(150);
            await LoadWeeklyStatsAsync();
        });
    }

    private async Task LoadWeeklyStatsAsync()
    {
        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        DateTime today = DateTime.Today;
        List<WorkoutRecord> weeklyRecords = new();

        for (int i = 0; i < 7; i++)
        {
            DateTime day = today.AddDays(-i);
            var dailyRecords = await databaseService.GetWorkoutsByDateAsync(day);

            if (dailyRecords != null && dailyRecords.Count > 0)
            {
                weeklyRecords.AddRange(dailyRecords);
            }
        }

        if (weeklyRecords.Count == 0)
        {
            TotalDistanceLabel.Text = "0.00 km";
            TotalTimeLabel.Text = "00:00 min";
            FavoriteActivitiesLabel.Text = "None";

            UpdateBarChart(new double[] { 0, 0, 0, 0, 0, 0, 0 });
            return;
        }

        double totalDistance = weeklyRecords.Sum(r => r.DistanceKm);
        int totalSeconds = weeklyRecords.Sum(r => r.DurationSeconds);

        TotalDistanceLabel.Text = $"{totalDistance:F2} km";
        TotalTimeLabel.Text = FormatSeconds(totalSeconds);
        FavoriteActivitiesLabel.Text = GetFavoriteActivitiesText(weeklyRecords);

        double[] dailyDistances = await GetDailyDistances(databaseService, today);
        UpdateBarChart(dailyDistances);
    }

    private async Task<double[]> GetDailyDistances(DatabaseService databaseService, DateTime today)
    {
        double[] dailyDistances = new double[7];

        // 找到本周周一
        DateTime monday = today.AddDays(-((int)today.DayOfWeek + 6) % 7);

        for (int i = 0; i < 7; i++)
        {
            DateTime day = monday.AddDays(i);
            var dailyRecords = await databaseService.GetWorkoutsByDateAsync(day);
            dailyDistances[i] = dailyRecords.Sum(r => r.DistanceKm);
        }

        return dailyDistances;
    }

    private void UpdateBarChart(double[] dailyDistances)
    {
        double maxDistance = dailyDistances.Max();

        if (maxDistance <= 0)
            maxDistance = 10;

        // 顶部刻度保留整数
        double chartMax = Math.Ceiling(maxDistance);
        if (chartMax < 2)
            chartMax = 2;

        YLabelTop.Text = $"{chartMax:F0} km";
        YLabelMidHigh.Text = $"{(chartMax * 0.75):F0} km";
        YLabelMid.Text = $"{(chartMax * 0.50):F0} km";
        YLabelLow.Text = $"{(chartMax * 0.25):F0} km";

    
        double maxBarHeight = 200;

        SetBarHeight(BarMon, dailyDistances[0], chartMax, maxBarHeight);
        SetBarHeight(BarTue, dailyDistances[1], chartMax, maxBarHeight);
        SetBarHeight(BarWed, dailyDistances[2], chartMax, maxBarHeight);
        SetBarHeight(BarThu, dailyDistances[3], chartMax, maxBarHeight);
        SetBarHeight(BarFri, dailyDistances[4], chartMax, maxBarHeight);
        SetBarHeight(BarSat, dailyDistances[5], chartMax, maxBarHeight);
        SetBarHeight(BarSun, dailyDistances[6], chartMax, maxBarHeight);
    }

    private void SetBarHeight(BoxView bar, double distance, double chartMax, double maxBarHeight)
    {
        if (chartMax <= 0)
        {
            bar.HeightRequest = 8;
            return;
        }

        double height = (distance / chartMax) * maxBarHeight;

        if (distance <= 0)
            height = 6;
        else if (height < 12)
            height = 12;

        bar.HeightRequest = height;
    }

    private string FormatSeconds(int totalSeconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);

        if (time.TotalHours >= 1)
        {
            return $"{(int)time.TotalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";
        }

        return $"{time.Minutes:D2}:{time.Seconds:D2} min";
    }

    private string GetFavoriteActivitiesText(List<WorkoutRecord> records)
    {
        var activityCounts = records
            .GroupBy(r => r.ActivityType)
            .Select(g => new
            {
                ActivityType = g.Key,
                Count = g.Count()
            })
            .ToList();

        if (activityCounts.Count == 0)
            return "None";

        int maxCount = activityCounts.Max(x => x.Count);

        var favorites = activityCounts
            .Where(x => x.Count == maxCount)
            .Select(x => x.ActivityType)
            .OrderBy(x => x)
            .ToList();

        return string.Join(", ", favorites);
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//RunMainPage");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WalkMainPage");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//CycleMainPage");
    }
}