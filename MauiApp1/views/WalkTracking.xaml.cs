namespace MauiApp1;

public partial class WalkTracking : ContentPage
{
    public WalkTracking()
    {
        InitializeComponent();
    }

    private async void PauseButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Pause", "Walk tracking paused.", "OK");
    }

    private async void StopButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Stop", "Walk tracking stopped.", "OK");
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Run", "Go to Run page.", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Walk", "You are already on Walk Tracking page.", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cycle", "Go to Cycle page.", "OK");
    }
}