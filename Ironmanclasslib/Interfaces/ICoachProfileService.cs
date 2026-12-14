using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface ICoachProfileService 
{
    public List<CoachProfile> FilterProfiles(
        string? search,
        string? location,
        string? category,
        string? priceSort);

}
