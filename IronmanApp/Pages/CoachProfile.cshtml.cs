using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

public class CoachProfileModel(CoachProfileRepository repository) : PageModel
{
    public CoachProfile? Profile { get; set; }

    public void OnGet(int? coachProfileId)
    {
        if (coachProfileId is int id && id > 0)
        {
            Profile = repository.GetByCoachProfileId(id);
        }
    }

    public IActionResult OnPostDelete(int coachProfileId)
    {
        if (coachProfileId <= 0)
        {
            return BadRequest();
        }

        repository.Delete(coachProfileId);
        return RedirectToPage("/Index");
    }
}






