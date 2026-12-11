using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ironmanclasslib.Services;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(
        ICoachProfileRepository coachProfileRepository,
        ICoachProfileService coachProfileService,
        IAthleteService athleteService) : PageModel
    {
        // Det brugeren skriver i formularen havner her
        [BindProperty(SupportsGet = true)] public string? Search { get; set; }
        [BindProperty(SupportsGet = true)] public string? Location { get; set; }

        public List<CoachProfile> Profiles { get; set; } = new();
        public CoachProfile? SelectedProfile { get; set; }
        public bool IsAthlete { get; private set; }
        public HashSet<int> SavedCoachIds { get; private set; } = new();

        public void OnGet(int? coachProfileId)
        {
            Profiles = coachProfileService.FilterProfiles(Search, Location);

            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IsAthlete = !string.IsNullOrEmpty(aspNetUserId) && athleteService.IsAthleteAccount(aspNetUserId);
            if (IsAthlete)
            {
                SavedCoachIds = athleteService.GetSavedCoachIds(aspNetUserId!);
            }

            if (coachProfileId.HasValue && coachProfileId.Value > 0)
            {
                SelectedProfile = coachProfileRepository.GetByCoachProfileId(coachProfileId.Value);
            }
        }

        public IActionResult OnPostSaveCoach(int coachId)
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
            {
                return Forbid();
            }

            if (!athleteService.SetCoachSaved(aspNetUserId, coachId, isSaved: true))
            {
                return NotFound();
            }

            return RedirectToPage(new { Search, Location, coachProfileId = (int?)null });
        }

        public IActionResult OnPostRemoveSavedCoach(int coachId)
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
            {
                return Forbid();
            }

            if (!athleteService.SetCoachSaved(aspNetUserId, coachId, isSaved: false))
            {
                return NotFound();
            }

            return RedirectToPage(new { Search, Location, coachProfileId = (int?)null });
        }
    }
}
