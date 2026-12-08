using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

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

    public IActionResult OnPostDelete(int coachProfileId)
    {
        if (coachProfileId <= 0)
        {
            return BadRequest();
        }

        coachProfileRepository.Delete(coachProfileId);
        return RedirectToPage("/Index");
    }
}






