using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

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

        public IActionResult OnPost()
        {
            var aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                return Forbid();
            }

            CoachProfile.Coach.AspNetUserId = aspNetUserId;
            ModelState.Remove("CoachProfile.Coach.AspNetUserId");

            //Det her er regex til kontaktinfo

            if (!string.IsNullOrEmpty(CoachProfile.ContactInfo) &&
                !Regex.IsMatch(CoachProfile.ContactInfo, @"^(\S+@\S+|\d{8})$"))
            {
                ModelState.AddModelError("CoachProfile.ContactInfo", "Skriv en gyldig e-mail eller et 8-cifret telefonnummer.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            repository.Create(CoachProfile);
            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });

        }
    }
}

