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

    private static CoachProfile CreateProfile(int id, string? coachName, string? locationArea)
    {
        return new CoachProfile
        {
            Id = id,
            Coach = new Coach
            {
                Id = id,
                Name = coachName,
                LocationArea = locationArea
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

        var result = service.FilterProfiles(search: null, location: null);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FilterProfiles_WithSearchMatchingCoachName_ReturnsOnlyMatchingProfiles()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, "Maria Hansen", "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "maria", location: null);

        var returnedProfile = Assert.Single(result);
        Assert.Equal(1, returnedProfile.Id);
    }

    [Fact]
    public void FilterProfiles_WithSearchIsCaseInsensitive_FindsCoachRegardlessOfCase()
    {
        var repository = CreateRepositoryWith(CreateProfile(1, "MARIA HANSEN", "København"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "hansen", location: null);

        Assert.Single(result);
    }

    [Fact]
    public void FilterProfiles_WithSearchMatchingNothing_ReturnsEmptyList()
    {
        var repository = CreateRepositoryWith(CreateProfile(1, "Maria Hansen", "København"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "findes-ikke", location: null);

        Assert.Empty(result);
    }

    [Fact]
    public void FilterProfiles_WithCoachWithoutName_IsExcludedWhenSearching()
    {
        var repository = CreateRepositoryWith(
            CreateProfile(1, coachName: null, locationArea: "København"),
            CreateProfile(2, "Peter Larsen", "Aarhus"));

        var service = new CoachProfileService(repository);

        var result = service.FilterProfiles(search: "peter", location: null);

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

        var result = service.FilterProfiles(search: null, location: "Aarhus");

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

        var result = service.FilterProfiles(search: "peter", location: "Aarhus");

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

        var result = service.FilterProfiles(search: blankText, location: blankText);

        Assert.Equal(2, result.Count);
    }
}
