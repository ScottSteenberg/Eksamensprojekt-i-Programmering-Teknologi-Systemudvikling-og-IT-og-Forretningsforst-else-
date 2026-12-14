namespace Ironmanclasslib.Models;

public static class OfferCategories
{
    public const string Swimming = "Swimming";
    public const string Cycling = "Cycling";
    public const string Running = "Running";
    public const string Triathlon = "Triathlon";
    public const string Ironman = "Ironman";
    public const string StrengthTraining = "StrengthTraining";
    public const string Other = "Other";

    public static IReadOnlyList<string> All { get; } =
    [
        Swimming,
        Cycling,
        Running,
        Triathlon,
        Ironman,
        StrengthTraining,
        Other
    ];

    public static bool IsValid(string? category)
    {
        return category is not null && All.Contains(category, StringComparer.Ordinal);
    }

    public static string NormalizeExisting(string? category)
    {
        if (IsValid(category))
        {
            return category!;
        }

        return category switch
        {
            "Swim technique" => Swimming,
            "Cycling coaching" => Cycling,
            "Ironman coaching" => Ironman,
            "Race preparation" => Triathlon,
            _ => Other
        };
    }
}
