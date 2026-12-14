using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;

namespace Ironmanclasslib.Services;

// Servicen får repositoryet ind, så den kan hente og gemme data
public class CoachProfileService(ICoachProfileRepository repository) : ICoachProfileService
{
    public List<CoachProfile> FilterProfiles(
        string? search,
        string? location,
        string? category,
        string? priceSort)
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
            .Where(profile => profile.Coach.LocationArea is string locationArea &&
                locationArea.Contains(location, StringComparison.OrdinalIgnoreCase))
            .ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            profiles = profiles
                .Where(profile => profile.Coach.Offers.Any(offer =>
                    string.Equals(
                        OfferCategories.NormalizeExisting(offer.Type),
                        category,
                        StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        if (priceSort is CoachProfileSortOptions.PriceAscending or CoachProfileSortOptions.PriceDescending)
        {
            var profilesWithPrices = profiles.Select(profile =>
            {
                IEnumerable<Offer> applicableOffers = profile.Coach.Offers;
                if (!string.IsNullOrWhiteSpace(category))
                {
                    applicableOffers = applicableOffers.Where(offer =>
                        string.Equals(
                            OfferCategories.NormalizeExisting(offer.Type),
                            category,
                            StringComparison.OrdinalIgnoreCase));
                }

                decimal? realPrice = applicableOffers
                    .Select(OfferPricing.CalculateRealPrice)
                    .Min();

                return (Profile: profile, RealPrice: realPrice);
            });

            profiles = priceSort == CoachProfileSortOptions.PriceAscending
                ? profilesWithPrices
                    .OrderBy(item => item.RealPrice.HasValue ? 0 : 1)
                    .ThenBy(item => item.RealPrice)
                    .Select(item => item.Profile)
                    .ToList()
                : profilesWithPrices
                    .OrderBy(item => item.RealPrice.HasValue ? 0 : 1)
                    .ThenByDescending(item => item.RealPrice)
                    .Select(item => item.Profile)
                    .ToList();
        }

        return profiles;

    }

}