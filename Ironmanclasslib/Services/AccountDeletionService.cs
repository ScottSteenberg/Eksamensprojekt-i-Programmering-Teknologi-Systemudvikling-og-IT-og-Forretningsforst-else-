using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Services;

// Coach og Athlete har en foreign key til AspNetUsers, og andre tabeller peger på Coach/Athlete.
// Derfor skal de rækker slettes først, før selve login-brugeren kan slettes.
public class AccountDeletionService(IronmanDBContext context) : IAccountDeletionService
{
    public void DeleteProfileData(string aspNetUserId)
    {
        Coach? coach = context.Coaches
            .Include(currentCoach => currentCoach.CoachProfiles)
            .Include(currentCoach => currentCoach.Offers)
            .Include(currentCoach => currentCoach.Reviews)
            .Include(currentCoach => currentCoach.Athletes)
            .FirstOrDefault(currentCoach => currentCoach.AspNetUserId == aspNetUserId);

        if (coach is not null)
        {
            // Fjerner rækkerne i SavedCoaches, hvor atleter har gemt denne coach
            coach.Athletes.Clear();
            context.CoachProfiles.RemoveRange(coach.CoachProfiles);
            context.Offers.RemoveRange(coach.Offers);
            context.Reviews.RemoveRange(coach.Reviews);
            context.Coaches.Remove(coach);
        }

        Athlete? athlete = context.Athletes
            .Include(currentAthlete => currentAthlete.Reviews)
            .Include(currentAthlete => currentAthlete.Coaches)
            .FirstOrDefault(currentAthlete => currentAthlete.AspNetUserId == aspNetUserId);

        if (athlete is not null)
        {
            // Fjerner rækkerne i SavedCoaches for denne atlet
            athlete.Coaches.Clear();
            context.Reviews.RemoveRange(athlete.Reviews);
            context.Athletes.Remove(athlete);
        }

        // Én SaveChanges kører alle sletningerne i samme transaktion
        context.SaveChanges();
    }
}
