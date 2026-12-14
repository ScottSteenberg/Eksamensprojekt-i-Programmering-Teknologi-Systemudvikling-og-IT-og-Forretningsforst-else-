using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using IronmanApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace IronmanApp.Pages
{
    [Authorize]
    public class CreateCoachProfileModel(
        ICoachProfileRepository coachProfileRepository,
        ICoachRepository coachRepository,
        IImageUploadService imageUploadService,
        IStringLocalizer<SharedResource> localizer) : PageModel
    {
        // Enten en e-mail (noget@noget) eller et dansk telefonnummer på 8 cifre
        private const string ContactInfoPattern = @"^(\S+@\S+|\d{8})$";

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

            if (!string.IsNullOrEmpty(CoachProfile.ContactInfo))
            {
                bool contactInfoIsValid = Regex.IsMatch(CoachProfile.ContactInfo, ContactInfoPattern);
                if (!contactInfoIsValid)
                {
                    string contactInfoErrorMessage = localizer["CreateCoachProfile_ContactInfoInvalid"];
                    ModelState.AddModelError("CoachProfile.ContactInfo", contactInfoErrorMessage);
                }
            }

            if (!WebsiteUrlValidator.IsValid(CoachProfile.Website))
            {
                string websiteErrorMessage = localizer["CreateCoachProfile_WebsiteInvalid"];
                ModelState.AddModelError("CoachProfile.Website", websiteErrorMessage);
            }

            string profileImageDescription = localizer["CreateCoachProfile_ProfileImage"];
            string logoDescription = localizer["CreateCoachProfile_Logo"];
            AddImageValidationErrors(ProfileImageFile, nameof(ProfileImageFile), profileImageDescription);
            AddImageValidationErrors(LogoFile, nameof(LogoFile), logoDescription);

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
            CoachProfile.Website = string.IsNullOrWhiteSpace(CoachProfile.Website)
                ? null
                : CoachProfile.Website.Trim();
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

