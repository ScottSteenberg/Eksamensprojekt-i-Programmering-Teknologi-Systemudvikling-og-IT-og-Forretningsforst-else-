using Ironmanclasslib.Models;
using Ironmanclasslib.Services;
using IronmanApp.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitTests;

public class DisplayCoachesModelTests
{
    private static CoachProfile CreateProfile(int id, string coachName, string locationArea)
    {
        return new CoachProfile
        {
            Id = id,
            Coach = new Coach { Id = id, Name = coachName, LocationArea = locationArea }
        };
    }

    private static DisplayCoachesModel CreateModel(FakeCoachProfileRepository repository)
    {
        var model = new DisplayCoachesModel(repository, new CoachProfileService(repository));
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext());
        return model;
    }

    [Fact]
    public void OnGet_WithoutSearchOrLocation_ListsAllProfiles()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        repository.Profiles.Add(CreateProfile(2, "Peter Larsen", "Aarhus"));
        var model = CreateModel(repository);

        model.OnGet(coachProfileId: null);

        Assert.Equal(2, model.Profiles.Count);
        Assert.Null(model.SelectedProfile);
    }

    [Fact]
    public void OnGet_WithSearch_ListsOnlyMatchingProfiles()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        repository.Profiles.Add(CreateProfile(2, "Peter Larsen", "Aarhus"));
        var model = CreateModel(repository);
        model.Search = "maria";

        model.OnGet(coachProfileId: null);

        var profile = Assert.Single(model.Profiles);
        Assert.Equal(1, profile.Id);
    }

    [Fact]
    public void OnGet_WithLocation_ListsOnlyProfilesInThatLocation()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        repository.Profiles.Add(CreateProfile(2, "Peter Larsen", "Aarhus"));
        var model = CreateModel(repository);
        model.Location = "Aarhus";

        model.OnGet(coachProfileId: null);

        var profile = Assert.Single(model.Profiles);
        Assert.Equal(2, profile.Id);
    }

    [Fact]
    public void OnGet_WithCoachProfileId_SetsSelectedProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        var model = CreateModel(repository);

        model.OnGet(coachProfileId: 1);

        Assert.NotNull(model.SelectedProfile);
        Assert.Equal(1, model.SelectedProfile.Id);
    }

    [Fact]
    public void OnGet_WithCoachProfileIdOfZero_DoesNotSetSelectedProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        var model = CreateModel(repository);

        model.OnGet(coachProfileId: 0);

        Assert.Null(model.SelectedProfile);
    }

    [Fact]
    public void OnGet_WithUnknownCoachProfileId_DoesNotSetSelectedProfile()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository);

        model.OnGet(coachProfileId: 999);

        Assert.Null(model.SelectedProfile);
        Assert.Empty(model.Profiles);
    }
}
