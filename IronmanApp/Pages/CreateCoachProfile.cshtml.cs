using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using IronmanApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

namespace IronmanApp.Pages
{
    [Authorize]
    public class CreateCoachProfileModel(
        ICoachProfileRepository coachProfileRepository,
        ICoachRepository coachRepository,
        IImageUploadService imageUploadService) : PageModel
    {
        [BindProperty]
        public CoachProfile CoachProfile { get; set; } = new CoachProfile()
        {
            Coach = new Coach()
        };

        [BindProperty]
        public IFormFile? ProfileImageFile { get; set; }

        [BindProperty]
        public IFormFile? LogoFile { get; set; }

        public void OnGet()
        {
            var aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(aspNetUserId))
            {
                Coach? existingCoach = coachRepository.GetByAspNetUserId(aspNetUserId);
                if (existingCoach is not null)
                {
                    CoachProfile.Coach = existingCoach;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId))
            {
                return Forbid();
            }

            CoachProfile.Coach.AspNetUserId = aspNetUserId;
            ModelState.Remove("CoachProfile.Coach.AspNetUserId");

            //Det her er regex til kontaktinfo

            if (!string.IsNullOrEmpty(CoachProfile.ContactInfo) &&
                !Regex.IsMatch(CoachProfile.ContactInfo, @"^(\S+@\S+|\d{8})$"))
            {
                ModelState.AddModelError("CoachProfile.ContactInfo", "Skriv en gyldig e-mail eller et 8-cifret telefonnummer.");
            }

            AddImageValidationErrors(ProfileImageFile, nameof(ProfileImageFile), "Profile image");
            AddImageValidationErrors(LogoFile, nameof(LogoFile), "Logo");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            Coach submittedCoach = CoachProfile.Coach;
            Coach? coach = coachRepository.GetByAspNetUserId(aspNetUserId);
            if (coach is null)
            {
                coach = new Coach
                {
                    AspNetUserId = aspNetUserId,
                    Name = submittedCoach.Name,
                    Age = submittedCoach.Age,
                    LocationArea = submittedCoach.LocationArea
                };
                coachRepository.Create(coach);
            }
            else
            {
                coach.Name = submittedCoach.Name;
                coach.Age = submittedCoach.Age;
                coach.LocationArea = submittedCoach.LocationArea;
                coachRepository.Update(coach);
            }

            CoachProfile.Id = 0;
            CoachProfile.CoachId = coach.Id;
            CoachProfile.Coach = coach;
            CoachProfile.Image = await imageUploadService.SaveImageAsync(ProfileImageFile, "images");
            CoachProfile.Logo = await imageUploadService.SaveImageAsync(LogoFile, "logos");

            coachProfileRepository.Create(CoachProfile);
            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });

        }

        private void AddImageValidationErrors(IFormFile? uploadedFile, string modelStateKey, string fileDescription)
        {
            List<string> validationErrors = imageUploadService.ValidateImageFile(uploadedFile, fileDescription);
            foreach (string validationError in validationErrors)
            {
                ModelState.AddModelError(modelStateKey, validationError);
            }
        }
    }
}

