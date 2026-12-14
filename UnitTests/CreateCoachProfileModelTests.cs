using System.Security.Claims;
using Ironmanclasslib.Models;
using IronmanApp.Pages;
using IronmanApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitTests;

public class CreateCoachProfileModelTests
{
    private const string CoachUserId = "user-1";

    private static CreateCoachProfileModel CreateModel(
        FakeCoachProfileRepository profileRepository,
        FakeCoachRepository coachRepository,
        string? aspNetUserId)
    {
        var model = new CreateCoachProfileModel(
            profileRepository,
            coachRepository,
            new FakeImageUploadService(),
            new FakeStringLocalizer());
        var user = aspNetUserId is null ? new ClaimsPrincipal(new ClaimsIdentity()) : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
        return model;
    }

    [Fact]
    public void OnGet_WhenLoggedInWithExistingCoach_FillsCoachFromRepository()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 2, AspNetUserId = CoachUserId, Name = "Eksisterende træner" });
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);

        model.OnGet();

        Assert.Equal("Eksisterende træner", model.CoachProfile.Coach.Name);
    }

    [Fact]
    public void OnGet_WhenLoggedInWithoutExistingCoach_KeepsNewCoach()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);

        model.OnGet();

        Assert.Equal(0, model.CoachProfile.Coach.Id);
    }

    [Fact]
    public async Task OnPostAsync_WhenNotLoggedIn_ReturnsForbid()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: null);

        var result = await model.OnPostAsync();

        Assert.IsType<ForbidResult>(result);
        Assert.Equal(0, profileRepository.CreateCallCount);
    }

    [Fact]
    public async Task OnPostAsync_WithInvalidContactInfo_ReturnsPageWithContactInfoError()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);
        model.CoachProfile.Coach.Name = "Maria Hansen";
        model.CoachProfile.ContactInfo = "ikke-en-email";

        var result = await model.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.True(model.ModelState.ContainsKey("CoachProfile.ContactInfo"));
        Assert.Equal(0, profileRepository.CreateCallCount);
        Assert.Equal(0, coachRepository.CreateCallCount);
    }

    [Fact]
    public async Task OnPostAsync_WithInvalidWebsite_ReturnsPageAndDoesNotCreateProfile()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);
        model.CoachProfile.Website = "javascript:alert(1)";

        IActionResult result = await model.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.Contains("CoachProfile.Website", model.ModelState.Keys);
        Assert.Equal(0, profileRepository.CreateCallCount);
        Assert.Equal(0, coachRepository.CreateCallCount);
    }

    [Theory]
    [InlineData("maria@example.com")]
    [InlineData("12345678")]
    public async Task OnPostAsync_WithValidContactInfo_AcceptsContactInfo(string contactInfo)
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);
        model.CoachProfile.Coach.Name = "Maria Hansen";
        model.CoachProfile.ContactInfo = contactInfo;

        var result = await model.OnPostAsync();

        Assert.IsType<RedirectToPageResult>(result);
    }

    [Fact]
    public async Task OnPostAsync_WithoutExistingCoach_CreatesCoachAndProfile()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);
        model.CoachProfile.Coach.Name = "Maria Hansen";
        model.CoachProfile.Coach.Age = 35;
        model.CoachProfile.Coach.LocationArea = "København";
        model.CoachProfile.Website = "  https://www.ironman.com  ";

        var result = await model.OnPostAsync();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("CoachProfile", redirect.PageName);

        Assert.Equal(1, coachRepository.CreateCallCount);
        Assert.Equal(0, coachRepository.UpdateCallCount);

        var createdCoach = Assert.Single(coachRepository.Coaches);
        Assert.Equal(CoachUserId, createdCoach.AspNetUserId);
        Assert.Equal("Maria Hansen", createdCoach.Name);

        var createdProfile = Assert.Single(profileRepository.Profiles);
        Assert.Equal(createdCoach.Id, createdProfile.CoachId);
        Assert.Equal(createdCoach.Id, createdProfile.Coach.Id);
        Assert.Equal("https://www.ironman.com", createdProfile.Website);
        Assert.Equal(redirect.RouteValues?["coachProfileId"], createdProfile.Id);
    }

    [Fact]
    public async Task OnPostAsync_WithExistingCoach_UpdatesCoachAndCreatesProfile()
    {
        var profileRepository = new FakeCoachProfileRepository();
        var coachRepository = new FakeCoachRepository();
        coachRepository.Coaches.Add(new Coach { Id = 2, AspNetUserId = CoachUserId, Name = "Gammelt navn" });
        var model = CreateModel(profileRepository, coachRepository, aspNetUserId: CoachUserId);
        model.CoachProfile.Coach.Name = "Nyt navn";
        model.CoachProfile.Coach.Age = 40;
        model.CoachProfile.Coach.LocationArea = "Aarhus";

        var result = await model.OnPostAsync();

        Assert.IsType<RedirectToPageResult>(result);

        Assert.Equal(0, coachRepository.CreateCallCount);
        Assert.Equal(1, coachRepository.UpdateCallCount);

        var existingCoach = Assert.Single(coachRepository.Coaches);
        Assert.Equal(2, existingCoach.Id);
        Assert.Equal("Nyt navn", existingCoach.Name);
        Assert.Equal(40, existingCoach.Age);
        Assert.Equal("Aarhus", existingCoach.LocationArea);

        var createdProfile = Assert.Single(profileRepository.Profiles);
        Assert.Equal(2, createdProfile.CoachId);
    }
}
