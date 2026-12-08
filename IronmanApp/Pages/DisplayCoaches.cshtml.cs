using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(CoachProfileRepository repository) : PageModel
    {
        public List<CoachProfile> Profiles { get; set; } = new();
        public CoachProfile? SelectedProfile { get; set; }

        public void OnGet(int? coachProfileId)
        {
            Profiles = repository.GetAll();
            if (coachProfileId is > 0)
            {
                SelectedProfile = repository.GetByCoachProfileId(coachProfileId.Value);
            }
        }
    }
}
