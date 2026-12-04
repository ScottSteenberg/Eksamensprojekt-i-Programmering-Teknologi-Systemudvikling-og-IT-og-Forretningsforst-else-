using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(CoachProfileRepository repository) : PageModel
    {
        public List<CoachProfile> Profiles {get; set;} = new();
        public void OnGet()
        {
            Profiles = repository.GetAll();
        }
    }
}
