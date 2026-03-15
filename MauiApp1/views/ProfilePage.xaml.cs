namespace MauiApp1;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void HistoryButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("History", "Open History page.", "OK");
    }

    private async void WeeklyStatsButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Weekly Stats", "Open Weekly Stats page.", "OK");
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