using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;

namespace Ironmanclasslib.Services;

// Servicen får repositoryet ind, så den kan hente og gemme data
public class CoachProfileService(CoachProfileRepository repository)
{
<<<<<<< HEAD
=======

    // Find en profil ud fra profilens id (bruges på profilsiden)
    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return repository.GetByCoachProfileId(coachProfileId);
    }


    // Find den profil, der hører til en bestemt bruger (eller null, hvis der ikke er nogen)
    public CoachProfile? GetByUserId(string userId)
    {
        return repository.GetByUserId(userId);
    }
>>>>>>> 507e0f5 (idek)

}