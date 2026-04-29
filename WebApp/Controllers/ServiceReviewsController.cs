using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using App.Domain.Identity;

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

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var reviews = await _reviewService.GetServiceReviewsAsync(serviceId);

        // Calculate average rating and distribution
        var (averageRating, ratingDistribution) = ReviewService.CalculateRatingStats(reviews);
        
        ViewData["Service"] = service;
        ViewData["AverageRating"] = averageRating;
        ViewData["TotalReviews"] = reviews.Count();
        ViewData["RatingDistribution"] = ratingDistribution;

        return View(reviews);
    }

    // GET: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        var service = await _reviewService.GetServiceWithProviderAsync(serviceId);

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var userId = _userManager.GetUserId(User);
        
        // Check if current user is the provider - providers cannot review their own service
        if (service.ProviderId == Guid.Parse(userId!))
        {
            return Forbid();
        }

        // Check if user already reviewed this service
        var existingReview = await _reviewService.GetExistingReviewAsync(serviceId, Guid.Parse(userId!));

        if (existingReview != null)
        {
            TempData["Error"] = "You have already reviewed this service.";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        // Check if user has completed booking for this service
        var booking = await _reviewService.GetCompletedBookingAsync(serviceId, Guid.Parse(userId!));

        ViewData["Service"] = service;
        ViewData["HasCompletedBooking"] = booking != null;

        return View(new Review { ServiceId = serviceId });
    }

    // POST: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(Guid serviceId, [Bind("Rating,Comment")] Review review)
    {
        var service = await _reviewService.GetServiceWithProviderAsync(serviceId);

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var userId = _userManager.GetUserId(User);
        
        // Check if current user is the provider
        if (service.ProviderId == Guid.Parse(userId!))
        {
            return Forbid();
        }

        // Check if user already reviewed this service
        var existingReview = await _reviewService.GetExistingReviewAsync(serviceId, Guid.Parse(userId!));

        if (existingReview != null)
        {
            TempData["Error"] = "You have already reviewed this service.";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        if (ModelState.IsValid)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            review.Id = Guid.NewGuid();
            review.ServiceId = serviceId;
            review.ProviderId = service.ProviderId;
            review.ClientId = Guid.Parse(userId);
            review.CreatedAt = DateTime.UtcNow;

            await _reviewService.CreateOrUpdateReviewAsync(serviceId, Guid.Parse(userId!), review.Rating, review.Comment);

            TempData["Success"] = "Thank you for your review!";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        var serviceWithProvider = await _reviewService.GetServiceWithProviderAsync(serviceId);
        
        ViewData["Service"] = serviceWithProvider;
        return View(review);
    }
}