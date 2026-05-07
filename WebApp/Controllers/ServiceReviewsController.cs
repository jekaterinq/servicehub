using System.Linq;
using System.Threading.Tasks;
using App.Application.Services;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using App.Domain.Identity;
using WebApp.ViewModels;

namespace WebApp.Controllers;


[ApiExplorerSettings(IgnoreApi = true)]
[Route("Services/{serviceId}/[controller]")]
public class ServiceReviewsController : Controller
{
    private readonly ReviewService _reviewService;
    private readonly UserManager<AppUser> _userManager;

    public ServiceReviewsController(ReviewService reviewService, UserManager<AppUser> userManager)
    {
        _reviewService = reviewService;
        _userManager = userManager;
    }

    // GET: /Services/{serviceId}/Reviews
    [Route("Index")]
    public async Task<IActionResult> Index(Guid serviceId)
    {
        var service = await _reviewService.GetServiceWithProviderAsync(serviceId);
        if (service == null) return NotFound();

        var reviews = await _reviewService.GetServiceReviewsAsync(serviceId);
        var (averageRating, ratingDistribution) = ReviewService.CalculateRatingStats(reviews);

        var userId = _userManager.GetUserId(User);

        var vm = new ServiceReviewsViewModel
        {
            ServiceId = service.Id,
            ServiceTitle = service.Title,
            ProviderName = service.Provider?.Profile != null
                ? string.Join(" ",
                    new[]
                    {
                        service.Provider.Profile.FirstName,
                        service.Provider.Profile.LastName
                    }.Where(x => !string.IsNullOrWhiteSpace(x)))
                : null,

            AverageRating = averageRating,
            TotalReviews = reviews.Count(),
            RatingDistribution = ratingDistribution,

            Reviews = reviews.Select(r => new ServiceReviewItemViewModel
            {
                ClientName =
                    string.IsNullOrEmpty(r.Client?.Profile?.FirstName)
                        ? r.Client?.UserName ?? "User"
                        : $"{r.Client.Profile.FirstName} {r.Client.Profile.LastName}",

                ClientInitial =
                    r.Client?.Profile?.FirstName?.FirstOrDefault().ToString()
                    ?? r.Client?.UserName?.FirstOrDefault().ToString(),

                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList(),

            CanWriteReview = User.Identity?.IsAuthenticated == true &&
                             userId != null &&
                             service.ProviderId.ToString() != userId
        };

        return View(vm);
    }

    // GET: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        var service = await _reviewService.GetServiceWithProviderAsync(serviceId);
        if (service == null) return NotFound();

        var userId = Guid.Parse(_userManager.GetUserId(User)!);

        if (service.ProviderId == userId)
            return Forbid();

        var existingReview = await _reviewService.GetExistingReviewAsync(serviceId, userId);
        if (existingReview != null)
        {
            TempData["Error"] = "You have already reviewed this service.";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        var booking = await _reviewService.GetCompletedBookingAsync(serviceId, userId);

        var vm = new ServiceReviewsViewModel
        {
            ServiceId = service.Id,
            ServiceTitle = service.Title,
            ProviderName = service.Provider?.Profile != null
                ? $"{service.Provider.Profile.FirstName} {service.Provider.Profile.LastName}"
                : null,
            HasCompletedBooking = booking != null
        };

        return View(vm);
    }

    // POST: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid serviceId, ServiceReviewsViewModel vm)
    {
        var service = await _reviewService.GetServiceWithProviderAsync(serviceId);
        if (service == null) return NotFound();

        var userId = Guid.Parse(_userManager.GetUserId(User)!);

        if (service.ProviderId == userId)
            return Forbid();

        var existingReview = await _reviewService.GetExistingReviewAsync(serviceId, userId);
        if (existingReview != null)
        {
            TempData["Error"] = "You have already reviewed this service.";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        if (ModelState.IsValid)
        {
            await _reviewService.CreateOrUpdateReviewAsync(
                serviceId,
                userId,
                vm.Rating,
                vm.Comment
            );

            TempData["Success"] = "Thank you for your review!";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        return View(vm);
    }
}