using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface IOfferService
{
    List<Offer> GetByCoachId(int coachId);
    Offer? GetForCoach(string aspNetUserId, int offerId);
    bool Create(string aspNetUserId, string type, int price, string duration, string info);
    bool Update(string aspNetUserId, int offerId, string type, int price, string duration, string info);
    bool Delete(string aspNetUserId, int offerId);
}
