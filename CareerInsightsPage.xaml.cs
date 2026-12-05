using Microsoft.Maui.Controls.Shapes;
using StudyMap.Models;
using StudyMap.Services;

namespace StudyMap;

[QueryProperty(nameof(CareerId), "careerId")]
public partial class CareerInsightsPage : ContentPage
{
    private readonly ParentInsightsService _service = new();
    private string _careerId = string.Empty;

    public CareerInsightsPage()
    {
        InitializeComponent();
    }

    public string CareerId
    {
        get => _careerId;
        set
        {
            _careerId = Uri.UnescapeDataString(value ?? string.Empty);
            MainThread.BeginInvokeOnMainThread(async () => await LoadInsightAsync(_careerId));
        }
    }

    private async Task LoadInsightAsync(string careerId)
    {
        if (string.IsNullOrWhiteSpace(careerId))
            return;

        LoadingOverlay.IsVisible = true;

        var career = await _service.GetCareerByIdAsync(careerId);
        if (career is null)
        {
            LoadingOverlay.IsVisible = false;
            await DisplayAlertAsync("Parent Insights", "We couldn't find information for this career.", "OK");
            return;
        }

        var insight = _service.BuildInsight(career);
        Populate(career, insight);
        LoadingOverlay.IsVisible = false;
    }

    private void Populate(Career career, CareerParentInsight insight)
    {
        CareerIconLabel.Text = career.Icon;
        CareerNameLabel.Text = career.Name;
        CareerCategoryLabel.Text = $"{career.Category} Stream";
        SnapshotLabel.Text = career.Description;

        BuildIndicatorCards(insight);

        DurationLabel.Text = insight.TypicalUGDuration;
        BuildChips(UgCoursesLayout, insight.UGCourses, "#E4F3EF", "#2E7D6B");
        BuildChips(PgCoursesLayout, insight.PGCourses, "#EEF0F6", "#5C6478");

        ExamsSection.IsVisible = insight.EntranceExams.Count > 0;
        BuildChips(ExamsLayout, insight.EntranceExams, "#FFF2E7", "#B85C26");

        BuildInternationalOpportunity(career);
        BuildCheckList(ConsiderationsLayout, insight.ParentConsiderations, "❓", "#2E7D6B", "#E4F3EF");
        BuildChips(SuitableForLayout, insight.SuitableFor, "#E4F3EF", "#2E7D6B");
        BuildCheckList(ThingsToConsiderLayout, insight.ThingsToConsider, "•", "#B85C26", "#FFF2E7");
    }

    private void BuildInternationalOpportunity(Career career)
    {
        var name = career.Name.ToLowerInvariant();

        string level;
        string description;

        if (name.Contains("software") || name.Contains("developer") || name.Contains("data") ||
            name.Contains("cyber") || name.Contains("cloud") || name.Contains("ai") ||
            name.Contains("machine learning") || name.Contains("engineering"))
        {
            level = "🟢 Very High";
            description = $"{career.Name} has strong international mobility, with opportunities across global companies and markets. Strong technical skills, relevant experience and communication skills can improve overseas opportunities.";
        }
        else if (name.Contains("account") || name.Contains("acca") || name.Contains("finance") ||
                 name.Contains("audit") || name.Contains("econom") || name.Contains("business"))
        {
            level = "🟢 High";
            description = $"{career.Name} can offer good international opportunities, especially with multinational companies and globally recognised qualifications or professional experience.";
        }
        else if (name.Contains("doctor") || name.Contains("physician") || name.Contains("nurse") ||
                 name.Contains("pharmac") || name.Contains("physiotherap") || name.Contains("medical"))
        {
            level = "🟡 Good, but regulated";
            description = $"{career.Name} has international demand, but working abroad usually requires country-specific licensing, registration and qualification recognition.";
        }
        else
        {
            level = "🟡 Varies by country";
            description = $"{career.Name} may offer international opportunities depending on the country, employer, qualifications and relevant experience. Check local licensing or qualification requirements where applicable.";
        }

        InternationalOpportunityLevelLabel.Text = level;
        InternationalOpportunityDescriptionLabel.Text = description;
    }

