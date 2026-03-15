namespace MauiApp1;

public partial class CycleSummary : ContentPage
{
    public CycleSummary()
    {
        InitializeComponent();
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Save", "Cycle activity summary saved.", "OK");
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
        await DisplayAlert("Cycle", "You are already on Cycle Summary page.", "OK");
    }
}