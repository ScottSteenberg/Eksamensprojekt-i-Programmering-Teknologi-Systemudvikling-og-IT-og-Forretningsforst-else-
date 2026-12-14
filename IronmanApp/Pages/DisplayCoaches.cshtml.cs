using System.Security.Claims;
using Ironmanclasslib.Models;
using Ironmanclasslib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ironmanclasslib.Services;

namespace IronmanApp.Pages
{
    public class DisplayCoachesModel(
        ICoachProfileRepository coachProfileRepository,
        ICoachProfileService coachProfileService,
        IAthleteService athleteService,
        IReviewService reviewService) : PageModel
    {
        // Det brugeren skriver i formularen havner her
        [BindProperty(SupportsGet = true)] public string? Search { get; set; }
        [BindProperty(SupportsGet = true)] public string? Location { get; set; }
        [BindProperty(SupportsGet = true)] public string? Category { get; set; }
        [BindProperty(SupportsGet = true)] public string? PriceSort { get; set; }
        [BindProperty] public ReviewInputModel ReviewInput { get; set; } = new();

        public List<CoachProfile> Profiles { get; set; } = new();
        public CoachProfile? SelectedProfile { get; set; }
        public bool IsAthlete { get; private set; }
        public bool CanSubmitReview { get; private set; }
        public bool ReviewSubmitted { get; private set; }
        public string? ReviewErrorKey { get; private set; }
        public Review? ExistingReview { get; private set; }
        public List<Review> Reviews { get; private set; } = new();
        public HashSet<int> SavedCoachIds { get; private set; } = new();
        public double? AverageRating => Reviews.Count == 0 ? null : Reviews.Average(review => review.Rating);

        public void OnGet(int? coachProfileId, bool reviewSubmitted = false)
        {
            LoadPageData(coachProfileId);
            ReviewSubmitted = reviewSubmitted;
        }

        private void LoadPageData(int? coachProfileId)
        {
            Profiles = coachProfileService.FilterProfiles(Search, Location, Category, PriceSort);

            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IsAthlete = !string.IsNullOrEmpty(aspNetUserId) && athleteService.IsAthleteAccount(aspNetUserId);
            if (IsAthlete)
            {
                SavedCoachIds = athleteService.GetSavedCoachIds(aspNetUserId!);
            }

            if (coachProfileId.HasValue && coachProfileId.Value > 0)
            {
                SelectedProfile = coachProfileRepository.GetByCoachProfileId(coachProfileId.Value);
            }

            if (SelectedProfile is not null)
            {
                Reviews = reviewService.GetByCoachId(SelectedProfile.Coach.Id);
                CanSubmitReview = !string.IsNullOrEmpty(aspNetUserId) &&
                    reviewService.CanSubmitReview(aspNetUserId);

                if (CanSubmitReview)
                {
                    ExistingReview = reviewService.GetByAthleteAndCoach(aspNetUserId!, SelectedProfile.Coach.Id);
                }
            }
        }

        public IActionResult OnPostSaveCoach(int coachId)
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
            {
                return Forbid();
            }

            if (!athleteService.SetCoachSaved(aspNetUserId, coachId, isSaved: true))
            {
                return NotFound();
            }

            return RedirectToPage(new { Search, Location, Category, PriceSort, coachProfileId = (int?)null });
        }

        public IActionResult OnPostRemoveSavedCoach(int coachId)
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId) || !athleteService.IsAthleteAccount(aspNetUserId))
            {
                return Forbid();
            }

            if (!athleteService.SetCoachSaved(aspNetUserId, coachId, isSaved: false))
            {
                return NotFound();
            }

            return RedirectToPage(new { Search, Location, Category, PriceSort, coachProfileId = (int?)null });
        }

        public IActionResult OnPostSubmitReview(int coachProfileId)
        {
            string? aspNetUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(aspNetUserId) || !reviewService.CanSubmitReview(aspNetUserId))
            {
                return Forbid();
            }

            CoachProfile? selectedProfile = coachProfileRepository.GetByCoachProfileId(coachProfileId);
            if (selectedProfile is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                LoadPageData(coachProfileId);
                return Page();
            }

            ReviewSubmissionResult result = reviewService.Submit(
                aspNetUserId,
                selectedProfile.Coach.Id,
                ReviewInput.Rating,
                ReviewInput.Title,
                ReviewInput.Text);

            if (result == ReviewSubmissionResult.AlreadyReviewed)
            {
                ReviewErrorKey = "Reviews_AlreadySubmitted";
                LoadPageData(coachProfileId);
                return Page();
            }

            if (result == ReviewSubmissionResult.InvalidData)
            {
                ReviewErrorKey = "Reviews_InvalidSubmission";
                LoadPageData(coachProfileId);
                return Page();
            }

            if (result == ReviewSubmissionResult.CoachNotFound)
            {
                return NotFound();
            }

            if (result != ReviewSubmissionResult.Submitted)
            {
                return Forbid();
            }

            return RedirectToPage(new { Search, Location, Category, PriceSort, coachProfileId, reviewSubmitted = true });
        }
    }

    public class ReviewInputModel
    {
        [System.ComponentModel.DataAnnotations.Range(1, 5)]
        public int Rating { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Text { get; set; } = string.Empty;
    }
}
