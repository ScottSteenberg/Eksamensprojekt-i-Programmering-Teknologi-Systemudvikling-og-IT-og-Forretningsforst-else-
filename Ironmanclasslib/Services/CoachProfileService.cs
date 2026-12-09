using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;

namespace Ironmanclasslib.Services;

// Servicen får repositoryet ind, så den kan hente og gemme data
public class CoachProfileService(ICoachProfileRepository repository) : ICoachProfileService
{
    public List<CoachProfile> FilterProfiles(string? search, string? location)
    {
        var profiles = repository.GetAll();

        if (!string.IsNullOrWhiteSpace(search))
        {

            profiles = profiles
            .Where(profile => profile.Coach.Name is string coachName &&
                coachName.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
        }
        if (!string.IsNullOrWhiteSpace(location))
        {
            profiles = profiles
            .Where(profile => profile.Coach.LocationArea == location)
            .ToList();
        }
        return profiles;

    }

}