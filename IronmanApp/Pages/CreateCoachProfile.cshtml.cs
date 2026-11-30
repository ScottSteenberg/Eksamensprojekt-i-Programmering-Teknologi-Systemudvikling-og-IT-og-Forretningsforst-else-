using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages
{
    public class CreateCoachProfileModel() : PageModel
    {
        public CoachProfile CoachProfile { get; set; } = new CoachProfile();

        public void OnGet()
        {
        }

        //todo - make work!
    }
}
