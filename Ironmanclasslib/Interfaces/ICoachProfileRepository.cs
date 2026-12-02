using Ironmanclasslib.Models;

namespace Ironmanclasslib;

public interface ICoachProfileRepository
{
    public void Create(CoachProfile coachProfile);
    public List<CoachProfile> GetAll();
    public void Update(CoachProfile coachProfile);
    public void Delete(int coachProfileId);
}
