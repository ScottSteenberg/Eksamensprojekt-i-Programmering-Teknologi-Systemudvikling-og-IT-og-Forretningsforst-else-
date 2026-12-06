using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

namespace IronmanApp.Pages
{
    [Authorize]
    public class CreateCoachProfileModel(
        CoachProfileRepository repository,
        IWebHostEnvironment webHostEnvironment) : PageModel
    {
        private const long MaximumImageFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedImageExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".gif",
            ".webp"
        };

        [BindProperty]
        public CoachProfile CoachProfile { get; set; } = new CoachProfile()
        {
            Coach = new Coach()
        };

        [BindProperty]
        public IFormFile? ProfileImageFile { get; set; }

        [BindProperty]
        public IFormFile? LogoFile { get; set; }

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

            ValidateImageFile(ProfileImageFile, nameof(ProfileImageFile), "Profile image");
            ValidateImageFile(LogoFile, nameof(LogoFile), "Logo");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            CoachProfile.Image = await SaveImageAsync(ProfileImageFile, "images");
            CoachProfile.Logo = await SaveImageAsync(LogoFile, "logos");

            repository.Create(CoachProfile);
            return RedirectToPage("CoachProfile", new { coachProfileId = CoachProfile.Id });

        }

        private void ValidateImageFile(IFormFile? uploadedFile, string modelStateKey, string fileDescription)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                return;
            }

            var fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
            if (!Array.Exists(AllowedImageExtensions, extension => extension == fileExtension))
            {
                ModelState.AddModelError(modelStateKey, $"{fileDescription} must be a JPG, PNG, GIF, or WEBP image.");
            }

            if (uploadedFile.Length > MaximumImageFileSize)
            {
                ModelState.AddModelError(modelStateKey, $"{fileDescription} must be 5 MB or smaller.");
            }
        }

        private async Task<string?> SaveImageAsync(IFormFile? uploadedFile, string folderName)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                return null;
            }

            var fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var uploadDirectory = Path.Combine(webHostEnvironment.WebRootPath, folderName);
            Directory.CreateDirectory(uploadDirectory);

            var filePath = Path.Combine(uploadDirectory, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }

            return $"/{folderName}/{uniqueFileName}";
        }
    }
}

