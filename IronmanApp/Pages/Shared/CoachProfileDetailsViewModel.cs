using Ironmanclasslib.Models;

namespace IronmanApp.Pages;

// Data til den fælles partial _CoachProfileDetails, som bruges af CoachProfile og DisplayCoaches
public class CoachProfileDetailsViewModel
{
    public required CoachProfile Profile { get; init; }

    // Rediger/Slet-knapperne vises kun på CoachProfile, ikke på coach-listen (DisplayCoaches)
    public required bool ShowProfileActions { get; init; }

    public bool CanEditProfile { get; init; }
}
