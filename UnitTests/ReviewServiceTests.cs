using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Ironmanclasslib.Services;

namespace UnitTests;

public class ReviewServiceTests
{
    private const string AthleteUserId = "athlete-user";

    [Fact]
    public void CanSubmitReview_RequiresAthleteName()
    {
        var athletes = new FakeAthleteRepository();
        athletes.Athletes.Add(new Athlete { Id = 3, AspNetUserId = AthleteUserId, Name = "  " });
        var coaches = new FakeCoachRepository();
        var reviews = new FakeReviewRepository();
        var service = new ReviewService(reviews, athletes, coaches);

        Assert.False(service.CanSubmitReview(AthleteUserId));
        Assert.Equal(
            ReviewSubmissionResult.AthleteNotEligible,
            service.Submit(AthleteUserId, coachId: 8, 5, "Good", "Helpful."));
        Assert.Empty(reviews.Reviews);
    }

    [Fact]
    public void CanSubmitReview_RejectsUserAlsoRegisteredAsCoach()
    {
        var athletes = new FakeAthleteRepository();
        athletes.Athletes.Add(new Athlete { Id = 3, AspNetUserId = AthleteUserId, Name = "Avery Smith" });
        var coaches = new FakeCoachRepository();
        coaches.Coaches.Add(new Coach { Id = 8, AspNetUserId = AthleteUserId });
        var service = new ReviewService(new FakeReviewRepository(), athletes, coaches);

        Assert.False(service.CanSubmitReview(AthleteUserId));
        Assert.Equal(
            ReviewSubmissionResult.AthleteNotEligible,
            service.Submit(AthleteUserId, coachId: 9, 5, "Good", "Helpful."));
    }

    [Fact]
    public void Submit_UsesAthleteProfileIdAndPreventsDuplicateCoachReview()
    {
        var athletes = new FakeAthleteRepository();
        athletes.Athletes.Add(new Athlete { Id = 3, AspNetUserId = AthleteUserId, Name = "Avery Smith" });
        var coaches = new FakeCoachRepository();
        coaches.Coaches.Add(new Coach { Id = 8, AspNetUserId = "coach-user" });
        var reviews = new FakeReviewRepository();
        var service = new ReviewService(reviews, athletes, coaches);

        ReviewSubmissionResult result = service.Submit(AthleteUserId, 8, 5, "  Great coach  ", "  Helpful plan.  ");

        Assert.Equal(ReviewSubmissionResult.Submitted, result);
        var review = Assert.Single(reviews.Reviews);
        Assert.Equal(3, review.AthleteId);
        Assert.Equal(8, review.CoachId);
        Assert.Equal("Great coach", review.ReviewTitle);
        Assert.Equal("Helpful plan.", review.ReviewText);
        Assert.Equal(ReviewSubmissionResult.AlreadyReviewed,
            service.Submit(AthleteUserId, 8, 4, "Another review", "Second review."));
        Assert.Equal(1, reviews.CreateCallCount);
    }
}
