using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

public class IndexModel(ICoachProfileRepository coachProfileRepository) : PageModel
{
    // Antal coaches, som vises i "Find a coach"-blokken nederst på forsiden
    public int CoachCount { get; private set; }

    public void OnGet()
    {
        List<CoachProfile> allCoachProfiles = coachProfileRepository.GetAll();
        CoachCount = allCoachProfiles.Count;
    }
}
