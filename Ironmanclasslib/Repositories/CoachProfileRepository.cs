using Ironmanclasslib.Data;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class CoachProfileRepository
{
    private IronmanDbContext _db;

    public CoachProfileRepository(IronmanDbContext db)
    {
        _db = db;
    }

    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return _db.CoachProfiles.FirstOrDefault(profile => profile.CoachProfileId == coachProfileId);
    }
}
