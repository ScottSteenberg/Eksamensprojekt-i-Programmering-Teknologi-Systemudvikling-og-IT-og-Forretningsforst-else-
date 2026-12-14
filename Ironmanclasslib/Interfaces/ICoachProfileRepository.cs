using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface ICoachProfileRepository
{
    public CoachProfile? GetByCoachProfileId(int coachProfileId);
    public CoachProfile? GetByAspNetUserId(string aspNetUserId);
    public List<CoachProfile> GetAll();
    public void Create(CoachProfile coachProfile);
    public void Update(CoachProfile coachProfile);
    public void Delete(int coachProfileId);
}