    private void BuildIndicatorCards(CareerParentInsight insight)
    {
        IndicatorsLayout.Children.Clear();

        IndicatorsLayout.Children.Add(CreateIndicatorCard("💰", "Earning Potential", string.Empty, insight.SalaryRangeText, insight.SalaryDescription));
        IndicatorsLayout.Children.Add(CreateIndicatorCard("🧭", "Job Stability", insight.StabilityIndicator, insight.StabilityLevel, insight.StabilityDescription));
        IndicatorsLayout.Children.Add(CreateIndicatorCard("📈", "Future Demand", insight.FutureDemandIndicator, insight.FutureDemandLevel, insight.FutureDemandDescription));
        IndicatorsLayout.Children.Add(CreateIndicatorCard("🎓", "Education & Skill Difficulty", insight.DifficultyIndicator, insight.DifficultyLevel, insight.DifficultyDescription));
        IndicatorsLayout.Children.Add(CreateIndicatorCard("🏁", "Competition", insight.CompetitionIndicator, insight.CompetitionLevel, insight.CompetitionDescription));
    }

    private static Border CreateIndicatorCard(string icon, string title, string indicator, string level, string description)
    {
        var headerLabel = new Label
        {
            Text = $"{icon} {title}",
            FontFamily = "OpenSansSemibold",
            FontSize = 15,
            TextColor = Color.FromArgb("#17203B")
        };

        var levelLabel = new Label
        {
            Text = string.IsNullOrEmpty(indicator) ? level : $"{indicator} {level}",
            FontFamily = "OpenSansSemibold",
            FontSize = 17,
            TextColor = Color.FromArgb("#17203B")
        };

        var descriptionLabel = new Label
        {
            Text = description,
            FontSize = 13,
            TextColor = Color.FromArgb("#6F7691"),
            LineBreakMode = LineBreakMode.WordWrap,
            HorizontalOptions = LayoutOptions.Fill
        };

        var content = new VerticalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.Fill,
            Children = { headerLabel, levelLabel, descriptionLabel }
        };

        return new Border
        {
            StrokeThickness = 0,
            Padding = new Thickness(18),
            BackgroundColor = Colors.White,
            HorizontalOptions = LayoutOptions.Fill,
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            Shadow = new Shadow { Brush = Color.FromArgb("#08000000"), Offset = new Point(0, 4), Radius = 12, Opacity = 1 },
            Content = content
        };
    }

    private static void BuildChips(FlexLayout layout, IEnumerable<string> items, string bg, string fg)
    {
        layout.Children.Clear();
        foreach (var item in items)
        {
            var chip = new Border
            {
                StrokeThickness = 0,
                Padding = new Thickness(12, 6, 16, 6),
                Margin = new Thickness(0, 0, 8, 8),
                BackgroundColor = Color.FromArgb(bg),
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = new Label { Text = item, FontSize = 13, TextColor = Color.FromArgb(fg), LineBreakMode = LineBreakMode.NoWrap }
            };
            layout.Children.Add(chip);
        }

        if (!layout.Children.Any())
            layout.Children.Add(new Label { Text = "Information unavailable", FontSize = 13, TextColor = Color.FromArgb("#7D849A") });
    }

    private static void BuildCheckList(VerticalStackLayout layout, IEnumerable<string> items, string bullet, string bulletColor, string bubbleBg)
    {
        layout.Children.Clear();
        foreach (var item in items)
        {
            var bulletBubble = new Border
            {
                StrokeThickness = 0,
                BackgroundColor = Color.FromArgb(bubbleBg),
                Padding = new Thickness(7, 3),
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Start,
                StrokeShape = new RoundRectangle { CornerRadius = 8 },
                Content = new Label { Text = bullet, FontSize = 13, TextColor = Color.FromArgb(bulletColor) }
            };

            var textLabel = new Label
            {
                Text = item,
                FontSize = 14,
                TextColor = Color.FromArgb("#6F7691"),
                LineBreakMode = LineBreakMode.WordWrap,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Start
            };

            var row = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 10,
                HorizontalOptions = LayoutOptions.Fill
            };

            row.Add(bulletBubble, 0);
            row.Add(textLabel, 1);
            layout.Children.Add(row);
        }
    }

    private async void OnViewRoadmapClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_careerId))
            return;

        // CareerRoadmapPage is a ShellContent in the Plan tab, so navigate
        // to its absolute Shell route rather than treating it as a pushed route.
        await Shell.Current.GoToAsync(
            $"//{nameof(CareerRoadmapPage)}?careerId={Uri.EscapeDataString(_careerId)}");
    }

    private async void OnBackTapped(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnHomeTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MyCareerPage));
    }
}
