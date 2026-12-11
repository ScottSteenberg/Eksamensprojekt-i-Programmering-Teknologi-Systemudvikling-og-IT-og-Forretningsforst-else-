using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;

namespace Ironmanclasslib.Services;

public class OfferService(ICoachRepository coachRepository, IOfferRepository offerRepository) : IOfferService
{
    public List<Offer> GetByCoachId(int coachId)
    {
        return offerRepository.GetByCoachId(coachId);
    }

    public Offer? GetForCoach(string aspNetUserId, int offerId)
    {
        Coach? coach = coachRepository.GetByAspNetUserId(aspNetUserId);
        Offer? offer = offerRepository.GetById(offerId);

        return coach is not null && offer?.CoachId == coach.Id ? offer : null;
    }

    public bool Create(string aspNetUserId, string type, int price, string duration, string info)
    {
        if (string.IsNullOrWhiteSpace(type) || !OfferCategories.IsValid(type.Trim()) || price < 0 ||
            string.IsNullOrWhiteSpace(duration) || !OfferDurations.IsValid(duration.Trim()) ||
            string.IsNullOrWhiteSpace(info))
        {
            return false;
        }

        Coach? coach = coachRepository.GetByAspNetUserId(aspNetUserId);
        if (coach is null)
        {
            return false;
        }

        offerRepository.Create(new Offer
        {
            CoachId = coach.Id,
            Type = type.Trim(),
            Price = price,
            Duration = duration.Trim(),
            Info = info.Trim()
        });

        return true;
    }

    public bool Update(string aspNetUserId, int offerId, string type, int price, string duration, string info)
    {
        if (string.IsNullOrWhiteSpace(type) || !OfferCategories.IsValid(type.Trim()) || price < 0 ||
            string.IsNullOrWhiteSpace(duration) || !OfferDurations.IsValid(duration.Trim()) ||
            string.IsNullOrWhiteSpace(info))
        {
            return false;
        }

        Offer? offer = GetForCoach(aspNetUserId, offerId);
        if (offer is null)
        {
            return false;
        }

        offer.Type = type.Trim();
        offer.Price = price;
        offer.Duration = duration.Trim();
        offer.Info = info.Trim();
        offerRepository.Update(offer);
        return true;
    }

    public bool Delete(string aspNetUserId, int offerId)
    {
        Offer? offer = GetForCoach(aspNetUserId, offerId);
        if (offer is null)
        {
            return false;
        }

        offerRepository.Delete(offer);
        return true;
    }
}
