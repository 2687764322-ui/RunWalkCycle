namespace MauiApp1;

public partial class CycleTracking : ContentPage
{
    public CycleTracking()
    {
        InitializeComponent();
    }

    private async void PauseButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Pause", "Cycle tracking paused.", "OK");
    }

    private async void StopButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Stop", "Cycle tracking stopped.", "OK");
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Run", "Go to Run page.", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Walk", "Go to Walk page.", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cycle", "You are already on Cycle Tracking page.", "OK");
    }
}