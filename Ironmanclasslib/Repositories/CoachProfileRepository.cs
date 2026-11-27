using Ironmanclasslib.Data;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class CoachProfileRepository(IronmanDbContext context)
{
    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return context.CoachProfiles.FirstOrDefault(profile => profile.CoachProfileId == coachProfileId);
    }
}
