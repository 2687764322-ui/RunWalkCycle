namespace MauiApp1;

public partial class CycleMainPage : ContentPage
{
    public CycleMainPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CycleTracking));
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