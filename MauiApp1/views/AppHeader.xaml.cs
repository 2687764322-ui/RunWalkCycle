namespace MauiApp1;

public partial class AppHeader : ContentView
{
    public static readonly BindableProperty TitleTextProperty =
        BindableProperty.Create(
            nameof(TitleText),
            typeof(string),
            typeof(AppHeader),
            string.Empty);

    public static readonly BindableProperty IsTrackingPageProperty =
        BindableProperty.Create(
            nameof(IsTrackingPage),
            typeof(bool),
            typeof(AppHeader),
            false);

    public static readonly BindableProperty IsSummaryPageProperty =
        BindableProperty.Create(
            nameof(IsSummaryPage),
            typeof(bool),
            typeof(AppHeader),
            false);

    public string TitleText
    {
        get => (string)GetValue(TitleTextProperty);
        set => SetValue(TitleTextProperty, value);
    }

    public bool IsTrackingPage
    {
        get => (bool)GetValue(IsTrackingPageProperty);
        set => SetValue(IsTrackingPageProperty, value);
    }

    public bool IsSummaryPage
    {
        get => (bool)GetValue(IsSummaryPageProperty);
        set => SetValue(IsSummaryPageProperty, value);
    }

    public AppHeader()
    {
        InitializeComponent();
    }

    private async void ProfileTapped(object sender, TappedEventArgs e)
    {
        if (IsTrackingPage)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Notice",
                "Please end the exercise first!",
                "OK");
            return;
        }

        if (IsSummaryPage)
        {
            bool answer = await Application.Current.MainPage.DisplayAlert(
                "Unsaved Data",
                "You haven't saved your data yet, do you want to give up this exercise?",
                "Yes",
                "No");

            if (answer)
            {
                await Shell.Current.GoToAsync("//ProfilePage");
            }

            return;
        }

        await Shell.Current.GoToAsync("//ProfilePage");
    }
}