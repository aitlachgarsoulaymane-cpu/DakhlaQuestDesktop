using System.Text.Json.Serialization;

namespace DakhlaQuest.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InterestTheme
{
    Lagune,
    Biodiversite,
    Patrimoine,
    Littoral
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TravelStyle
{
    Sportif,
    Naturaliste,
    Culturel,
    Equilibre
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ActivityKind
{
    ScenarioQuiz,
    EcologicalMatching,
    OrderSequence,
    EcoDecision
}

public enum SoundscapeMode
{
    Azawan,
    Tidinit,
    Waves
}

public enum VideoAtmosphere
{
    TeaSteam,
    DuneWind,
    KitesWater,
    FlamingosMist
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AppLanguage
{
    Fr,
    Ar,
    En
}

public sealed class SahrawiAvatarConfig
{
    public string OutfitStyle { get; set; } = "deraa";       // deraa | melhfa
    public string FabricColor { get; set; } = "indigo";      // indigo | sable | turquoise | bordeaux
    public string Headwear { get; set; } = "cheche";         // cheche | couronne | none
    public string Accessory { get; set; } = "theiere";       // theiere | tidinit | kitesurf | boussole
    public string SkinTone { get; set; } = "warm";           // light | medium | warm | deep
    public string BackgroundTone { get; set; } = "lagune";   // lagune | dune | nuit

    public SahrawiAvatarConfig Clone() => new()
    {
        OutfitStyle = OutfitStyle,
        FabricColor = FabricColor,
        Headwear = Headwear,
        Accessory = Accessory,
        SkinTone = SkinTone,
        BackgroundTone = BackgroundTone
    };
}

public sealed class VisitorProfile
{
    public string Id { get; set; } = string.Empty;
    public string Pseudonyme { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public List<InterestTheme> PreferredThemes { get; set; } = new();
    public TravelStyle TravelStyle { get; set; } = TravelStyle.Equilibre;
    public SahrawiAvatarConfig Avatar { get; set; } = new();
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("O");
    public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("O");
}

public sealed class KeyFact
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}

public sealed class QuizOption
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public bool IsCorrect { get; init; }
    public string Explanation { get; init; } = string.Empty;
}

public sealed class MatchingPair
{
    public string Id { get; init; } = string.Empty;
    public string LeftItem { get; init; } = string.Empty;
    public string RightItem { get; init; } = string.Empty;
    public string Explanation { get; init; } = string.Empty;
}

public sealed class SequenceStep
{
    public string Id { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
    public int CorrectPosition { get; init; }
}

public sealed class StageActivity
{
    public ActivityKind Kind { get; init; }
    public string Prompt { get; init; } = string.Empty;
    public string Hint { get; init; } = string.Empty;
    public List<QuizOption> Options { get; init; } = new();
    public List<MatchingPair> MatchingPairs { get; init; } = new();
    public List<SequenceStep> SequenceSteps { get; init; } = new();
    public string SequenceExplanation { get; init; } = string.Empty;
}

public sealed class MapCoordinate
{
    public float XPercent { get; init; }
    public float YPercent { get; init; }
    public string ZoneLabel { get; init; } = string.Empty;
    public string Gps { get; init; } = string.Empty;
}

public sealed class PedagogicalStage
{
    public string Id { get; init; } = string.Empty;
    public int Order { get; init; }
    public InterestTheme Theme { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public MapCoordinate MapPoint { get; init; } = new();
    public string Summary { get; init; } = string.Empty;
    public string EditorialText { get; init; } = string.Empty;
    public List<KeyFact> KeyFacts { get; init; } = new();
    public string LearnedTakeaway { get; init; } = string.Empty;
    public List<string> Sources { get; init; } = new();
    public StageActivity Activity { get; init; } = new();
    public int XpReward { get; init; }
    public string BadgeTitle { get; init; } = string.Empty;
    public string BadgeCode { get; init; } = string.Empty;
}

public sealed class StageResult
{
    public string StageId { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public bool IsCorrect { get; set; }
    public int Attempts { get; set; }
    public int ScoreEarned { get; set; }
    public string AnsweredAt { get; set; } = string.Empty;
    public string SummaryNote { get; set; } = string.Empty;
}

public sealed class PlaceCheckInRecord
{
    public string PlaceId { get; set; } = string.Empty;
    public string PlaceName { get; set; } = string.Empty;
    public string CategoryLabel { get; set; } = string.Empty;
    public int XpEarned { get; set; }
    public string CheckedInAt { get; set; } = string.Empty;
    public string StampCode { get; set; } = string.Empty;
}

public sealed class GameRewardRecord
{
    public bool Completed { get; set; }
    public int BestScoreXp { get; set; }
    public int PearlsCollected { get; set; }
    public int? BestTimeSeconds { get; set; }
    public List<string> UnlockedRewards { get; set; } = new();
    public string? CompletedAt { get; set; }
}

public sealed class BadgeDefinition
{
    public string Code { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Tier { get; init; } = "Standard";
    public string Description { get; init; } = string.Empty;
    public string UnlockRule { get; init; } = string.Empty;
    public int BonusXp { get; init; }
}

public sealed class WelcomeMission
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int XpBonus { get; init; }
    public string TargetLabel { get; init; } = string.Empty;
}

public sealed class LeaderboardEntry
{
    public string Id { get; set; } = string.Empty;
    public string Pseudonyme { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string PreferredThemeLabel { get; set; } = string.Empty;
    public int TotalXp { get; set; }
    public int BadgesCount { get; set; }
    public int SuccessRatePct { get; set; }
    public int CompletedStages { get; set; }
    public bool IsSimulated { get; set; }
    public bool IsCurrentUser { get; set; }
    public SahrawiAvatarConfig? Avatar { get; set; }
}

public sealed class HassaniWord
{
    public string Id { get; init; } = string.Empty;
    public string Word { get; init; } = string.Empty;
    public string Arabic { get; init; } = string.Empty;
    public string Phonetic { get; init; } = string.Empty;
    public string French { get; init; } = string.Empty;
    public string English { get; init; } = string.Empty;
    public string ArabicMeaning { get; init; } = string.Empty;
    public string SpokenArabic { get; init; } = string.Empty;
    public string SpokenPhonetic { get; init; } = string.Empty;
    public string ContextTip { get; init; } = string.Empty;
    public string ContextTipEn { get; init; } = string.Empty;
    public string ContextTipAr { get; init; } = string.Empty;
    public string? LinkedStageId { get; init; }
}

public sealed class ChronoQuizQuestion
{
    public string Id { get; init; } = string.Empty;
    public string Statement { get; init; } = string.Empty;
    public bool IsTrue { get; init; }
    public string Explanation { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
}

public sealed class SoukItem
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string HassaniSubtitle { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int CostXp { get; init; }
    public string Description { get; init; } = string.Empty;
    public string VisualType { get; init; } = string.Empty;
}

public sealed class TouristRewardOffer
{
    public string Id { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Partner { get; init; } = string.Empty;
    public string Benefit { get; init; } = string.Empty;
}

public sealed class VideoScene
{
    public string Id { get; init; } = string.Empty;
    public string VisualKey { get; init; } = string.Empty;
    public string CaptionTitle { get; init; } = string.Empty;
    public string Narration { get; init; } = string.Empty;
    public string HassaniCue { get; init; } = string.Empty;
    public string HassaniMeaning { get; init; } = string.Empty;
    public float DurationSec { get; init; }
    public float ZoomFrom { get; init; } = 1.0f;
    public float ZoomTo { get; init; } = 1.12f;
    public float PanXFrom { get; init; }
    public float PanXTo { get; init; }
    public float PanYFrom { get; init; }
    public float PanYTo { get; init; }
}

public sealed class DakhlaDocumentaryVideo
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string DurationLabel { get; init; } = string.Empty;
    public float TotalDurationSec { get; init; }
    public VideoAtmosphere Atmosphere { get; init; }
    public string Description { get; init; } = string.Empty;
    public string MusicalNote { get; init; } = string.Empty;
    public SoundscapeMode RecommendedSound { get; init; } = SoundscapeMode.Azawan;
    public List<VideoScene> Scenes { get; init; } = new();
}

public sealed class TripSlot
{
    public string Moment { get; init; } = string.Empty;
    public string Place { get; init; } = string.Empty;
    public string Activity { get; init; } = string.Empty;
    public string Tip { get; init; } = string.Empty;
}

public sealed class TripDayPlan
{
    public int DayNumber { get; init; }
    public string Title { get; init; } = string.Empty;
    public string HassaniPhrase { get; init; } = string.Empty;
    public string HassaniMeaning { get; init; } = string.Empty;
    public List<TripSlot> Slots { get; init; } = new();
}

public sealed class TidinitNote
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string HassaniName { get; init; } = string.Empty;
    public string KeyHint { get; init; } = string.Empty;
    public double FreqHz { get; init; }
    public int StringIndex { get; init; }
}

public sealed class MusicalChallenge
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public List<string> Steps { get; init; } = new();
}

public sealed class DakhlaProgressState
{
    public int SchemaVersion { get; set; } = 1;
    public AppLanguage Language { get; set; } = AppLanguage.Fr;
    public VisitorProfile? Profile { get; set; }
    public Dictionary<string, StageResult> StageResults { get; set; } = new();
    public List<string> UnlockedBadges { get; set; } = new();
    public string ActiveStageId { get; set; } = "stage-lagune";
    public GameRewardRecord? GameReward { get; set; }
    public List<string> LearnedWordIds { get; set; } = new();
    public bool InstrumentMastered { get; set; }
    public int ChronoBestScore { get; set; }
    public int ChronoBestStreak { get; set; }
    public bool ChronoCompleted { get; set; }
    public List<string> PurchasedSoukIds { get; set; } = new();
    public List<PlaceCheckInRecord> PlaceCheckIns { get; set; } = new();
    public List<LeaderboardEntry> LocalLeaderboard { get; set; } = new();
    public string SavedAt { get; set; } = DateTime.UtcNow.ToString("O");
}

public sealed class ComputedStats
{
    public int TotalStages { get; init; }
    public int CompletedCount { get; init; }
    public int CorrectCount { get; init; }
    public int CompletionPct { get; init; }
    public int SuccessRatePct { get; init; }
    public int TotalXp { get; init; }
    public int SpentSoukXp { get; init; }
    public int AvailableSoukXp { get; init; }
    public Dictionary<string, bool> MissionStatus { get; init; } = new();
    public int CompletedMissionCount { get; init; }
    public bool MasterBadgeUnlocked { get; init; }
    public HashSet<string> UnlockedBadgeCodes { get; init; } = new();
    public int TotalBadgesCount { get; init; }
}
