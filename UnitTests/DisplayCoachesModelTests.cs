using Ironmanclasslib.Models;
using Ironmanclasslib.Services;
using IronmanApp.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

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

    private static DisplayCoachesModel CreateModel(
        FakeCoachProfileRepository repository,
        FakeAthleteService? athleteService = null,
        FakeReviewService? reviewService = null,
        string? aspNetUserId = null)
    {
        var model = new DisplayCoachesModel(
            repository,
            new CoachProfileService(repository),
            athleteService ?? new FakeAthleteService(),
            reviewService ?? new FakeReviewService());
        ClaimsPrincipal? user = aspNetUserId is null ? null : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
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

    [Fact]
    public void OnGet_ForAthlete_LoadsSavedCoachIds()
    {
        var athleteService = new FakeAthleteService { AthleteAccount = true };
        athleteService.SavedCoachIds.Add(17);
        var model = CreateModel(new FakeCoachProfileRepository(), athleteService, aspNetUserId: "athlete-user");

        model.OnGet(coachProfileId: null);

        Assert.True(model.IsAthlete);
        Assert.Contains(17, model.SavedCoachIds);
    }

    [Fact]
    public void OnPostSaveCoach_ForNonAthlete_ReturnsForbid()
    {
        var model = CreateModel(new FakeCoachProfileRepository(), aspNetUserId: "coach-user");

        IActionResult result = model.OnPostSaveCoach(coachId: 17);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public void OnPostSaveCoach_ForAthlete_SavesCoachAndRedirects()
    {
        var athleteService = new FakeAthleteService { AthleteAccount = true };
        var model = CreateModel(new FakeCoachProfileRepository(), athleteService, aspNetUserId: "athlete-user");

        IActionResult result = model.OnPostSaveCoach(coachId: 17);

        Assert.Contains(17, athleteService.SavedCoachIds);
        Assert.Equal(("athlete-user", 17, true), athleteService.LastSetCoachSavedCall);
        Assert.IsType<RedirectToPageResult>(result);
    }

    [Fact]
    public void OnGet_WithSelectedCoach_OnlyAllowsEligibleAthleteToReview()
    {
        var profiles = new FakeCoachProfileRepository();
        profiles.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        var reviewService = new FakeReviewService { CanReview = true };
        var model = CreateModel(profiles, reviewService: reviewService, aspNetUserId: "athlete-user");

        model.OnGet(coachProfileId: 1);

        Assert.True(model.CanSubmitReview);
        Assert.NotNull(model.SelectedProfile);
    }

    [Fact]
    public void OnPostSubmitReview_ForIneligibleAccount_ReturnsForbid()
    {
        var profiles = new FakeCoachProfileRepository();
        profiles.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        var model = CreateModel(profiles, aspNetUserId: "coach-user");

        IActionResult result = model.OnPostSubmitReview(coachProfileId: 1);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public void OnPostSubmitReview_ForEligibleAthlete_SubmitsForSelectedCoach()
    {
        var profiles = new FakeCoachProfileRepository();
        profiles.Profiles.Add(CreateProfile(1, "Maria Hansen", "København"));
        var reviewService = new FakeReviewService { CanReview = true };
        var model = CreateModel(profiles, reviewService: reviewService, aspNetUserId: "athlete-user");
        model.ReviewInput.Rating = 5;
        model.ReviewInput.Title = "Great coach";
        model.ReviewInput.Text = "Clear and helpful training.";

        IActionResult result = model.OnPostSubmitReview(coachProfileId: 1);

        Assert.Equal(("athlete-user", 1, 5, "Great coach", "Clear and helpful training."), reviewService.LastSubmitCall);
        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Null(redirect.PageName);
        Assert.Equal(1, redirect.RouteValues?["coachProfileId"]);
    }
}
