using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface IOfferRepository
{
    List<Offer> GetByCoachId(int coachId);
    Offer? GetById(int offerId);
    void Create(Offer offer);
    void Update(Offer offer);
    void Delete(Offer offer);
}
