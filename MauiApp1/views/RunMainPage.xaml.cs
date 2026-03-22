namespace MauiApp1;

public partial class RunMainPage : ContentPage
{
    public RunMainPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RunTracking));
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