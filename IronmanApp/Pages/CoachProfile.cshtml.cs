using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

[Authorize]
public class CoachProfileModel(ICoachProfileRepository coachProfileRepository) : PageModel
{
    public CoachProfile? Profile { get; set; }
    public bool CanEditProfile { get; private set; }

    public void OnGet(int? coachProfileId)
    {
        if (coachProfileId is int id)
        {
            if (id > 0)
            {
                Profile = coachProfileRepository.GetByCoachProfileId(id);
            }
        }
        else if (User.FindFirstValue(ClaimTypes.NameIdentifier) is string userId)
        {
            Profile = coachProfileRepository.GetByAspNetUserId(userId);
        }

        CanEditProfile = Profile is not null &&
            Profile.Coach.AspNetUserId == User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public IActionResult OnPostDelete()
    {
        string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        CoachProfile? ownProfile = coachProfileRepository.GetByAspNetUserId(aspNetUserId!);
        if (ownProfile is null)
        {
            return NotFound();
        }

        coachProfileRepository.Delete(ownProfile.Id);
        return RedirectToPage("/Index");
    }
}






