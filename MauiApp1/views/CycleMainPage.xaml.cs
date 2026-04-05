namespace MauiApp1;

public partial class CycleMainPage : ContentPage
{
    private readonly List<PresetRoute> _routes = new()
    {
        new PresetRoute
        {
            Id = 1,
            Name = "Marina Bay Loop",
            DistanceKm = 3.5,
            MapImage = "map1.png"
        },
        new PresetRoute
        {
            Id = 2,
            Name = "East Coast Park",
            DistanceKm = 5.0,
            MapImage = "map2.png"
        },
        new PresetRoute
        {
            Id = 3,
            Name = "MacRitchie Trail",
            DistanceKm = 6.8,
            MapImage = "map3.png"
        }
    };

    private PresetRoute? _selectedRoute;

    public CycleMainPage()
    {
        InitializeComponent();
        LoadRoutes();
    }

    private void LoadRoutes()
    {
        RoutePicker.ItemsSource = _routes;
        RoutePicker.ItemDisplayBinding = new Binding("Name");
        RoutePicker.SelectedIndex = 0;
    }

    private void RoutePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RoutePicker.SelectedIndex < 0)
            return;

        _selectedRoute = _routes[RoutePicker.SelectedIndex];
        UpdateRouteDisplay();
    }

    private void UpdateRouteDisplay()
    {
        if (_selectedRoute == null)
            return;

        RouteNameLabel.Text = _selectedRoute.Name;
        DistanceLabel.Text = $"{_selectedRoute.DistanceKm:F2} km";
        RouteMapImage.Source = _selectedRoute.MapImage;
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        if (_selectedRoute == null)
            return;

        WorkoutSessionData.ActivityType = "Cycle";
        WorkoutSessionData.RouteName = _selectedRoute.Name;
        WorkoutSessionData.RouteDistanceKm = _selectedRoute.DistanceKm;
        WorkoutSessionData.RouteMapImage = _selectedRoute.MapImage;
        WorkoutSessionData.DistanceText = $"{_selectedRoute.DistanceKm:F2} km";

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