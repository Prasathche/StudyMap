using System.Collections.Generic;

namespace StudyMap.Services;

/// <summary>
/// Persists the career IDs for roadmaps saved by the student.
/// </summary>
public class SavedRoadmapsService
{
    private readonly HashSet<string> _savedRoadmapIds = [];
    private const string PrefKey = "saved_roadmap_career_ids";

    public SavedRoadmapsService()
    {
        LoadFromPreferences();
    }

    public bool IsSaved(string careerId) =>
        !string.IsNullOrWhiteSpace(careerId) && _savedRoadmapIds.Contains(careerId);

    public bool Add(string careerId)
    {
        if (string.IsNullOrWhiteSpace(careerId))
            return false;

        _savedRoadmapIds.Add(careerId);
        return SaveToPreferences();
    }

    public void Remove(string careerId)
    {
        if (string.IsNullOrWhiteSpace(careerId))
            return;

        _savedRoadmapIds.Remove(careerId);
        SaveToPreferences();
    }

    public void Clear()
    {
        _savedRoadmapIds.Clear();
        SaveToPreferences();
    }

    public IReadOnlySet<string> GetAll() => _savedRoadmapIds;

    private void LoadFromPreferences()
    {
        try
        {
            var saved = Preferences.Default.Get(PrefKey, string.Empty);
            if (string.IsNullOrWhiteSpace(saved))
                return;

            foreach (var id in saved.Split(',', StringSplitOptions.RemoveEmptyEntries))
                _savedRoadmapIds.Add(id.Trim());
        }
        catch
        {
            // Gracefully fall back to an empty set.
        }
    }

    private bool SaveToPreferences()
    {
        try
        {
            var serialized = string.Join(',', _savedRoadmapIds);
            Preferences.Default.Set(PrefKey, serialized);
            var persisted = Preferences.Default.Get(PrefKey, string.Empty);
            return string.Equals(serialized, persisted, StringComparison.Ordinal);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SavedRoadmapsService] Persistence failed: {ex}");
            return false;
        }
    }
}
