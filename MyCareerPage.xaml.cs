using System.Text.Json;
using StudyMap.Models;
using StudyMap.Services;

namespace StudyMap;

public partial class MyCareerPage : ContentPage
{
    private readonly FavoritesService _favoritesService = new();
    private readonly SavedRoadmapsService _savedRoadmapsService = new();
    private readonly RecentlyViewedService _recentlyViewedService = new();

    private List<Career> _allCareers = [];

    public MyCareerPage()
    {
        InitializeComponent();

        CareerCountLabel.Text = "0";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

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
            "This will permanently remove all saved careers, recently viewed careers and saved roadmaps from this device. Your career catalogue and app settings will not be affected. Continue?",
            "Clear Data",
            "Cancel");

        if (!confirm)
            return;

        _favoritesService.Clear();
        _recentlyViewedService.Clear();
        _savedRoadmapsService.Clear();

        await LoadSavedCareersAsync();

        await DisplayAlertAsync(
            "Data Cleared",
            "Your favourites, recent careers and saved roadmaps have been cleared from this device.",
            "OK");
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

        await Shell.Current.GoToAsync(
            $"{nameof(CareerRoadmapPage)}?careerId={Uri.EscapeDataString(career.Id)}");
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
        // My Career is a pushed page. Pop it first so Shell is no longer
        // sitting on top of the Explore page, then explicitly select the
        // Explore ShellContent route.
        if (Shell.Current.CurrentPage is MyCareerPage)
        {
            await Shell.Current.Navigation.PopAsync();
        }

        await Shell.Current.GoToAsync("//Explore");
    }
}