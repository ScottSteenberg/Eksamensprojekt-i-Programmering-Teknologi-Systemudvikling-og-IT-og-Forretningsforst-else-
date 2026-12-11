namespace Ironmanclasslib.Models;

public static class OfferDurations
{
    public const string Hour = "Hour";
    public const string Day = "Day";
    public const string Week = "Week";
    public const string Month = "Month";

    public static IReadOnlyList<string> All { get; } =
    [
        Hour,
        Day,
        Week,
        Month
    ];

    public static bool IsValid(string? duration)
    {
        return duration is not null && All.Contains(duration, StringComparer.Ordinal);
    }
}
