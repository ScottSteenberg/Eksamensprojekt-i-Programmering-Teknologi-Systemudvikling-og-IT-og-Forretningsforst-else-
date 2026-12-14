using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface IReviewRepository
{
    List<Review> GetByCoachId(int coachId);
    Review? GetByAthleteAndCoach(int athleteId, int coachId);
    void Create(Review review);
}
