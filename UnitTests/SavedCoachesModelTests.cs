using IronmanApp.Pages;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitTests;

public class SavedCoachesModelTests
{
    private static SavedCoachesModel CreateModel(FakeAthleteService athleteService, string? aspNetUserId)
    {
        var model = new SavedCoachesModel(athleteService);
        var user = aspNetUserId is null ? null : TestSupport.CreateUserPrincipal(aspNetUserId);
        TestSupport.AttachPageContext(model, TestSupport.CreateHttpContext(user));
        return model;
    }

    [Fact]
    public void OnGet_ForNonAthlete_ReturnsForbid()
    {
        var model = CreateModel(new FakeAthleteService(), "coach-user");

        IActionResult result = model.OnGet();

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public void OnGet_ForAthlete_LoadsSavedCoachProfiles()
    {
        var athleteService = new FakeAthleteService { AthleteAccount = true };
        athleteService.SavedCoachProfiles.Add(new CoachProfile
        {
            Id = 1,
            Coach = new Coach { Id = 17, Name = "Alex" }
        });
        var model = CreateModel(athleteService, "athlete-user");

        IActionResult result = model.OnGet();

        Assert.IsType<PageResult>(result);
        Assert.Equal("Alex", Assert.Single(model.Profiles).Coach.Name);
    }

    [Fact]
    public void OnPostRemoveCoach_ForAthlete_RemovesCoachAndRedirects()
    {
        var athleteService = new FakeAthleteService { AthleteAccount = true };
        athleteService.SavedCoachIds.Add(17);
        var model = CreateModel(athleteService, "athlete-user");

        IActionResult result = model.OnPostRemoveCoach(coachId: 17);

        Assert.DoesNotContain(17, athleteService.SavedCoachIds);
        Assert.Equal(("athlete-user", 17, false), athleteService.LastSetCoachSavedCall);
        Assert.IsType<RedirectToPageResult>(result);
    }
}
