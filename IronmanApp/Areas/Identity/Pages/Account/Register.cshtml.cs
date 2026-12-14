using System.ComponentModel.DataAnnotations;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace IronmanApp.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    IAthleteRepository athleteRepository,
    ICoachRepository coachRepository,
    ILogger<RegisterModel> logger,
    IStringLocalizer<SharedResource> localizer) : PageModel
{
    public enum ProfileType
    {
        Athlete,
        Coach
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(Password), ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        public ProfileType? AccountType { get; set; }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.AccountType is null || !Enum.IsDefined(Input.AccountType.Value))
        {
            ModelState.AddModelError(
                "Input.AccountType",
                localizer["Register_ProfileTypeRequired"]);
            return Page();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        ProfileType accountType = Input.AccountType.Value;
        string profilePage = GetProfilePage(accountType);
        var user = new IdentityUser
        {
            UserName = Input.Email,
            Email = Input.Email
        };

        IdentityResult createResult = await userManager.CreateAsync(user, Input.Password);
        if (!createResult.Succeeded)
        {
            foreach (IdentityError error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        if (!await CreateAccountProfileAsync(user, accountType))
        {
            return Page();
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(profilePage);
    }

    private async Task<bool> CreateAccountProfileAsync(IdentityUser user, ProfileType accountType)
    {
        try
        {
            if (accountType == ProfileType.Athlete)
            {
                athleteRepository.Create(new Athlete
                {
                    AspNetUserId = user.Id
                });
            }
            else
            {
                coachRepository.Create(new Coach
                {
                    AspNetUserId = user.Id
                });
            }

            return true;
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(
                exception,
                "Failed to create a {AccountType} profile for newly registered user {UserId}.",
                accountType.ToString(),
                user.Id);

            IdentityResult deleteResult = await userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                string errors = string.Join(", ", deleteResult.Errors.Select(error => error.Code));
                logger.LogError(
                    "Failed to remove newly registered user {UserId} after profile creation failed: {IdentityErrors}",
                    user.Id,
                    errors);
            }

            string errorKey = deleteResult.Succeeded
                ? "Register_ProfileCreationFailed"
                : "Register_ProfileCleanupFailed";
            ModelState.AddModelError(string.Empty, localizer[errorKey]);
            return false;
        }
    }

    private static string GetProfilePage(ProfileType accountType)
    {
        return accountType switch
        {
            ProfileType.Athlete => "/CreateAthleteProfile",
            ProfileType.Coach => "/CreateCoachProfile",
            _ => throw new ArgumentOutOfRangeException(nameof(accountType), accountType, null)
        };
    }
}
