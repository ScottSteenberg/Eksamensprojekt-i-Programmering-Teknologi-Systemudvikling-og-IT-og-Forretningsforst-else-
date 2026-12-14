using System.ComponentModel.DataAnnotations;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Areas.Identity.Pages.Account.Manage;

// Erstatter Identity UI's standard-side, så coach/athlete-data slettes før login-brugeren.
// Ellers blokerer foreign keys fra Coach/Athlete til AspNetUsers sletningen.
public class DeletePersonalDataModel(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    IAccountDeletionService accountDeletionService,
    ILogger<DeletePersonalDataModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool RequirePassword { get; private set; }

    public class InputModel
    {
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        IdentityUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound($"Unable to load user with ID '{userManager.GetUserId(User)}'.");
        }

        RequirePassword = await userManager.HasPasswordAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        IdentityUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound($"Unable to load user with ID '{userManager.GetUserId(User)}'.");
        }

        RequirePassword = await userManager.HasPasswordAsync(user);
        if (RequirePassword)
        {
            bool passwordIsCorrect = await userManager.CheckPasswordAsync(user, Input.Password ?? string.Empty);
            if (!passwordIsCorrect)
            {
                ModelState.AddModelError(string.Empty, "Incorrect password.");
                return Page();
            }
        }

        string userId = await userManager.GetUserIdAsync(user);

        accountDeletionService.DeleteProfileData(userId);

        IdentityResult result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Unexpected error occurred deleting user.");
        }

        await signInManager.SignOutAsync();

        logger.LogInformation("User with ID '{UserId}' deleted themselves.", userId);

        return Redirect("~/");
    }
}
