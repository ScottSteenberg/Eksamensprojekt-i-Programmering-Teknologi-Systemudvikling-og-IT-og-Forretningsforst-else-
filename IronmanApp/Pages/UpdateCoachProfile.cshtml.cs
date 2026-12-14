using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using IronmanApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace IronmanApp.Pages;

[Authorize]
public class UpdateCoachProfileModel(
    ICoachProfileRepository coachProfileRepository,
    IStringLocalizer<SharedResource> localizer) : PageModel
{
    [BindProperty]
    public UpdateCoachProfileInput Input { get; set; } = new();

    public int CoachProfileId { get; private set; }

    public IActionResult OnGet(int? coachProfileId)
    {
        var profile = GetOwnedProfile(coachProfileId);
        if (profile is null)
        {
            return NotFound();
        }

        CoachProfileId = profile.Id;
        Input = new UpdateCoachProfileInput
        {
            Name = profile.Coach.Name ?? string.Empty,
            Age = profile.Coach.Age,
            LocationArea = profile.Coach.LocationArea,
            InfoText = profile.InfoText,
            Website = profile.Website
        };

        return Page();
    }

    public IActionResult OnPost(int? coachProfileId)
    {
        var profile = GetOwnedProfile(coachProfileId);
        if (profile is null)
        {
            return NotFound();
        }

        CoachProfileId = profile.Id;
        if (!WebsiteUrlValidator.IsValid(Input.Website))
        {
            ModelState.AddModelError("Input.Website", localizer["CreateCoachProfile_WebsiteInvalid"]);
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        profile.Coach.Name = Input.Name;
        profile.Coach.Age = Input.Age;
        profile.Coach.LocationArea = Input.LocationArea;
        profile.InfoText = Input.InfoText;
        profile.Website = string.IsNullOrWhiteSpace(Input.Website) ? null : Input.Website.Trim();

        coachProfileRepository.Update(profile);
        return RedirectToPage("/CoachProfile", new { coachProfileId = profile.Id });
    }

    private CoachProfile? GetOwnedProfile(int? coachProfileId)
    {
        if (!coachProfileId.HasValue || coachProfileId.Value <= 0)
        {
            return null;
        }

        var profile = coachProfileRepository.GetByCoachProfileId(coachProfileId.Value);
        var aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (profile is null || string.IsNullOrEmpty(aspNetUserId) || profile.Coach.AspNetUserId != aspNetUserId)
        {
            return null;
        }

        return profile;
    }

    public class UpdateCoachProfileInput
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public int? Age { get; set; }

        public string? LocationArea { get; set; }

        public string? InfoText { get; set; }

        public string? Website { get; set; }
    }
}
