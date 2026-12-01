using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

public class CoachProfileModel(CoachProfileRepository repository) : PageModel
{
    public CoachProfile? Profile { get; set; }



    public void OnGet(int coachProfileId)
    {
        // try
        // {
        //     Profile = repository.GetByCoachProfileId(coachProfileId);
        // }
        // catch (Exception ex)
        // {
        //     // Handle the exception (e.g., log it, display an error message, etc.)
        //     Console.WriteLine($"An error occurred while retrieving the coach profile: {ex.Message}");
        //     Profile = null; // Set Profile to null in case of an error
        // }

        Profile = repository.GetByCoachProfileId(coachProfileId);
    }


}



