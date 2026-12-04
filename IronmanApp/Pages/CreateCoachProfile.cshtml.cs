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

        public void OnGet(int? coachProfileId)
        {
            if (coachProfileId is int id && id > 0)
    
        CoachProfile = repository.GetByCoachProfileId(id)!;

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

              if (CoachProfile.Id > 0)
            {
                    var existing = repository.GetByCoachProfileId(CoachProfile.Id)!;
                    existing.Coach.Name = CoachProfile.Coach.Name;
                    existing.Coach.Age = CoachProfile.Coach.Age;
                    existing.Coach.LocationArea = CoachProfile.Coach.LocationArea;
                    existing.InfoText = CoachProfile.InfoText;
                    repository.Update(existing);
                    return RedirectToPage("CoachProfile", new { coachProfileId = existing.Id });
            }           
            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });

        }
    }
}

