using MauiApp1.Services;

namespace MauiApp1;

public partial class ProfilePage : ContentPage
{
    private int _profileId = 0;

    public ProfilePage()
    {
        InitializeComponent();
        DobPicker.Date = new DateTime(2002, 8, 19);
        GenderStatusLabel.Text = "Selected: None";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(150);
            await LoadProfileAsync();
        });
    }

    private async Task LoadProfileAsync()
    {
        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        var profile = await databaseService.GetProfileAsync();
        if (profile == null)
            return;

        _profileId = profile.Id;

        NameEntry.Text = profile.Name;
        HeightEntry.Text = profile.HeightCm > 0 ? profile.HeightCm.ToString() : "";
        WeightEntry.Text = profile.WeightKg > 0 ? profile.WeightKg.ToString() : "";
        GoalWeightEntry.Text = profile.GoalWeightKg > 0 ? profile.GoalWeightKg.ToString() : "";

        if (profile.DateOfBirth != default)
        {
            DobPicker.Date = profile.DateOfBirth;
        }

        if (profile.Gender == "Male")
        {
            MaleRadio.IsChecked = true;
            GenderStatusLabel.Text = "Selected: Male";
        }
        else if (profile.Gender == "Female")
        {
            FemaleRadio.IsChecked = true;
            GenderStatusLabel.Text = "Selected: Female";
        }
        else
        {
            MaleRadio.IsChecked = false;
            FemaleRadio.IsChecked = false;
            GenderStatusLabel.Text = "Selected: None";
        }
    }

    private async void SaveProfileButton_Clicked(object sender, EventArgs e)
    {
        var databaseService = Handler?.MauiContext?.Services.GetService<DatabaseService>();
        if (databaseService == null)
            return;

        double.TryParse(HeightEntry.Text, out double heightCm);
        double.TryParse(WeightEntry.Text, out double weightKg);
        double.TryParse(GoalWeightEntry.Text, out double goalWeightKg);

        string gender = "None";
        if (MaleRadio.IsChecked)
        {
            gender = "Male";
        }
        else if (FemaleRadio.IsChecked)
        {
            gender = "Female";
        }

        var profile = new UserProfile
        {
            Id = _profileId,
            Name = NameEntry.Text?.Trim() ?? "",
            Gender = gender,
            HeightCm = heightCm,
            WeightKg = weightKg,
            DateOfBirth = DobPicker.Date.GetValueOrDefault(new DateTime(2002, 8, 19)),
            GoalWeightKg = goalWeightKg
        };

        await databaseService.SaveProfileAsync(profile);

        var savedProfile = await databaseService.GetProfileAsync();
        if (savedProfile != null)
        {
            _profileId = savedProfile.Id;
        }

        await DisplayAlert("Saved", "Profile saved successfully.", "OK");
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