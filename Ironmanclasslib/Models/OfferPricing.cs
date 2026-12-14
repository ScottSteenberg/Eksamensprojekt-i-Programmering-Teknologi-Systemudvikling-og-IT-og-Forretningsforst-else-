namespace Ironmanclasslib.Models;

public static class OfferPricing
{
    public static decimal? CalculateRealPrice(Offer offer)
    {
        decimal hoursPerDuration = offer.Duration switch
        {
            OfferDurations.Hour => 1m,
            OfferDurations.Day => 24m,
            OfferDurations.Week => 168m,
            OfferDurations.Month => 720m,
            _ => 0m
        };

        return hoursPerDuration == 0 ? null : offer.Price / hoursPerDuration;
    }
}
