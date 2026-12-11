using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface IAthleteService
{
    bool IsAthleteAccount(string aspNetUserId);
    HashSet<int> GetSavedCoachIds(string aspNetUserId);
    List<CoachProfile> GetSavedCoachProfiles(string aspNetUserId);
    bool SetCoachSaved(string aspNetUserId, int coachId, bool isSaved);
}
