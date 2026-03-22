namespace MauiApp1;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
        DobPicker.Date = new DateTime(2002, 8, 19);
        GenderStatusLabel.Text = "Selected: None";
    }

    private void GenderRadio_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (MaleRadio.IsChecked)
        {
            GenderStatusLabel.Text = "Selected: Male";
        }
        else if (FemaleRadio.IsChecked)
        {
            GenderStatusLabel.Text = "Selected: Female";
        }
        else
        {
            GenderStatusLabel.Text = "Selected: None";
        }
    }

    private void NumberOnly_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry)
            return;

        string filtered = new string(e.NewTextValue?
            .Where(c => char.IsDigit(c) || c == '.')
            .ToArray());

        if (filtered.Count(c => c == '.') > 1)
        {
            int firstDotIndex = filtered.IndexOf('.');
            filtered = filtered.Substring(0, firstDotIndex + 1) +
                       filtered[(firstDotIndex + 1)..].Replace(".", "");
        }

        if (entry.Text != filtered)
        {
            entry.Text = filtered;
        }
    }

    private async void HistoryButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HistoryPage));
    }

    private async void WeeklyStatsButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(WeeklyStatsPage));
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