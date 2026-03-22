using System.Diagnostics;
using System.Globalization;

namespace MauiApp1;

public partial class CycleTracking : ContentPage
{
    private IDispatcherTimer? _uiTimer;
    private readonly Stopwatch _stopwatch = new();
    private bool _isPaused = false;

    public CycleTracking()
    {
        InitializeComponent();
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
        TimeLabel.Text = $"{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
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

    private async void PauseButton_Clicked(object sender, EventArgs e)
    {
        if (_isPaused)
        {
            _stopwatch.Start();
            PauseButton.Text = "PAUSE";
        }
        else
        {
            _stopwatch.Stop();
            PauseButton.Text = "CONTINUE";
        }

        _isPaused = !_isPaused;
        await Task.CompletedTask;
    }

    private async void StopButton_Clicked(object sender, EventArgs e)
    {
        _stopwatch.Stop();
        StopUiTimer();

        WorkoutSessionData.ActivityType = "Cycle";
        WorkoutSessionData.TimeSeconds = (int)_stopwatch.Elapsed.TotalSeconds;
        WorkoutSessionData.TimeText = $"{_stopwatch.Elapsed.Minutes:D2}:{_stopwatch.Elapsed.Seconds:D2}";
        WorkoutSessionData.DistanceText = "02.45 km";
        WorkoutSessionData.AvgPaceText = "08.02 min/km";
        WorkoutSessionData.DateText = DateTime.Now.ToString("MMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture);

        await Shell.Current.GoToAsync(nameof(CycleSummary));
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notice", "Please end the exercise first!", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notice", "Please end the exercise first!", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notice", "Please end the exercise first!", "OK");
    }

    private async void Profile_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notice", "Please end the exercise first!", "OK");
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopUiTimer();
        _stopwatch.Stop();
    }
}