using System.Security.Claims;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

[Authorize]
public class SavedCoachesModel(IAthleteService athleteService) : PageModel
{
    public List<CoachProfile> Profiles { get; private set; } = new();

    public IActionResult OnGet()
    {
        string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
        {
            return Forbid();
        }

        Profiles = athleteService.GetSavedCoachProfiles(aspNetUserId);
        return Page();
    }

    public IActionResult OnPostRemoveCoach(int coachId)
    {
        string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
        {
            return Forbid();
        }

        if (!athleteService.SetCoachSaved(aspNetUserId, coachId, isSaved: false))
        {
            return NotFound();
        }

        return RedirectToPage();
    }
}
