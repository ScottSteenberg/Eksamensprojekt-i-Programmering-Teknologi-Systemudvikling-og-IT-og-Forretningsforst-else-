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
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(aspNetUserId))
            {
                Athlete = athleteRepository.GetByAspNetUserId(aspNetUserId) ?? new Athlete();
            }
        }

        public IActionResult OnPost()
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                return Forbid();
            }

            ModelState.Remove("Athlete.AspNetUserId");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            Athlete? existingAthlete = athleteRepository.GetByAspNetUserId(aspNetUserId);
            if (existingAthlete is null)
            {
                Athlete.Id = 0;
                Athlete.AspNetUserId = aspNetUserId;
                athleteRepository.Create(Athlete);
            }
            else
            {
                existingAthlete.Name = Athlete.Name;
                athleteRepository.Update(existingAthlete);
            }

            return RedirectToPage("/DisplayCoaches");
        }
    }
}