using Ironmanclasslib.Models;
using Ironmanclasslib.Services;

namespace UnitTests;

public class OfferServiceTests
{
    private const string CoachUserId = "coach-user";

    private static OfferService CreateService(
        FakeCoachRepository coachRepository,
        FakeOfferRepository offerRepository)
    {
        return new OfferService(coachRepository, offerRepository);
    }

    [Fact]
    public void Create_AssociatesOfferWithSignedInCoachsCoachRecord()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        var service = CreateService(coachRepository, offerRepository);

        bool created = service.Create(CoachUserId, "  Swimming  ", 750, "  Week  ", "  Technique sessions  ");

        var offer = Assert.Single(offerRepository.Offers);
        Assert.True(created);
        Assert.Equal(12, offer.CoachId);
        Assert.Equal("Swimming", offer.Type);
        Assert.Equal(750, offer.Price);
        Assert.Equal("Week", offer.Duration);
        Assert.Equal("Technique sessions", offer.Info);
    }

    [Fact]
    public void Update_DoesNotAllowAnotherCoachToChangeOffer()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        coachRepository.Coaches.Add(new Coach { Id = 23, AspNetUserId = "other-coach" });
        var offerRepository = new FakeOfferRepository();
        offerRepository.Offers.Add(new Offer
        {
            Id = 4,
            CoachId = 23,
            Type = "Race plan",
            Price = 1000,
            Duration = OfferDurations.Month,
            Info = "Original description"
        });
        var service = CreateService(coachRepository, offerRepository);

        bool updated = service.Update(CoachUserId, 4, OfferCategories.Triathlon, 1, OfferDurations.Hour, "Changed description");

        Assert.False(updated);
        Assert.Equal("Race plan", offerRepository.Offers[0].Type);
        Assert.Equal("Original description", offerRepository.Offers[0].Info);
        Assert.Equal(0, offerRepository.UpdateCallCount);
    }

    [Fact]
    public void Update_SavesSelectedDuration()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        offerRepository.Offers.Add(new Offer
        {
            Id = 4,
            CoachId = 12,
            Type = OfferCategories.Swimming,
            Price = 750,
            Duration = OfferDurations.Hour,
            Info = "Technique sessions"
        });
        var service = CreateService(coachRepository, offerRepository);

        bool updated = service.Update(
            CoachUserId,
            4,
            OfferCategories.Swimming,
            1200,
            OfferDurations.Month,
            "Monthly training plan");

        Assert.True(updated);
        Assert.Equal(OfferDurations.Month, offerRepository.Offers[0].Duration);
        Assert.Equal(1, offerRepository.UpdateCallCount);
    }

    [Fact]
    public void Create_RejectsCategoryNotInSupportedList()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        var service = CreateService(coachRepository, offerRepository);

        bool created = service.Create(CoachUserId, "Personal coaching", 750, OfferDurations.Hour, "Training sessions");

        Assert.False(created);
        Assert.Empty(offerRepository.Offers);
    }

    [Fact]
    public void Delete_DoesNotAllowAnotherCoachToDeleteOffer()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        offerRepository.Offers.Add(new Offer
        {
            Id = 4,
            CoachId = 23,
            Type = "Race plan",
            Price = 1000,
            Duration = OfferDurations.Month,
            Info = "Description"
        });
        var service = CreateService(coachRepository, offerRepository);

        bool deleted = service.Delete(CoachUserId, 4);

        Assert.False(deleted);
        Assert.Empty(offerRepository.DeletedOfferIds);
        Assert.Single(offerRepository.Offers);
    }

    [Fact]
    public void Create_RejectsUnsupportedDuration()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        var service = CreateService(coachRepository, offerRepository);

        bool created = service.Create(CoachUserId, OfferCategories.Swimming, 750, "Yearly", "Training sessions");

        Assert.False(created);
        Assert.Empty(offerRepository.Offers);
    }
}
