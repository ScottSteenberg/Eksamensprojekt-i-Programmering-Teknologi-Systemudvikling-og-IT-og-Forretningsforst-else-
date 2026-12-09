using System.Security.Claims;
using Ironmanclasslib.Models;
using IronmanApp.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace UnitTests;

public class CoachProfileModelTests
{
    private const string CoachUserId = "user-1";

    private static CoachProfile CreateProfile(int id, string aspNetUserId)
    {
        return new CoachProfile
        {
            Id = id,
            Coach = new Coach { Id = id, AspNetUserId = aspNetUserId, Name = "Maria Hansen" }
        };
    }

    private static CoachProfileModel CreateModel(FakeCoachProfileRepository repository, string? aspNetUserId)
    {
        var model = new CoachProfileModel(repository);
        var user = aspNetUserId is null ? new ClaimsPrincipal(new ClaimsIdentity()) : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
        return model;
    }

    [Fact]
    public void OnGet_WithCoachProfileId_LoadsProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: null);

        model.OnGet(coachProfileId: 3);

        Assert.NotNull(model.Profile);
        Assert.Equal(3, model.Profile.Id);
    }

    [Fact]
    public void OnGet_WithoutCoachProfileId_LoadsProfileForLoggedInCoach()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        model.OnGet(coachProfileId: null);

        Assert.NotNull(model.Profile);
        Assert.Equal(3, model.Profile.Id);
    }

    [Fact]
    public void OnGet_WithoutCoachProfileIdAndNotLoggedIn_LoadsNoProfile()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: null);

        model.OnGet(coachProfileId: null);

        Assert.Null(model.Profile);
    }

    [Fact]
    public void OnGet_WithOwnerViewingProfile_CanEditProfileIsTrue()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        model.OnGet(coachProfileId: 3);

        Assert.True(model.CanEditProfile);
    }

    [Fact]
    public void OnGet_WithOtherCoachViewingProfile_CanEditProfileIsFalse()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: "another-user");

        model.OnGet(coachProfileId: 3);

        Assert.NotNull(model.Profile);
        Assert.False(model.CanEditProfile);
    }

    [Fact]
    public void OnGet_WithUnknownCoachProfileId_LoadsNoProfile()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        model.OnGet(coachProfileId: 999);

        Assert.Null(model.Profile);
        Assert.False(model.CanEditProfile);
    }

    [Fact]
    public void OnPostDelete_WithNonPositiveCoachProfileId_ReturnsBadRequest()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: CoachUserId);

        var result = model.OnPostDelete(coachProfileId: 0);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void OnPostDelete_WithExistingProfile_DeletesProfileAndRedirectsToIndex()
    {
        var repository = new FakeCoachProfileRepository();
        repository.Profiles.Add(CreateProfile(3, aspNetUserId: CoachUserId));
        var model = CreateModel(repository, aspNetUserId: null);

        var result = model.OnPostDelete(coachProfileId: 3);

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Index", redirect.PageName);
        Assert.Equal(new[] { 3 }, repository.DeletedCoachProfileIds);
    }

    [Fact]
    public void OnPostDelete_WithUnknownProfile_DoesNotDeleteAnythingAndRedirects()
    {
        var repository = new FakeCoachProfileRepository();
        var model = CreateModel(repository, aspNetUserId: null);

        var result = model.OnPostDelete(coachProfileId: 999);

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Index", redirect.PageName);
        Assert.Empty(repository.DeletedCoachProfileIds);
    }
}
