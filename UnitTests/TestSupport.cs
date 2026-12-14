using System.Security.Claims;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using IronmanApp;
using IronmanApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Localization;

namespace UnitTests;

// Simpel test-double for ICoachProfileRepository, der gemmer profilerne i hukommelsen
internal sealed class FakeCoachProfileRepository : ICoachProfileRepository
{
    public List<CoachProfile> Profiles { get; } = new();
    public int UpdateCallCount { get; private set; }
    public int CreateCallCount { get; private set; }
    public List<int> DeletedCoachProfileIds { get; } = new();

    public CoachProfile? GetByCoachProfileId(int coachProfileId)
    {
        return Profiles.FirstOrDefault(profile => profile.Id == coachProfileId);
    }

    public CoachProfile? GetByAspNetUserId(string aspNetUserId)
    {
        return Profiles.FirstOrDefault(profile => profile.Coach.AspNetUserId == aspNetUserId);
    }

    public List<CoachProfile> GetAll()
    {
        return Profiles.ToList();
    }

    public void Create(CoachProfile coachProfile)
    {
        CreateCallCount++;
        if (coachProfile.Id == 0)
        {
            coachProfile.Id = Profiles.Count + 1;
        }
        Profiles.Add(coachProfile);
    }

    public void Update(CoachProfile coachProfile)
    {
        UpdateCallCount++;
        var existing = GetByCoachProfileId(coachProfile.Id);
        if (existing is null)
        {
            Profiles.Add(coachProfile);
        }
    }

    public void Delete(int coachProfileId)
    {
        var existing = GetByCoachProfileId(coachProfileId);
        if (existing is not null)
        {
            Profiles.Remove(existing);
            DeletedCoachProfileIds.Add(coachProfileId);
        }
    }
}

// Simpel test-double for ICoachRepository
internal sealed class FakeCoachRepository : ICoachRepository
{
    public List<Coach> Coaches { get; } = new();
    public int CreateCallCount { get; private set; }
    public int UpdateCallCount { get; private set; }

    public Coach? GetByAspNetUserId(string aspNetUserId)
    {
        return Coaches.FirstOrDefault(coach => coach.AspNetUserId == aspNetUserId);
    }

    public Coach? GetById(int coachId)
    {
        return Coaches.FirstOrDefault(coach => coach.Id == coachId);
    }

    public void Create(Coach coach)
    {
        CreateCallCount++;
        if (coach.Id == 0)
        {
            coach.Id = Coaches.Count + 1;
        }
        Coaches.Add(coach);
    }

    public void Update(Coach coach)
    {
        UpdateCallCount++;
        var existing = GetByAspNetUserId(coach.AspNetUserId);
        if (existing is null)
        {
            Coaches.Add(coach);
        }
    }
}

internal sealed class FakeOfferRepository : IOfferRepository
{
    public List<Offer> Offers { get; } = new();
    public int CreateCallCount { get; private set; }
    public int UpdateCallCount { get; private set; }
    public List<int> DeletedOfferIds { get; } = new();

    public List<Offer> GetByCoachId(int coachId)
    {
        return Offers.Where(offer => offer.CoachId == coachId).ToList();
    }

    public Offer? GetById(int offerId)
    {
        return Offers.FirstOrDefault(offer => offer.Id == offerId);
    }

    public void Create(Offer offer)
    {
        CreateCallCount++;
        if (offer.Id == 0)
        {
            offer.Id = Offers.Count + 1;
        }

        Offers.Add(offer);
    }

    public void Update(Offer offer)
    {
        UpdateCallCount++;
    }

    public void Delete(Offer offer)
    {
        Offers.Remove(offer);
        DeletedOfferIds.Add(offer.Id);
    }
}

internal sealed class FakeReviewRepository : IReviewRepository
{
    public List<Review> Reviews { get; } = new();
    public int CreateCallCount { get; private set; }

    public List<Review> GetByCoachId(int coachId)
    {
        return Reviews.Where(review => review.CoachId == coachId).ToList();
    }

    public Review? GetByAthleteAndCoach(int athleteId, int coachId)
    {
        return Reviews.FirstOrDefault(review =>
            review.AthleteId == athleteId && review.CoachId == coachId);
    }

    public void Create(Review review)
    {
        CreateCallCount++;
        review.Id = Reviews.Count + 1;
        review.CreatedAt = DateTime.UtcNow;
        Reviews.Add(review);
    }
}

internal sealed class FakeReviewService : IReviewService
{
    public List<Review> Reviews { get; } = new();
    public bool CanReview { get; set; }
    public Review? ExistingReview { get; set; }
    public ReviewSubmissionResult SubmissionResult { get; set; } = ReviewSubmissionResult.Submitted;
    public (string UserId, int CoachId, int Rating, string Title, string Text)? LastSubmitCall { get; private set; }

