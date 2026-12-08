using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(ICoachProfileRepository coachProfileRepository) : PageModel
    {
        public List<CoachProfile> Profiles { get; set; } = new();
        public CoachProfile? SelectedProfile { get; set; }

        public void OnGet(int? coachProfileId)
        {
            Profiles = coachProfileRepository.GetAll();
            if (coachProfileId is > 0)
            {
                SelectedProfile = coachProfileRepository.GetByCoachProfileId(coachProfileId.Value);
            }
        }
    }
}
