namespace MauiApp1;

public partial class WalkPage : ContentPage
{
    public WalkPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Start", "Walk activity started.", "OK");
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Run", "Go to Run page.", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Walk", "You are already on Walk page.", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cycle", "Go to Cycle page.", "OK");
    }
}