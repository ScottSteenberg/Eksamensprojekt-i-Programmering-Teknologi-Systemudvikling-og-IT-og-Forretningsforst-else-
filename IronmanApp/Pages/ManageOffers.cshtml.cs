using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Ironmanclasslib.Interfaces;
using Ironmanclasslib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IronmanApp.Pages;

[Authorize]
public class ManageOffersModel(ICoachRepository coachRepository, IOfferService offerService) : PageModel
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
                Type = offer.Type,
                Price = offer.Price,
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

        if (!ModelState.IsValid)
        {
            Offers = offerService.GetByCoachId(currentCoach.Value.Coach.Id);
            return Page();
        }

        if (!offerService.Create(currentCoach.Value.UserId, Input.Type, Input.Price, Input.Info))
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

        if (!offerService.Update(currentCoach.Value.UserId, offerId, Input.Type, Input.Price, Input.Info))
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
}

public class OfferInputModel
{
    [Required]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Price { get; set; }

    [Required]
    public string Info { get; set; } = string.Empty;
}
