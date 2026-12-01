using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            repository.Create(CoachProfile);

            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.CoachProfileId });
        }
    }
}
