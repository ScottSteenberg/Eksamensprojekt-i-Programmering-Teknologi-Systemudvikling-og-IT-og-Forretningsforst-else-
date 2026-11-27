using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

public class CoachModel(CoachProfileRepository repository) : PageModel
{
    public CoachProfile? Profile {get; set;}



    public void OnGet(int coachProfileId)
    {
        Profile = repository.GetByCoachProfileId(coachProfileId);
    }

    
}

    

