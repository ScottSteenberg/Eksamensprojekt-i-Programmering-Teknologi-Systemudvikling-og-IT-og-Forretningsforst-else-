using System.Security.Claims;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
    [Authorize]
    public class CreateAthleteProfileModel(IAthleteRepository athleteRepository) : PageModel
    {
        [BindProperty]
        public Athlete Athlete { get; set; } = new Athlete();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                return Forbid();
            }

            Athlete.AspNetUserId = aspNetUserId;
            ModelState.Remove("Athlete.AspNetUserId");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            athleteRepository.Create(Athlete);
            return RedirectToPage("/DisplayCoaches");
        }
    }
}