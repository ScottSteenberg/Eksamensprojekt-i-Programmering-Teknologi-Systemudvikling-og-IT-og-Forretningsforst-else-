using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace IronmanApp.Pages
{
    [Authorize]
    public class CreateCoachProfileModel(CoachProfileRepository repository) : PageModel
    {
        [BindProperty]
        public CoachProfile CoachProfile { get; set; } = new CoachProfile()
        {
            Coach = new Coach()
        };

        public void OnGet()
        {
        }


        public IActionResult OnPost()
        {
            var aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                return Forbid();
            }

            CoachProfile.Coach.AspNetUserId = aspNetUserId;
            ModelState.Remove("CoachProfile.Coach.AspNetUserId");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            repository.Create(CoachProfile);

            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });
        }
    }
}

