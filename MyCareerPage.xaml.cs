using System.Text.Json;
using StudyMap.Models;
using StudyMap.Services;

namespace StudyMap;

public partial class MyCareerPage : ContentPage
{
    private readonly FavoritesService _favoritesService = new();
    private readonly RecentlyViewedService _recentlyViewedService = new();
    private readonly SavedRoadmapsService _savedRoadmapsService = new();

    private List<Career> _allCareers = [];

    public MyCareerPage()
    {
        InitializeComponent();

        CareerCountLabel.Text = "0";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // My Career is a pushed page, not a bottom navigation destination.
        // Keep every bottom tab visually unselected while this page is open.
        var shell = Shell.Current;
        if (shell is not null)
        {
            var unselectedColor = Color.FromArgb("#6F7180");
            Shell.SetTabBarForegroundColor(shell, unselectedColor);
            Shell.SetTabBarTitleColor(shell, unselectedColor);
            Shell.SetTabBarUnselectedColor(shell, unselectedColor);
        }

        await LoadSavedCareersAsync();
    }

    private async Task LoadSavedCareersAsync()
    {
        try
        {
            await using var stream =
                await FileSystem.OpenAppPackageFileAsync("careers.json");

            _allCareers =
                await JsonSerializer.DeserializeAsync<List<Career>>(
                    stream,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    })
                ?? [];

            var favoriteIds = _favoritesService.GetAll();

            var savedCareers = _allCareers
                .Where(career => favoriteIds.Contains(career.Id))
                .ToList();

            CareerCountLabel.Text = savedCareers.Count.ToString();
            SavedCareersCollection.ItemsSource = savedCareers;
            SavedCareersCollection.IsVisible = savedCareers.Count > 0;
            SavedCareersEmptyState.IsVisible = savedCareers.Count == 0;

            var savedRoadmapIds = _savedRoadmapsService.GetAll();
            var savedRoadmaps = _allCareers
                .Where(career => savedRoadmapIds.Contains(career.Id))
                .ToList();

            RoadmapCountLabel.Text = savedRoadmaps.Count.ToString();
            SavedRoadmapsCollection.ItemsSource = savedRoadmaps;
            SavedRoadmapsCollection.IsVisible = savedRoadmaps.Count > 0;
            SavedRoadmapsEmptyState.IsVisible = savedRoadmaps.Count == 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[MyCareerPage] Failed to load saved careers: {ex}");
        }
    }

    private async void OnClearMyDataClicked(
        object? sender,
        EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Clear My Data",
            "This will permanently remove all favourite careers, recently viewed careers and saved roadmaps from this device. This action cannot be undone. Continue?",
            "Clear Data",
            "Cancel");

        if (!confirm)
            return;

        _favoritesService.Clear();
        _recentlyViewedService.Clear();
        _savedRoadmapsService.Clear();

        await LoadSavedCareersAsync();
    }

    private async void OnSavedCareerTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (e.Parameter is not Career career)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(CareerDetailPage)}?careerId={Uri.EscapeDataString(career.Id)}");
    }

    private async void OnSavedRoadmapTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (e.Parameter is not Career career)
            return;

        // CareerRoadmapPage is a top-level Shell tab, so navigate to its
        // absolute tab route instead of registering it again as a detail route.
        await Shell.Current.GoToAsync(
            $"//{nameof(CareerRoadmapPage)}?careerId={Uri.EscapeDataString(career.Id)}");
    }

    private async void OnBackClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnCareersTabTapped(
        object? sender,
        TappedEventArgs e)
    {
        SavedCareersSection.IsVisible = true;
        RoadmapsSection.IsVisible = false;

        CareersTab.BackgroundColor =
            Color.FromArgb("#5B3FD3");

        RoadmapsTab.BackgroundColor =
            Colors.White;

        SetTabTextColor(
            CareersTab,
            Colors.White);

        SetTabTextColor(
            RoadmapsTab,
            Color.FromArgb("#555555"));
    }

    private async void OnRemoveSavedCareerClicked(
        object? sender,
        EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.CommandParameter is not Career career)
            return;

        bool confirm = await DisplayAlertAsync(
            "Remove Career",
            $"Remove \"{career.Name}\" from your saved careers?",
            "Remove",
            "Cancel");

        if (!confirm)
            return;

        _favoritesService.Remove(career.Id);

        await LoadSavedCareersAsync();
    }

    private async void OnRemoveSavedRoadmapClicked(
        object? sender,
        EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.CommandParameter is not Career career)
            return;

        bool confirm = await DisplayAlertAsync(
            "Remove Roadmap",
            $"Remove the roadmap for \"{career.Name}\" from your saved roadmaps?",
            "Remove",
            "Cancel");

        if (!confirm)
            return;

        _savedRoadmapsService.Remove(career.Id);
        await LoadSavedCareersAsync();
    }

    private void OnRoadmapsTabTapped(
        object? sender,
        TappedEventArgs e)
    {
        SavedCareersSection.IsVisible = false;
        RoadmapsSection.IsVisible = true;

        RoadmapsTab.BackgroundColor =
            Color.FromArgb("#5B3FD3");

        CareersTab.BackgroundColor =
            Colors.White;

        SetTabTextColor(
            RoadmapsTab,
            Colors.White);

        SetTabTextColor(
            CareersTab,
            Color.FromArgb("#555555"));
    }

    private static void SetTabTextColor(
        Border border,
        Color color)
    {
        if (border.Content is Label label)
        {
            label.TextColor = color;
        }
    }

    private async void OnExploreClicked(
        object? sender,
        EventArgs e)
    {
        try
        {
            // Navigate to the absolute Shell route so the pushed My Career
            // page is removed and the actual Career Explorer tab is displayed.
            await Shell.Current.GoToAsync("//Explore");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[MyCareerPage] Failed to navigate to Career Explorer: {ex}");
            await DisplayAlertAsync(
                "Navigation Error",
                "Unable to open Career Explorer. Please try again.",
                "OK");
        }
    }
}
