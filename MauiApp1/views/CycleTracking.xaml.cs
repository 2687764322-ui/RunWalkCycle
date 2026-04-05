using System.Diagnostics;

namespace MauiApp1;

public partial class CycleTracking : ContentPage
{
    private IDispatcherTimer? _uiTimer;
    private readonly Stopwatch _stopwatch = new();
    private bool _isPaused = false;

    public CycleTracking()
    {
        InitializeComponent();

        DistanceLabel.Text = $"{WorkoutSessionData.RouteDistanceKm:F2} km";
        MapImage.Source = WorkoutSessionData.RouteMapImage;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_stopwatch.IsRunning && !_isPaused)
        {
            StartWorkout();
        }
    }

    private void StartWorkout()
    {
        StopUiTimer();

        _isPaused = false;
        PauseButton.Text = "PAUSE";

        _stopwatch.Reset();
        _stopwatch.Start();

        UpdateTimeLabel();

        _uiTimer = Dispatcher.CreateTimer();
        _uiTimer.Interval = TimeSpan.FromMilliseconds(250);
        _uiTimer.Tick += UiTimer_Tick;
        _uiTimer.Start();
    }

    private void UiTimer_Tick(object? sender, EventArgs e)
    {
        UpdateTimeLabel();
    }

    private void UpdateTimeLabel()
    {
        TimeSpan elapsed = _stopwatch.Elapsed;
        TimeLabel.Text = elapsed.ToString(@"mm\:ss");
    }

    private void StopUiTimer()
    {
        if (_uiTimer != null)
        {
            _uiTimer.Stop();
            _uiTimer.Tick -= UiTimer_Tick;
            _uiTimer = null;
        }
    }

    private void PauseButton_Clicked(object sender, EventArgs e)
    {
        if (_stopwatch.IsRunning)
        {
            _stopwatch.Stop();
            _isPaused = true;
            PauseButton.Text = "RESUME";
        }
        else
        {
            _stopwatch.Start();
            _isPaused = false;
            PauseButton.Text = "PAUSE";
        }
    }

    private async void StopButton_Clicked(object sender, EventArgs e)
    {
        _stopwatch.Stop();
        StopUiTimer();

        WorkoutSessionData.ActivityType = "Cycle";
        WorkoutSessionData.TimeSeconds = (int)_stopwatch.Elapsed.TotalSeconds;
        WorkoutSessionData.TimeText = _stopwatch.Elapsed.ToString(@"mm\:ss");
        WorkoutSessionData.DistanceText = $"{WorkoutSessionData.RouteDistanceKm:F2} km";
        WorkoutSessionData.DateText = DateTime.Now.ToString("dd/MM/yyyy");

        await Shell.Current.GoToAsync(nameof(CycleSummary));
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