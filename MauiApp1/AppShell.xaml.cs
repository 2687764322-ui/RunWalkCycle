namespace MauiApp1;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(RunTracking), typeof(RunTracking));
        Routing.RegisterRoute(nameof(RunSummary), typeof(RunSummary));
        Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
        Routing.RegisterRoute(nameof(WeeklyStatsPage), typeof(WeeklyStatsPage));

        Routing.RegisterRoute(nameof(WalkTracking), typeof(WalkTracking));
        Routing.RegisterRoute(nameof(WalkSummary), typeof(WalkSummary));

        Routing.RegisterRoute(nameof(CycleTracking), typeof(CycleTracking));
        Routing.RegisterRoute(nameof(CycleSummary), typeof(CycleSummary));
    }
}