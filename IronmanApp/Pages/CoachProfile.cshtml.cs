using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ironmanclasslib.Services;

namespace IronmanApp.Pages;

public class CoachProfileModel(CoachProfileService service) : PageModel
{
    public CoachProfile? Profile { get; set; }

    public void OnGet(int coachProfileId)
    {
        try
        {
            Profile = service.GetByCoachProfileId(coachProfileId);
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, display an error message, etc.)
            Console.WriteLine($"An error occurred while retrieving the coach profile: {ex.Message}");
            Profile = null; // Set Profile to null in case of an error
        }
    }


}



