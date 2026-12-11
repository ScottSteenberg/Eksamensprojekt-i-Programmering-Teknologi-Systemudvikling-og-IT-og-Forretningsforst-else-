using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class CoachProfileRepository(IronmanDBContext context) : ICoachProfileRepository
{
    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return context.CoachProfiles
            .Include(profile => profile.Coach)
            .ThenInclude(coach => coach.Offers)
            .FirstOrDefault(profile => profile.Id == coachProfileId);
    }

    public CoachProfile? GetByAspNetUserId(string aspNetUserId)
    {
        return context.CoachProfiles
            .Include(profile => profile.Coach)
            .ThenInclude(coach => coach.Offers)
            .FirstOrDefault(profile => profile.Coach.AspNetUserId == aspNetUserId);
    }

    public List<CoachProfile> GetAll()
    {
        return context.CoachProfiles.Include(profile => profile.Coach)
            .ThenInclude(coach => coach.Offers)
            .ToList();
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
        var coachProfile = context.CoachProfiles.FirstOrDefault(profile => profile.Id == coachProfileId);
        if (coachProfile != null)
        {
            context.CoachProfiles.Remove(coachProfile);
            context.SaveChanges();
        }
    }

}
