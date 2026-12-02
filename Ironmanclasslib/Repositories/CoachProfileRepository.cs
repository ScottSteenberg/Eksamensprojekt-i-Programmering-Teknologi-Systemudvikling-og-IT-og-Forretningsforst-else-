using Ironmanclasslib.Data;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class CoachProfileRepository(IronmanDbContext context) : ICoachProfileRepository
{
    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return context.CoachProfiles
            .Include(profile => profile.Coach)
            .FirstOrDefault(profile => profile.CoachProfileId == coachProfileId);
    }

    public List<CoachProfile> GetAll()
    {
        return context.CoachProfiles.ToList();
    }

    public void Create(CoachProfile coachProfile)
    {
        context.CoachProfiles.Add(coachProfile);
        context.SaveChanges();
    }

    public void Update(CoachProfile coachProfile)
    {
        context.CoachProfiles.Update(coachProfile);
        context.SaveChanges();
    }

    public void Delete(int coachProfileId)
    {
        var coachProfile = context.CoachProfiles.FirstOrDefault(profile => profile.CoachProfileId == coachProfileId);
        if (coachProfile != null)
        {
            context.CoachProfiles.Remove(coachProfile);
            context.SaveChanges();
        }
    }

    public CoachProfile? GetByUserId(string userId)
    {
        return context.CoachProfiles
            .Include(profile => profile.Coach)
            .FirstOrDefault(profile => profile.Coach.UserId == userId);
    }


}
