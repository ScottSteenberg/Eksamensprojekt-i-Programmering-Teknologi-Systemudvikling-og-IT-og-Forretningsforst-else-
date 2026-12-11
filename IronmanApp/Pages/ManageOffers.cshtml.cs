using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace IronmanApp.Pages;

[Authorize]
public class ManageOffersModel(
    ICoachRepository coachRepository,
    IOfferService offerService,
    IStringLocalizer<SharedResource> localizer) : PageModel
{
    [BindProperty]
    public OfferInputModel Input { get; set; } = new();

    public List<Offer> Offers { get; private set; } = new();
    public int? EditingOfferId { get; private set; }

    public IActionResult OnGet(int? editOfferId)
    {
        var currentCoach = GetCurrentCoach();
        if (currentCoach is null)
        {
            return Forbid();
        }

        Offers = offerService.GetByCoachId(currentCoach.Value.Coach.Id);

        if (editOfferId is int offerId)
        {
            Offer? offer = offerService.GetForCoach(currentCoach.Value.UserId, offerId);
            if (offer is null)
            {
                return NotFound();
            }

            EditingOfferId = offerId;
            Input = new OfferInputModel
            {
                Type = OfferCategories.NormalizeExisting(offer.Type),
                Price = offer.Price,
                Duration = offer.Duration,
                Info = offer.Info
            };
        }

        return Page();
    }

    public IActionResult OnPostCreate()
    {
        var currentCoach = GetCurrentCoach();
        if (currentCoach is null)
        {
            return Forbid();
        }

        ValidateOfferCategory();
        ValidateOfferDuration();
        if (!ModelState.IsValid)
        {
            Offers = offerService.GetByCoachId(currentCoach.Value.Coach.Id);
            return Page();
        }

        if (!offerService.Create(currentCoach.Value.UserId, Input.Type, Input.Price, Input.Duration, Input.Info))
        {
            return Forbid();
        }

        return RedirectToPage();
    }

    public IActionResult OnPostUpdate(int offerId)
    {
        var currentCoach = GetCurrentCoach();
        if (currentCoach is null)
        {
            return Forbid();
        }

        ValidateOfferCategory();
        ValidateOfferDuration();
        Offer? offer = offerService.GetForCoach(currentCoach.Value.UserId, offerId);
        if (offer is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            Offers = offerService.GetByCoachId(currentCoach.Value.Coach.Id);
            EditingOfferId = offerId;
            return Page();
        }

        if (!offerService.Update(currentCoach.Value.UserId, offerId, Input.Type, Input.Price, Input.Duration, Input.Info))
        {
            return NotFound();
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int offerId)
    {
        var currentCoach = GetCurrentCoach();
        if (currentCoach is null)
        {
            return Forbid();
        }

        if (!offerService.Delete(currentCoach.Value.UserId, offerId))
        {
            return NotFound();
        }

        return RedirectToPage();
    }

    private (string UserId, Coach Coach)? GetCurrentCoach()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return null;
        }

        Coach? coach = coachRepository.GetByAspNetUserId(userId);
        return coach is null ? null : (userId, coach);
    }

    private void ValidateOfferCategory()
    {
        if (!string.IsNullOrWhiteSpace(Input.Type) && !OfferCategories.IsValid(Input.Type))
        {
            ModelState.AddModelError("Input.Type", localizer["Offers_CategoryInvalid"]);
        }
    }

    private void ValidateOfferDuration()
    {
        if (!string.IsNullOrWhiteSpace(Input.Duration) && !OfferDurations.IsValid(Input.Duration))
        {
            ModelState.AddModelError("Input.Duration", localizer["Offers_PricePeriodInvalid"]);
        }
    }
}

public class OfferInputModel
{
    [Required]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Price { get; set; }

    [Required]
    public string Duration { get; set; } = string.Empty;

    [Required]
    public string Info { get; set; } = string.Empty;
}
