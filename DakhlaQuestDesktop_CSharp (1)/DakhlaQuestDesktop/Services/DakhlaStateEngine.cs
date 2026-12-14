using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using DakhlaQuest.Models;

namespace DakhlaQuest.Services;

public static class DakhlaStateEngine
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string? ValidatePseudonyme(string raw)
    {
        string trimmed = (raw ?? string.Empty).Trim();
        if (trimmed.Length < 2)
        {
            return DakhlaI18n.Current switch
            {
                AppLanguage.Ar => "يرجى إدخال اسم مستعار من حرفين على الأقل.",
                AppLanguage.En => "Please enter a nickname of at least 2 characters.",
                _ => "Veuillez saisir un pseudonyme d’au moins 2 caractères."
            };
        }
        if (trimmed.Length > 24)
        {
            return DakhlaI18n.Current switch
            {
                AppLanguage.Ar => "يجب ألا يتجاوز الاسم المستعار 24 حرفاً.",
                AppLanguage.En => "Nickname must not exceed 24 characters.",
                _ => "Le pseudonyme ne doit pas dépasser 24 caractères."
            };
        }
        if (!Regex.IsMatch(trimmed, @"^[\p{L}0-9 _-]+$"))
        {
            return DakhlaI18n.Current switch
            {
                AppLanguage.Ar => "استخدم الأحرف والأرقام والمسافات والشرطات فقط.",
                AppLanguage.En => "Use only letters, numbers, spaces, hyphens, or underscores.",
                _ => "Utilisez uniquement des lettres, chiffres, espaces, tirets ou underscores."
            };
        }
        return null;
    }

    public static List<PedagogicalStage> GetRecommendedStages(VisitorProfile? profile)
    {
        if (profile == null || profile.PreferredThemes.Count == 0)
        {
            return DakhlaContentCatalog.Stages.OrderBy(s => s.Order).ToList();
        }
        var prefSet = profile.PreferredThemes.ToHashSet();
        return DakhlaContentCatalog.Stages
            .OrderBy(s => prefSet.Contains(s.Theme) ? 0 : 1)
            .ThenBy(s => s.Order)
            .ToList();
    }

    public static ComputedStats ComputeStats(DakhlaProgressState state)
    {
        int totalStages = DakhlaContentCatalog.Stages.Count;
        var completedList = state.StageResults.Values.Where(r => r.Completed).ToList();
        var correctList = completedList.Where(r => r.IsCorrect).ToList();
        int completionPct = totalStages > 0 ? (int)Math.Round((double)completedList.Count / totalStages * 100.0) : 0;
        int successRatePct = completedList.Count > 0
            ? (int)Math.Round((double)correctList.Count / completedList.Count * 100.0)
            : 0;

        int stageXp = completedList.Sum(r => r.ScoreEarned);

        var completedThemes = completedList
            .Select(res => DakhlaContentCatalog.Stages.FirstOrDefault(s => s.Id == res.StageId)?.Theme)
            .Where(t => t.HasValue)
            .Select(t => t!.Value)
            .ToHashSet();

        bool hasProfile = state.Profile != null;
        bool hasPrefStage = state.Profile?.PreferredThemes.Any(t => completedThemes.Contains(t)) ?? false;
        bool hasPrecision = completedList.Count >= 2 && successRatePct >= 75;
        bool hasMaster = completedList.Count == totalStages;

        var missionStatus = new Dictionary<string, bool>
        {
            ["mission-profil"] = hasProfile,
            ["mission-prefere"] = hasPrefStage,
            ["mission-precision"] = hasPrecision,
            ["mission-passeport"] = hasMaster
        };

        int missionXp = DakhlaContentCatalog.WelcomeMissions
            .Where(m => missionStatus.GetValueOrDefault(m.Id))
            .Sum(m => m.XpBonus);

        var unlocked = new HashSet<string>();
        if (hasProfile) unlocked.Add("DKL-PRF-00");
        foreach (var res in completedList)
        {
            var st = DakhlaContentCatalog.Stages.FirstOrDefault(s => s.Id == res.StageId);
            if (st != null) unlocked.Add(st.BadgeCode);
        }
        if (hasPrefStage) unlocked.Add("DKL-PRE-05");
        if (hasPrecision) unlocked.Add("DKL-ACC-06");
        if (hasMaster) unlocked.Add("DKL-P01-MASTER");
        if (state.GameReward?.Completed == true) unlocked.Add("DKL-EXP-09");
        if (state.InstrumentMastered) unlocked.Add("DKL-MUS-10");
        if (state.ChronoCompleted) unlocked.Add("DKL-CHR-11");
        if (state.PurchasedSoukIds.Count >= 2) unlocked.Add("DKL-SOU-12");

        int gameXp = state.GameReward?.Completed == true ? state.GameReward.BestScoreXp : 0;
        int instrumentXp = state.InstrumentMastered ? 120 : 0;
        int chronoXp = (state.ChronoCompleted ? 100 : 0) + Math.Min(state.ChronoBestScore, 150);
        int soukBadgeXp = state.PurchasedSoukIds.Count >= 2 ? 100 : 0;
        int checkInXp = (state.PlaceCheckIns ?? new()).Sum(c => c.XpEarned);
        int totalXp = stageXp + missionXp + gameXp + instrumentXp + chronoXp + soukBadgeXp + checkInXp;

        int spentSoukXp = state.PurchasedSoukIds
            .Select(id => DakhlaContentCatalog.SoukItems.FirstOrDefault(x => x.Id == id)?.CostXp ?? 0)
            .Sum();
        int availableSoukXp = Math.Max(0, totalXp - spentSoukXp);

        return new ComputedStats
        {
            TotalStages = totalStages,
            CompletedCount = completedList.Count,
            CorrectCount = correctList.Count,
            CompletionPct = completionPct,
            SuccessRatePct = successRatePct,
            TotalXp = totalXp,
            SpentSoukXp = spentSoukXp,
            AvailableSoukXp = availableSoukXp,
            MissionStatus = missionStatus,
            CompletedMissionCount = missionStatus.Values.Count(v => v),
            MasterBadgeUnlocked = hasMaster,
            UnlockedBadgeCodes = unlocked,
            TotalBadgesCount = DakhlaContentCatalog.Badges.Count
        };
    }

    public static List<LeaderboardEntry> BuildRankedLeaderboard(DakhlaProgressState state, string sortBy = "xp")
    {
        var stats = ComputeStats(state);
        var entries = new Dictionary<string, LeaderboardEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (var sim in DakhlaContentCatalog.SimulatedLeaderboard)
        {
            entries[sim.Id] = new LeaderboardEntry
            {
                Id = sim.Id,
                Pseudonyme = sim.Pseudonyme,
                OriginCity = sim.OriginCity,
                PreferredThemeLabel = sim.PreferredThemeLabel,
                TotalXp = sim.TotalXp,
                BadgesCount = sim.BadgesCount,
                SuccessRatePct = sim.SuccessRatePct,
                CompletedStages = sim.CompletedStages,
                IsSimulated = true
            };
        }

        foreach (var saved in state.LocalLeaderboard)
        {
            if (state.Profile != null &&
                string.Equals(saved.Pseudonyme, state.Profile.Pseudonyme, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            entries[saved.Id] = saved;
        }

        if (state.Profile != null)
        {
            string themeLabel = state.Profile.PreferredThemes.Count > 0
                ? DakhlaI18n.ThemeLabel(state.Profile.PreferredThemes[0])
                : DakhlaI18n.Current switch
                {
                    AppLanguage.Ar => "استكشاف",
                    AppLanguage.En => "Discovery",
                    _ => "Découverte"
                };

            entries["current-user"] = new LeaderboardEntry
            {
                Id = "current-user",
                Pseudonyme = state.Profile.Pseudonyme,
                OriginCity = string.IsNullOrWhiteSpace(state.Profile.OriginCity) ? DakhlaI18n.T("sidebar.visitor") : state.Profile.OriginCity,
                PreferredThemeLabel = themeLabel,
                TotalXp = stats.TotalXp,
                BadgesCount = stats.UnlockedBadgeCodes.Count,
                SuccessRatePct = stats.SuccessRatePct,
                CompletedStages = stats.CompletedCount,
                IsSimulated = false,
                IsCurrentUser = true,
                Avatar = state.Profile.Avatar.Clone()
            };
        }

        return sortBy switch
        {
            "accuracy" => entries.Values.OrderByDescending(e => e.SuccessRatePct).ThenByDescending(e => e.TotalXp).ToList(),
            "badges" => entries.Values.OrderByDescending(e => e.BadgesCount).ThenByDescending(e => e.TotalXp).ToList(),
            _ => entries.Values.OrderByDescending(e => e.TotalXp).ThenByDescending(e => e.BadgesCount).ToList()
        };
    }

    public static void SaveMyScoreToLeaderboard(DakhlaProgressState state)
    {
        if (state.Profile == null) return;
        var stats = ComputeStats(state);
        string themeLabel = state.Profile.PreferredThemes.Count > 0
            ? DakhlaContentCatalog.ThemeMeta[state.Profile.PreferredThemes[0]].ShortLabel
            : "Découverte";

        state.LocalLeaderboard.RemoveAll(e =>
            string.Equals(e.Pseudonyme, state.Profile.Pseudonyme, StringComparison.OrdinalIgnoreCase));

        state.LocalLeaderboard.Add(new LeaderboardEntry
        {
            Id = $"local-{state.Profile.Pseudonyme.ToLowerInvariant().Replace(' ', '-')}",
            Pseudonyme = state.Profile.Pseudonyme,
            OriginCity = string.IsNullOrWhiteSpace(state.Profile.OriginCity) ? "Visiteur local" : state.Profile.OriginCity,
            PreferredThemeLabel = themeLabel,
            TotalXp = stats.TotalXp,
            BadgesCount = stats.UnlockedBadgeCodes.Count,
            SuccessRatePct = stats.SuccessRatePct,
            CompletedStages = stats.CompletedCount,
            IsSimulated = false,
            IsCurrentUser = false
        });
    }

    public static string DefaultSavePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "DakhlaQuest_Progression.json"
        );

    public static void SaveProgress(DakhlaProgressState state, string filePath)
    {
        state.SavedAt = DateTime.UtcNow.ToString("O");
        state.UnlockedBadges = ComputeStats(state).UnlockedBadgeCodes.OrderBy(x => x).ToList();
        string json = JsonSerializer.Serialize(state, JsonOptions);
        File.WriteAllText(filePath, json, Encoding.UTF8);
    }

    public static DakhlaProgressState LoadProgress(string filePath)
    {
        string raw = File.ReadAllText(filePath, Encoding.UTF8);
        var loaded = JsonSerializer.Deserialize<DakhlaProgressState>(raw, JsonOptions)
                     ?? throw new InvalidDataException("Fichier JSON DakhlaQuest invalide.");
        loaded.StageResults ??= new();
        loaded.UnlockedBadges ??= new();
        loaded.LearnedWordIds ??= new();
        loaded.PurchasedSoukIds ??= new();
        loaded.PlaceCheckIns ??= new();
        loaded.LocalLeaderboard ??= new();
        if (string.IsNullOrWhiteSpace(loaded.ActiveStageId))
        {
            loaded.ActiveStageId = "stage-lagune";
        }
        return loaded;
    }

    public static string FormatItineraryText(int daysCount, TravelStyle style, VisitorProfile? profile)
    {
        var days = DakhlaContentCatalog.GenerateItinerary(daysCount, style);
        var sb = new StringBuilder();
        sb.AppendLine($"{DakhlaI18n.T("plan.title").ToUpperInvariant()} ({daysCount})");
        sb.AppendLine($"{DakhlaI18n.T("plan.style")} {DakhlaI18n.StyleLabel(style)}");
        if (profile != null)
        {
            sb.AppendLine($"{profile.Pseudonyme} ({profile.OriginCity})");
        }
        sb.AppendLine("====================================================");
        sb.AppendLine();

        foreach (var day in days)
        {
            sb.AppendLine($"{DakhlaI18n.T("plan.day_hdr", day.DayNumber)} — {DakhlaI18n.LocalizeDayTitle(day)}");
            sb.AppendLine($"{day.HassaniPhrase} ({DakhlaI18n.LocalizeDayMeaning(day)})");
            sb.AppendLine();
            foreach (var slot in day.Slots)
            {
                sb.AppendLine($"  [{DakhlaI18n.LocalizeSlotMoment(slot.Moment)}] {slot.Place}");
                sb.AppendLine($"  • {slot.Activity}");
                sb.AppendLine($"  • {DakhlaI18n.T("plan.tip_prefix", slot.Tip)}");
                sb.AppendLine();
            }
            sb.AppendLine("----------------------------------------------------");
        }

        return sb.ToString();
    }
}
