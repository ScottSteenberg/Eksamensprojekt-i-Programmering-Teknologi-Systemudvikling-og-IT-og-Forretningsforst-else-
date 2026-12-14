using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;

namespace Ironmanclasslib.Repositories;

public class OfferRepository(IronmanDBContext context) : IOfferRepository
{
    public List<Offer> GetByCoachId(int coachId)
    {
        return context.Offers
            .Where(offer => offer.CoachId == coachId)
            .OrderBy(offer => offer.Id)
            .ToList();
    }

    public Offer? GetById(int offerId)
    {
        return context.Offers.FirstOrDefault(offer => offer.Id == offerId);
    }

    public void Create(Offer offer)
    {
        context.Offers.Add(offer);
        context.SaveChanges();
    }

    public void Update(Offer offer)
    {
        context.Offers.Update(offer);
        context.SaveChanges();
    }

    public void Delete(Offer offer)
    {
        context.Offers.Remove(offer);
        context.SaveChanges();
    }
}
