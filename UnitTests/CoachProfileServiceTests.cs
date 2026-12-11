using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Ironmanclasslib.Services;

namespace UnitTests;

public class CoachProfileServiceTests
{
    private static ICoachProfileRepository CreateRepositoryWith(params CoachProfile[] profiles)
    {
        var repository = new FakeCoachProfileRepository();
        foreach (var profile in profiles)
        {
            repository.Profiles.Add(profile);
        }
        return repository;
    }

    private static CoachProfile CreateProfile(
        int id,
        string? coachName,
        string? locationArea,
        params Offer[] offers)
    {
        return new CoachProfile
        {
            Id = id,
            Coach = new Coach
            {
                Id = id,
                Name = coachName,
                LocationArea = locationArea,
                Offers = offers
            }
        };
    }

    [Fact]
    public void FilterProfiles_WithoutSearchOrLocation_ReturnsAllProfiles()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: null, location: null, category: null);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FilterProfiles_WithSearchMatchingCoachName_ReturnsOnlyMatchingProfiles()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "maria", location: null, category: null);

        var returnedProfile = Assert.Single(result);
        Assert.Equal(1, returnedProfile.Id);
    }

    [Fact]
    public void FilterProfiles_WithSearchIsCaseInsensitive_FindsCoachRegardlessOfCase()
    {
        var repository = CreateRepositoryWith(CreateProfile(1, "MARIA HANSEN", "København"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "hansen", location: null, category: null);

        Assert.Single(result);
    }

    [Fact]
    public void FilterProfiles_WithSearchMatchingNothing_ReturnsEmptyList()
    {
        var repository = CreateRepositoryWith(CreateProfile(1, "Maria Hansen", "København"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "findes-ikke", location: null, category: null);

        Assert.Empty(result);
    }

    [Fact]
    public void FilterProfiles_WithCoachWithoutName_IsExcludedWhenSearching()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, coachName: null, locationArea: "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "peter", location: null, category: null);

        var returnedProfile = Assert.Single(result);
        Assert.Equal(2, returnedProfile.Id);
    }

    [Fact]
    public void FilterProfiles_WithLocation_ReturnsOnlyProfilesInThatLocation()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: null, location: "Aarhus", category: null);

        var returnedProfile = Assert.Single(result);
        Assert.Equal(2, returnedProfile.Id);
    }

    [Fact]
    public void FilterProfiles_WithSearchAndLocation_AppliesBothFilters()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Hansen", "Aarhus"),
            CreateProfile(3, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "peter", location: "Aarhus", category: null);

        Assert.Single(result, profile => profile.Id == 2);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FilterProfiles_WithBlankSearchOrLocation_TreatsItAsNoFilter(string blankText)
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: blankText, location: blankText, category: null);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FilterProfiles_WithCategory_ReturnsProfilesOfferingThatCategory()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København", new Offer { Type = OfferCategories.Swimming }),
            CreateProfile(2, "Peter Larsen", "Aarhus", new Offer { Type = OfferCategories.Cycling }),
            CreateProfile(3, "Sofie Lund", "Odense", new Offer { Type = "Swim technique" }));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: null, location: null, category: OfferCategories.Swimming);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, profile => profile.Id == 1);
        Assert.Contains(result, profile => profile.Id == 3);
    }

    [Fact]
    public void FilterProfiles_WithSearchLocationAndCategory_AppliesAllFilters()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Peter Hansen", "Aarhus", new Offer { Type = OfferCategories.Cycling }),
            CreateProfile(2, "Peter Larsen", "Aarhus", new Offer { Type = OfferCategories.Swimming }),
            CreateProfile(3, "Peter Hansen", "København", new Offer { Type = OfferCategories.Cycling }));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles("peter", "aar", OfferCategories.Cycling);

        Assert.Single(result, profile => profile.Id == 1);
    }
}
