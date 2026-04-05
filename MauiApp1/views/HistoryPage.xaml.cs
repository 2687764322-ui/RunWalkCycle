using MauiApp1.Services;

namespace MauiApp1;

public partial class HistoryPage : ContentPage
{
    public HistoryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(150);

            HistoryDatePicker.Date = DateTime.Today;
            await LoadHistoryForDateAsync(DateTime.Today);
        });
    }

    private async void HistoryDatePicker_DateSelected(object sender, DateChangedEventArgs e)
    {
        await LoadHistoryForDateAsync(e.NewDate);
    }

    private async Task LoadHistoryForDateAsync(DateTime? selectedDate)
    {
        if (!selectedDate.HasValue)
            return;

        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        var records = await databaseService.GetWorkoutsByDateAsync(selectedDate.Value);

        int runSeconds = records.Where(r => r.ActivityType == "Run").Sum(r => r.DurationSeconds);
        int walkSeconds = records.Where(r => r.ActivityType == "Walk").Sum(r => r.DurationSeconds);
        int cycleSeconds = records.Where(r => r.ActivityType == "Cycle").Sum(r => r.DurationSeconds);

        RunTimeLabel.Text = FormatSeconds(runSeconds);
        WalkTimeLabel.Text = FormatSeconds(walkSeconds);
        CycleTimeLabel.Text = FormatSeconds(cycleSeconds);

        double runDistance = records.Where(r => r.ActivityType == "Run").Sum(r => r.DistanceKm);
        double walkDistance = records.Where(r => r.ActivityType == "Walk").Sum(r => r.DistanceKm);
        double cycleDistance = records.Where(r => r.ActivityType == "Cycle").Sum(r => r.DistanceKm);

        RunDistanceLabel.Text = $"{runDistance:F2} km";
        WalkDistanceLabel.Text = $"{walkDistance:F2} km";
        CycleDistanceLabel.Text = $"{cycleDistance:F2} km";
    }

    private string FormatSeconds(int totalSeconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
        return $"{time.Minutes:D2}:{time.Seconds:D2} min";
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