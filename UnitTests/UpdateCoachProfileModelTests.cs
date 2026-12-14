using System.Security.Claims;
using Ironmanclasslib.Models;
using IronmanApp;
using IronmanApp.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitTests;

public class UpdateCoachProfileModelTests
{
    private const string CoachUserId = "user-1";

    private static CoachProfile CreateOwnedProfile()
    {
        return new CoachProfile
        {
            Id = 5,
            InfoText = "Gammel info",
            Coach = new Coach
            {
                Id = 1,
                AspNetUserId = CoachUserId,
                Name = "Maria Hansen",
                Age = 35,
                LocationArea = "København"
            }
        };
    }

    private static UpdateCoachProfileModel CreateModel(FakeCoachProfileRepository repository, string? aspNetUserId)
    {
        var model = new UpdateCoachProfileModel(repository, new FakeStringLocalizer());
        var user = aspNetUserId is null ? new ClaimsPrincipal(new ClaimsIdentity()) : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
        return model;
    }

    [Fact]
    public void OnGet_WithoutCoachProfileId_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnGet(coachProfileId: null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void OnGet_WithNonPositiveCoachProfileId_ReturnsNotFound(int coachProfileId)
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnGet(coachProfileId);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnGet_WithUnknownCoachProfileId_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnGet(coachProfileId: 999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnGet_WithProfileOwnedByAnotherCoach_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: "another-user");

        var result = model.OnGet(coachProfileId: 5);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnGet_WhenNotLoggedIn_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: null);

        var result = model.OnGet(coachProfileId: 5);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnGet_WithOwnedProfile_FillsInputFromProfileAndReturnsPage()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnGet(coachProfileId: 5);

        Assert.IsType<PageResult>(result);
        Assert.Equal(5, model.CoachProfileId);
        Assert.Equal("Maria Hansen", model.Input.Name);
        Assert.Equal(35, model.Input.Age);
        Assert.Equal("København", model.Input.LocationArea);
        Assert.Equal("Gammel info", model.Input.InfoText);
        Assert.Null(model.Input.Website);
    }

    [Fact]
    public void OnPost_WithoutCoachProfileId_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnPost(coachProfileId: null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnPost_WithProfileOwnedByAnotherCoach_ReturnsNotFound()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: "another-user");

        var result = model.OnPost(coachProfileId: 5);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void OnPost_WithInvalidModelState_DoesNotUpdateProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: CoachUserId);
        model.Input.Name = "";
        model.ModelState.AddModelError("Input.Name", "Name is required");

        var result = model.OnPost(coachProfileId: 5);

        Assert.IsType<PageResult>(result);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public void OnPost_WithValidInput_UpdatesProfileAndRedirectsToCoachProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: CoachUserId);
        model.Input.Name = "Nyt navn";
        model.Input.Age = 36;
        model.Input.LocationArea = "Aarhus";
        model.Input.InfoText = "Ny info";
        model.Input.Website = "https://example.com";

        var result = model.OnPost(coachProfileId: 5);

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/CoachProfile", redirect.PageName);
        Assert.Equal(5, redirect.RouteValues?["coachProfileId"]);

        var profile = repository.Profiles.Single();
        Assert.Equal("Nyt navn", profile.Coach.Name);
        Assert.Equal(36, profile.Coach.Age);
        Assert.Equal("Aarhus", profile.Coach.LocationArea);
        Assert.Equal("Ny info", profile.InfoText);
        Assert.Equal("https://example.com", profile.Website);
        Assert.Equal(1, repository.UpdateCallCount);
    }

    [Fact]
    public void OnPost_WithNonHttpWebsite_DoesNotUpdateProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateOwnedProfile());
        var model = CreateModel(repository, aspNetUserId: CoachUserId);
        model.Input.Name = "Maria Hansen";
        model.Input.Website = "javascript:alert(1)";

        IActionResult result = model.OnPost(coachProfileId: 5);

        Assert.IsType<PageResult>(result);
        Assert.Contains("Input.Website", model.ModelState.Keys);
        Assert.Equal(0, repository.UpdateCallCount);
    }
}
