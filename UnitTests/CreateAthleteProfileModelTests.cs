using System.Security.Claims;
using Ironmanclasslib.Models;
using IronmanApp.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitTests;

public class CreateAthleteProfileModelTests
{
    private const string AthleteUserId = "athlete-1";

    private static CreateAthleteProfileModel CreateModel(FakeAthleteRepository repository, string? aspNetUserId)
    {
        var model = new CreateAthleteProfileModel(repository);
        var user = aspNetUserId is null ? new ClaimsPrincipal(new ClaimsIdentity()) : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
        return model;
    }

    [Fact]
    public void OnGet_WhenLoggedInWithoutExistingProfile_KeepsNewAthlete()
    {
        var repository = new FakeAthleteRepository();
        var model = CreateModel(repository, aspNetUserId: AthleteUserId);

        model.OnGet();

        Assert.Equal(0, model.Athlete.Id);
        Assert.Null(model.Athlete.AspNetUserId);
    }

    [Fact]
    public void OnGet_WhenLoggedInWithExistingProfile_FillsAthleteFromRepository()
    {
        var repository = new FakeAthleteRepository();
        repository.Athletes.Add(new Athlete { Id = 7, AspNetUserId = AthleteUserId, Name = "Ida Møller" });
        var model = CreateModel(repository, aspNetUserId: AthleteUserId);

        model.OnGet();

        Assert.Equal(7, model.Athlete.Id);
        Assert.Equal("Ida Møller", model.Athlete.Name);
    }

    [Fact]
    public void OnGet_WhenNotLoggedIn_KeepsNewAthlete()
    {
        var repository = new FakeAthleteRepository();
        var model = CreateModel(repository, aspNetUserId: null);

        model.OnGet();

        Assert.Equal(0, model.Athlete.Id);
    }

    [Fact]
    public void OnPost_WhenNotLoggedIn_ReturnsForbid()
    {
        var repository = new FakeAthleteRepository();
        var model = CreateModel(repository, aspNetUserId: null);

        var result = model.OnPost();

        Assert.IsType<ForbidResult>(result);
        Assert.Equal(0, repository.CreateCallCount);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public void OnPost_WithInvalidModelState_ReturnsPage()
    {
        var repository = new FakeAthleteRepository();
        var model = CreateModel(repository, aspNetUserId: AthleteUserId);
        model.ModelState.AddModelError("Athlete.Name", "Name is required");

        var result = model.OnPost();

        Assert.IsType<PageResult>(result);
        Assert.Equal(0, repository.CreateCallCount);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public void OnPost_WithoutExistingProfile_CreatesAthleteWithLoggedInUserAndRedirects()
    {
        var repository = new FakeAthleteRepository();
        var model = CreateModel(repository, aspNetUserId: AthleteUserId);
        model.Athlete.Name = "Ny atlet";

        var result = model.OnPost();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/DisplayCoaches", redirect.PageName);

        Assert.Equal(1, repository.CreateCallCount);
        Assert.Equal(0, repository.UpdateCallCount);

        var created = Assert.Single(repository.Athletes);
        Assert.Equal(AthleteUserId, created.AspNetUserId);
        Assert.Equal("Ny atlet", created.Name);
    }

    [Fact]
    public void OnPost_WithExistingProfile_UpdatesExistingAthleteInsteadOfCreatingNew()
    {
        var repository = new FakeAthleteRepository();
        repository.Athletes.Add(new Athlete { Id = 7, AspNetUserId = AthleteUserId, Name = "Gammelt navn" });
        var model = CreateModel(repository, aspNetUserId: AthleteUserId);
        model.Athlete.Name = "Nyt navn";

        var result = model.OnPost();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/DisplayCoaches", redirect.PageName);

        Assert.Equal(0, repository.CreateCallCount);
        Assert.Equal(1, repository.UpdateCallCount);

        var existing = Assert.Single(repository.Athletes);
        Assert.Equal(7, existing.Id);
        Assert.Equal("Nyt navn", existing.Name);
    }
}
