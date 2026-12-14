using Ironmanclasslib.Models;

namespace Ironmanclasslib.Interfaces;

public interface IReviewService
{
    List<Review> GetByCoachId(int coachId);
    bool CanSubmitReview(string aspNetUserId);
    Review? GetByAthleteAndCoach(string aspNetUserId, int coachId);
    ReviewSubmissionResult Submit(string aspNetUserId, int coachId, int rating, string title, string text);
}

public enum ReviewSubmissionResult
{
    Submitted,
    AthleteNotEligible,
    CoachNotFound,
    AlreadyReviewed,
    InvalidData
}
