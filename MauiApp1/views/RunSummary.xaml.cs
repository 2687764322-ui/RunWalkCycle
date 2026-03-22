using MauiApp1.Services;

namespace MauiApp1;

public partial class RunSummary : ContentPage
{
    public RunSummary()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        TimeValueLabel.Text = $"{WorkoutSessionData.TimeText} min";

        if (DateValueLabel != null)
        {
            DateValueLabel.Text = WorkoutSessionData.DateText;
        }
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        var record = new WorkoutRecord
        {
            ActivityType = "Run",
            WorkoutDate = DateTime.Now,
            DurationSeconds = WorkoutSessionData.TimeSeconds,
            DistanceKm = 2.45,
            AvgPace = 8.02
        };

        await databaseService.SaveWorkoutAsync(record);
        await Shell.Current.GoToAsync(nameof(HistoryPage));
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Unsaved Data",
            "You have not saved the data. Do you want to start a new workout?",
            "Yes",
            "No");

        if (answer)
        {
            await Shell.Current.GoToAsync("//RunMainPage");
        }
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Unsaved Data",
            "You have not saved the data. Do you want to start a new workout?",
            "Yes",
            "No");

        if (answer)
        {
            await Shell.Current.GoToAsync("//WalkMainPage");
        }
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Unsaved Data",
            "You have not saved the data. Do you want to start a new workout?",
            "Yes",
            "No");

        if (answer)
        {
            await Shell.Current.GoToAsync("//CycleMainPage");
        }
    }
}
