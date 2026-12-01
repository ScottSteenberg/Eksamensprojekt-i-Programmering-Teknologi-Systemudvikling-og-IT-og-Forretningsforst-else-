using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;

namespace Ironmanclasslib.Services;

// Servicen får repositoryet ind, så den kan hente og gemme data
public class CoachProfileService(CoachProfileRepository repository)
{
    // Find den profil, der hører til en bestemt bruger (eller null, hvis der ikke er nogen)
    public CoachProfile? GetByUserId(string userId)
    {
        return repository.GetByUserId(userId);
    }

    // Opret en ny profil for en bruger
    public CoachProfile Create(CoachProfile profile, string userId)
    {
        // Regel 1: Har brugeren allerede en profil? Så stop her
        if (repository.GetByUserId(userId) != null)
            throw new InvalidOperationException("Brugeren har allerede en trænerprofil.");

        // Regel 2: Kobl profilen til brugeren
        profile.Coach.UserId = userId;

        // Alt er i orden, så bed repositoryet om at gemme
        repository.Create(profile);
        return profile;
    }
}