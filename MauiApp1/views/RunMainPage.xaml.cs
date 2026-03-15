namespace MauiApp1;

public partial class RunMainPage : ContentPage
{
    public RunMainPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Start", "Activity tracking started.", "OK");
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Run", "Run mode selected.", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Walk", "Walk mode selected.", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cycle", "Cycle mode selected.", "OK");
    }
}