    public List<Review> GetByCoachId(int coachId)
    {
        return Reviews.Where(review => review.CoachId == coachId).ToList();
    }

    public bool CanSubmitReview(string aspNetUserId)
    {
        return CanReview;
    }

    public Review? GetByAthleteAndCoach(string aspNetUserId, int coachId)
    {
        return ExistingReview;
    }

    public ReviewSubmissionResult Submit(string aspNetUserId, int coachId, int rating, string title, string text)
    {
        LastSubmitCall = (aspNetUserId, coachId, rating, title, text);
        return SubmissionResult;
    }
}

// Simpel test-double for IAthleteRepository
internal sealed class FakeAthleteRepository : IAthleteRepository
{
    public List<Athlete> Athletes { get; } = new();
    public int CreateCallCount { get; private set; }
    public int UpdateCallCount { get; private set; }

    public Athlete? GetByAspNetUserId(string aspNetUserId)
    {
        return Athletes.FirstOrDefault(athlete => athlete.AspNetUserId == aspNetUserId);
    }

    public void Create(Athlete athlete)
    {
        CreateCallCount++;
        if (athlete.Id == 0)
        {
            athlete.Id = Athletes.Count + 1;
        }
        Athletes.Add(athlete);
    }

    public void Update(Athlete athlete)
    {
        UpdateCallCount++;
        var existing = GetByAspNetUserId(athlete.AspNetUserId);
        if (existing is null)
        {
            Athletes.Add(athlete);
        }
    }
}

internal sealed class FakeAthleteService : IAthleteService
{
    public bool AthleteAccount { get; set; }
    public HashSet<int> SavedCoachIds { get; } = new();
    public List<CoachProfile> SavedCoachProfiles { get; } = new();
    public (string UserId, int CoachId, bool IsSaved)? LastSetCoachSavedCall { get; private set; }

    public bool IsAthleteAccount(string aspNetUserId)
    {
        return AthleteAccount;
    }

    public HashSet<int> GetSavedCoachIds(string aspNetUserId)
    {
        return new HashSet<int>(SavedCoachIds);
    }

    public List<CoachProfile> GetSavedCoachProfiles(string aspNetUserId)
    {
        return SavedCoachProfiles.ToList();
    }

    public bool SetCoachSaved(string aspNetUserId, int coachId, bool isSaved)
    {
        LastSetCoachSavedCall = (aspNetUserId, coachId, isSaved);
        if (!AthleteAccount)
        {
            return false;
        }

        if (isSaved)
        {
            SavedCoachIds.Add(coachId);
        }
        else
        {
            SavedCoachIds.Remove(coachId);
        }

        return true;
    }
}

// Simpel test-double for IImageUploadService, der ikke rører filsystemet
internal sealed class FakeImageUploadService : IImageUploadService
{
    public List<(IFormFile? File, string Folder)> SaveCalls { get; } = new();

    public List<string> ValidateImageFile(IFormFile? uploadedFile, string fileDescription)
    {
        return new List<string>();
    }

    public Task<string?> SaveImageAsync(IFormFile? uploadedFile, string folderName)
    {
        SaveCalls.Add((uploadedFile, folderName));
        if (uploadedFile is null || uploadedFile.Length == 0)
        {
            return Task.FromResult<string?>(null);
        }

        return Task.FromResult<string?>($"/{folderName}/fake-{SaveCalls.Count}.png");
    }
}

// Simpel test-double for IStringLocalizer: returnerer nøglen, efterfulgt af eventuelle argumenter.
// Så kan tests tjekke hvilken tekst der blev valgt, uden at afhænge af sproget på maskinen.
internal sealed class FakeStringLocalizer : IStringLocalizer<SharedResource>
{
    public LocalizedString this[string name]
    {
        get
        {
            return new LocalizedString(name, name);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            string argumentText = string.Join(", ", arguments);
            string value = $"{name}: {argumentText}";
            return new LocalizedString(name, value);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        return new List<LocalizedString>();
    }
}

// Hjælpere til at bygge en HttpContext og en logged-in bruger i tests
internal static class TestSupport
{
    public static ClaimsPrincipal CreateUserPrincipal(string aspNetUserId)
    {
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, aspNetUserId) },
            authenticationType: "Test");
        return new ClaimsPrincipal(identity);
    }

    public static HttpContext CreateHttpContext(ClaimsPrincipal? user = null)
    {
        var httpContext = new DefaultHttpContext();
        if (user is not null)
        {
            httpContext.User = user;
        }
        return httpContext;
    }

    // Giver en Razor Page model en PageContext, så OnGet/OnPost kan kaldes direkte i tests
    public static void AttachPageContext(PageModel pageModel, HttpContext httpContext)
    {
        var actionContext = new ActionContext(httpContext, new RouteData(), new PageActionDescriptor());
        pageModel.PageContext = new PageContext(actionContext);
    }
}
