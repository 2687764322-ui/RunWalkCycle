namespace MauiApp1;

public partial class WalkSummary : ContentPage
{
    public WalkSummary()
    {
        InitializeComponent();
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Save", "Walk activity summary saved.", "OK");
    }

    private async void RunButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Run", "Go to Run page.", "OK");
    }

    private async void WalkButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Walk", "You are already on Walk Summary page.", "OK");
    }

    private async void CycleButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cycle", "Go to Cycle page.", "OK");
    }
}