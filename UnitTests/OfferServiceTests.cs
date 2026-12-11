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

        bool created = service.Create(CoachUserId, "  Swimming  ", 750, "  Technique sessions  ");

        var offer = Assert.Single(offerRepository.Offers);
        Assert.True(created);
        Assert.Equal(12, offer.CoachId);
        Assert.Equal("Swimming", offer.Type);
        Assert.Equal(750, offer.Price);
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
            Info = "Original description"
        });
        var service = CreateService(coachRepository, offerRepository);

        bool updated = service.Update(CoachUserId, 4, OfferCategories.Triathlon, 1, "Changed description");

        Assert.False(updated);
        Assert.Equal("Race plan", offerRepository.Offers[0].Type);
        Assert.Equal("Original description", offerRepository.Offers[0].Info);
        Assert.Equal(0, offerRepository.UpdateCallCount);
    }

    [Fact]
    public void Create_RejectsCategoryNotInSupportedList()
    {
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 12, AspNetUserId = CoachUserId });
        var offerRepository = new FakeOfferRepository();
        var service = CreateService(coachRepository, offerRepository);

        bool created = service.Create(CoachUserId, "Personal coaching", 750, "Training sessions");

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
            Info = "Description"
        });
        var service = CreateService(coachRepository, offerRepository);

        bool deleted = service.Delete(CoachUserId, 4);

        Assert.False(deleted);
        Assert.Empty(offerRepository.DeletedOfferIds);
        Assert.Single(offerRepository.Offers);
    }
}
