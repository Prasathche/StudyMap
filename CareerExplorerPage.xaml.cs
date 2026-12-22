using System.Collections.ObjectModel;
using StudyMap.Models;
using StudyMap.Services;

namespace StudyMap;

public partial class CareerExplorerPage : ContentPage
{
    private const int PageSize = 30;
    private readonly CareersService _careersService = new();
    private readonly List<Career> _allCareers = [];
    private List<Career> _filteredCareers = [];
    private bool _isLoaded;
    private string _searchText = string.Empty;
    private string _selectedCategory = "All";
    private int _visibleCount;

    public ObservableCollection<Career> FilteredCareers { get; } = [];
    public ObservableCollection<Career> PopularCareers { get; } = [];

    public CareerExplorerPage()
    {
        InitializeComponent();
        BindingContext = this;
        ApplyCategoryStyles();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_isLoaded) return;
        _isLoaded = true;
        await LoadCareersAsync();
    }

    private async Task LoadCareersAsync()
    {
        try
        {
            var careers = await _careersService.GetAllCareersAsync();
            _allCareers.Clear();
            _allCareers.AddRange(careers);
            ApplyFilters();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CareerExplorer] {ex}");
            await DisplayAlertAsync("Career Explorer", "Unable to load careers right now.", "OK");
        }
    }

    private CancellationTokenSource? _searchDebounceCts;

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        // TextChanged is the authoritative search event. This also fires when
        // the Entry clear button removes the text, so the full list returns.
        _searchText = e.NewTextValue?.Trim() ?? string.Empty;
        ClearSearchButton.IsVisible = !string.IsNullOrWhiteSpace(_searchText);

        _searchDebounceCts?.Cancel();
        _searchDebounceCts?.Dispose();

        var cts = new CancellationTokenSource();
        _searchDebounceCts = cts;

        try
        {
            await Task.Delay(250, cts.Token);

            if (!cts.IsCancellationRequested)
                ApplyFilters();
        }
        catch (OperationCanceledException)
        {
            // A newer keystroke arrived; ignore this pending search.
        }
    }

    private void OnSearchCompleted(object? sender, EventArgs e)
    {
        _searchText = SearchEntry?.Text?.Trim() ?? string.Empty;
        ClearSearchButton.IsVisible = !string.IsNullOrWhiteSpace(_searchText);
        ApplyFilters();
    }

    private void OnClearSearchClicked(object? sender, EventArgs e)
    {
        SearchEntry.Text = string.Empty;
        SearchEntry.Focus();
    }

    private void OnCategoryClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button) return;
        _selectedCategory = button.Text switch
        {
            "Arts & Creative Studies" => "Arts",
            "Humanities & Social Sciences" => "Humanities",
            _ => button.Text
        };
        ApplyCategoryStyles();
        ApplyFilters();
    }

    private async void OnCareerTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not Career career) return;

        // Preserve the exact ordering/filtering currently shown in Explorer
        // so detail-page swipes follow the same sequence as the list.
        CareerDetailPage.SetSwipeOrder(_filteredCareers);
        await Shell.Current.GoToAsync($"{nameof(CareerDetailPage)}?careerId={Uri.EscapeDataString(career.Id)}");
    }

    private async void OnHomeTapped(object? sender, TappedEventArgs e)
    {
        try { await Shell.Current.GoToAsync(nameof(MyCareerPage)); }
        catch (Exception ex) { await DisplayAlertAsync("Navigation Error", ex.ToString(), "OK"); }
    }

    private async void OnMyCareerTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MyCareerPage));
    }

    private void ApplyFilters()
    {
        var filtered = _allCareers
            .Where(career =>
                (_selectedCategory == "All" || career.Category.Equals(_selectedCategory, StringComparison.OrdinalIgnoreCase) || career.AdditionalPathways.Any(p => p.Equals(_selectedCategory, StringComparison.OrdinalIgnoreCase))) &&
                (string.IsNullOrWhiteSpace(_searchText) ||
                 career.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.Description.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.Category.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.SalaryRangeIndia.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.FutureDemand.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.EducationPath.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
                 career.KeySkills.Any(skill => skill.Contains(_searchText, StringComparison.OrdinalIgnoreCase)) ||
                 career.EntranceExams.Any(exam => exam.Contains(_searchText, StringComparison.OrdinalIgnoreCase)) ||
                 career.SearchAliases.Any(alias => alias.Contains(_searchText, StringComparison.OrdinalIgnoreCase)) ||
                 career.Workplaces.Any(workplace => workplace.Contains(_searchText, StringComparison.OrdinalIgnoreCase))))
            .ToList();

        if (!string.IsNullOrWhiteSpace(_searchText))
        {
            filtered = filtered
                .OrderBy(career => GetSearchPriority(career, _searchText))
                .ThenBy(career => GetMatchingAliasLength(career, _searchText))
                .ThenBy(career => career.Name)
                .ToList();
        }
        else
        {
            filtered = filtered.OrderBy(career => career.Name).ToList();
        }

        TotalCareerCountLabel.Text = $"{_allCareers.Count} total careers";

        _filteredCareers = filtered;
        _visibleCount = Math.Min(PageSize, _filteredCareers.Count);
        RefreshVisibleCareers();

        var popular = filtered.Where(career => career.IsPopular).Take(6).ToList();
        if (popular.Count == 0) popular = filtered.Take(6).ToList();
        ResetCollection(PopularCareers, popular);
    }

    private void RefreshVisibleCareers()
    {
        ResetCollection(FilteredCareers, _filteredCareers.Take(_visibleCount).ToList());
        UpdateLoadMoreFooter();
    }

    private void UpdateLoadMoreFooter()
    {
        LoadMoreButton.IsVisible = _visibleCount < _filteredCareers.Count;
        LoadMoreButton.Text = $"Load more careers\n{Math.Max(0, _filteredCareers.Count - _visibleCount)} remaining";
    }

    private void OnLoadMoreClicked(object? sender, EventArgs e)
    {
        if (_visibleCount >= _filteredCareers.Count)
            return;

        // Append only the next page. Clearing and rebuilding the entire
        // BindableLayout causes Android's parent ScrollView to jump to the top.
        var nextVisibleCount = Math.Min(_visibleCount + PageSize, _filteredCareers.Count);
        for (var index = _visibleCount; index < nextVisibleCount; index++)
            FilteredCareers.Add(_filteredCareers[index]);

        _visibleCount = nextVisibleCount;
        UpdateLoadMoreFooter();
    }

    private static int GetSearchPriority(Career career, string searchText)
    {
        if (career.SearchAliases.Any(alias => alias.Equals(searchText, StringComparison.OrdinalIgnoreCase))) return 0;
        if (career.SearchAliases.Any(alias => alias.StartsWith(searchText, StringComparison.OrdinalIgnoreCase))) return 1;
        if (career.SearchAliases.Any(alias => alias.Contains(searchText, StringComparison.OrdinalIgnoreCase))) return 2;
        if (career.Name.StartsWith(searchText, StringComparison.OrdinalIgnoreCase)) return 3;
        if (career.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)) return 4;
        return 5;
    }

    private static int GetMatchingAliasLength(Career career, string searchText)
    {
        var matchingAlias = career.SearchAliases
            .Where(alias => alias.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .OrderBy(alias => alias.Length)
            .FirstOrDefault();
        return matchingAlias?.Length ?? int.MaxValue;
    }

    private void ResetCollection(ObservableCollection<Career> collection, IReadOnlyCollection<Career> items)
    {
        collection.Clear();
        foreach (var item in items) collection.Add(item);
    }

    private void ApplyCategoryStyles()
    {
        SetCategoryButtonState(AllCategoryButton, _selectedCategory == "All");
        SetCategoryButtonState(ScienceCategoryButton, _selectedCategory == "Science");
        SetCategoryButtonState(CommerceCategoryButton, _selectedCategory == "Commerce");
        SetCategoryButtonState(ArtsCategoryButton, _selectedCategory == "Arts");
        SetCategoryButtonState(HumanitiesCategoryButton, _selectedCategory == "Humanities");
    }

    private static void SetCategoryButtonState(Button button, bool isSelected)
    {
        button.BackgroundColor = isSelected ? Color.FromArgb("#17203B") : Colors.White;
        button.TextColor = isSelected ? Colors.White : Color.FromArgb("#6F7691");
    }
}
