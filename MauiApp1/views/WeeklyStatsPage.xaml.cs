namespace MauiApp1;

public partial class WeeklyStatsPage : ContentPage
{
    public WeeklyStatsPage()
    {
        InitializeComponent();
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