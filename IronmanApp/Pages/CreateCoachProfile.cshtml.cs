using System.Security.Claims;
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

            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });
        }

        //     public IActionResult OnPostDelete()
        // {
        //     var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //     if (userId == null)
        //     {
        //         return Challenge(); // ikke logget ind → send til login
        //     }

        //     var profile = repository.GetByUserId(userId);
        //     if (profile != null)
        //     {
        //         repository.Delete(profile.CoachProfileId);
        //     }

        //     return RedirectToPage("/Index");
        // }   

    }
}

