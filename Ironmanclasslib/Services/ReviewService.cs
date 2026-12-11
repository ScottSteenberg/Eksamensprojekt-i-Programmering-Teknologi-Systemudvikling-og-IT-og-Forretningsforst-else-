using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;

namespace Ironmanclasslib.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    IAthleteRepository athleteRepository,
    ICoachRepository coachRepository) : IReviewService
{
    public List<Review> GetByCoachId(int coachId)
    {
        return reviewRepository.GetByCoachId(coachId);
    }

    public bool CanSubmitReview(string aspNetUserId)
    {
        return GetEligibleAthlete(aspNetUserId) is not null;
    }

    public Review? GetByAthleteAndCoach(string aspNetUserId, int coachId)
    {
        Athlete? athlete = GetEligibleAthlete(aspNetUserId);
        return athlete is null ? null : reviewRepository.GetByAthleteAndCoach(athlete.Id, coachId);
    }

    public ReviewSubmissionResult Submit(string aspNetUserId, int coachId, int rating, string title, string text)
    {
        Athlete? athlete = GetEligibleAthlete(aspNetUserId);
        if (athlete is null)
        {
            return ReviewSubmissionResult.AthleteNotEligible;
        }

        if (coachRepository.GetById(coachId) is null)
        {
            return ReviewSubmissionResult.CoachNotFound;
        }

        if (rating is < 1 or > 5 ||
            string.IsNullOrWhiteSpace(title) ||
            title.Trim().Length > 50 ||
            string.IsNullOrWhiteSpace(text))
        {
            return ReviewSubmissionResult.InvalidData;
        }

        if (reviewRepository.GetByAthleteAndCoach(athlete.Id, coachId) is not null)
        {
            return ReviewSubmissionResult.AlreadyReviewed;
        }

        reviewRepository.Create(new Review
        {
            AthleteId = athlete.Id,
            CoachId = coachId,
            Rating = rating,
            ReviewTitle = title.Trim(),
            ReviewText = text.Trim()
        });

        return ReviewSubmissionResult.Submitted;
    }

    private Athlete? GetEligibleAthlete(string aspNetUserId)
    {
        if (coachRepository.GetByAspNetUserId(aspNetUserId) is not null)
        {
            return null;
        }

        Athlete? athlete = athleteRepository.GetByAspNetUserId(aspNetUserId);
        return string.IsNullOrWhiteSpace(athlete?.Name) ? null : athlete;
    }
}
