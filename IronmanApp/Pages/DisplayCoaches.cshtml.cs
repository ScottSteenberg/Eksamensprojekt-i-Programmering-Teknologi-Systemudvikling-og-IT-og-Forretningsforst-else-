using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ironmanclasslib.Services;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(ICoachProfileRepository coachProfileRepository, ICoachProfileService coachProfileService) : PageModel
    {
        // Det brugeren skriver i formularen havner her
        [BindProperty(SupportsGet = true)] public string? Search { get; set; }
        [BindProperty(SupportsGet = true)] public string? Location { get; set; }

        public List<CoachProfile> Profiles { get; set; } = new();
        public CoachProfile? SelectedProfile { get; set; }

        public void OnGet(int? coachProfileId)
        {
            Profiles = coachProfileService.FilterProfiles(Search, Location);

            if (coachProfileId.HasValue && coachProfileId.Value > 0)
            {
                SelectedProfile = coachProfileRepository.GetByCoachProfileId(coachProfileId.Value);
            }
        }
        
    }
}
