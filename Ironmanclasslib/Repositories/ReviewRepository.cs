using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironmanclasslib.Repositories;

public class ReviewRepository(IronmanDBContext context) : IReviewRepository
{
    public List<Review> GetByCoachId(int coachId)
    {
        return context.Reviews
            .Include(review => review.Athlete)
            .Where(review => review.CoachId == coachId)
            .OrderByDescending(review => review.CreatedAt)
            .ToList();
    }

    public Review? GetByAthleteAndCoach(int athleteId, int coachId)
    {
        return context.Reviews.FirstOrDefault(review =>
            review.AthleteId == athleteId && review.CoachId == coachId);
    }

    public void Create(Review review)
    {
        context.Reviews.Add(review);
        context.SaveChanges();
    }
}
