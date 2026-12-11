using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Services;

public class AthleteService(IronmanDBContext context) : IAthleteService
{
    public bool IsAthleteAccount(string aspNetUserId)
    {
        return context.Athletes.Any(athlete => athlete.AspNetUserId == aspNetUserId) &&
            !context.Coaches.Any(coach => coach.AspNetUserId == aspNetUserId);
    }

    public HashSet<int> GetSavedCoachIds(string aspNetUserId)
    {
        if (!IsAthleteAccount(aspNetUserId))
        {
            return new HashSet<int>();
        }

        return context.Athletes
            .Where(athlete => athlete.AspNetUserId == aspNetUserId)
            .SelectMany(athlete => athlete.Coaches)
            .Select(coach => coach.Id)
            .ToHashSet();
    }

    public List<CoachProfile> GetSavedCoachProfiles(string aspNetUserId)
    {
        if (!IsAthleteAccount(aspNetUserId))
        {
            return new List<CoachProfile>();
        }

        return context.CoachProfiles
            .Include(profile => profile.Coach)
            .Where(profile => profile.Coach.Athletes.Any(athlete => athlete.AspNetUserId == aspNetUserId))
            .ToList();
    }

    public bool SetCoachSaved(string aspNetUserId, int coachId, bool isSaved)
    {
        if (!IsAthleteAccount(aspNetUserId))
        {
            return false;
        }

        Athlete? athlete = context.Athletes
            .Include(currentAthlete => currentAthlete.Coaches)
            .FirstOrDefault(currentAthlete => currentAthlete.AspNetUserId == aspNetUserId);
        Coach? coach = context.Coaches.Find(coachId);
        if (athlete is null || coach is null)
        {
            return false;
        }

        bool alreadySaved = athlete.Coaches.Any(savedCoach => savedCoach.Id == coachId);
        if (isSaved && !alreadySaved)
        {
            athlete.Coaches.Add(coach);
        }
        else if (!isSaved && alreadySaved)
        {
            athlete.Coaches.Remove(athlete.Coaches.First(savedCoach => savedCoach.Id == coachId));
        }
        else
        {
            return true;
        }

        context.SaveChanges();
        return true;
    }
}
