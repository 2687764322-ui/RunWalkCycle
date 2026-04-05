using MauiApp1.Services;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;

namespace MauiApp1;

public partial class CycleSummary : ContentPage
{
    public CycleSummary()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        TimeValueLabel.Text = WorkoutSessionData.TimeText;

        if (DateValueLabel != null)
        {
            DateValueLabel.Text = WorkoutSessionData.DateText;
        }

        MapImage.Source = WorkoutSessionData.RouteMapImage;
        DistanceValueLabel.Text = $"{WorkoutSessionData.RouteDistanceKm:F2} km";
        AvgPaceValueLabel.Text = CalculatePaceText(
            WorkoutSessionData.RouteDistanceKm,
            WorkoutSessionData.TimeSeconds);
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        var record = new WorkoutRecord
        {
            ActivityType = "Cycle",
            WorkoutDate = DateTime.Now,
            DurationSeconds = WorkoutSessionData.TimeSeconds,
            DistanceKm = WorkoutSessionData.RouteDistanceKm,
            AvgPace = CalculatePaceValue(
                WorkoutSessionData.RouteDistanceKm,
                WorkoutSessionData.TimeSeconds)
        };

        await databaseService.SaveWorkoutAsync(record);

        // notification
        var request = new NotificationRequest
        {
            NotificationId = new Random().Next(),
            Title = "Workout Saved",
            Description = $"Cycle {record.DistanceKm:F2} km completed!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(1)
            }
        };

        await LocalNotificationCenter.Current.Show(request);

        // 跳转页面
        await Shell.Current.GoToAsync(nameof(HistoryPage));
    }
    private double CalculatePaceValue(double distanceKm, int totalSeconds)
    {
        if (distanceKm <= 0 || totalSeconds <= 0)
            return 0;

        return (totalSeconds / 60.0) / distanceKm;
    }

    private string CalculatePaceText(double distanceKm, int totalSeconds)
    {
        if (distanceKm <= 0 || totalSeconds <= 0)
            return "0:00 min/km";

        double totalMinutesPerKm = (totalSeconds / 60.0) / distanceKm;

        int minutes = (int)Math.Floor(totalMinutesPerKm);
        int seconds = (int)Math.Round((totalMinutesPerKm - minutes) * 60);

        if (seconds == 60)
        {
            minutes++;
            seconds = 0;
        }

        return $"{minutes}:{seconds:D2} min/km";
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