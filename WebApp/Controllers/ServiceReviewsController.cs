using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Domain.Identity;

namespace WebApp.Controllers;

[Route("Services/{serviceId}/[controller]")]
public class ServiceReviewsController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public ServiceReviewsController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Services/{serviceId}/Reviews
    [Route("Index")]
    public async Task<IActionResult> Index(Guid serviceId)
    {
        var service = await _context.Services
            .Include(s => s.Provider!)
                .ThenInclude(p => p.Profile)
            .FirstOrDefaultAsync(s => s.Id == serviceId);

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var reviews = await _context.Reviews
            .Include(r => r.Client!)
                .ThenInclude(c => c.Profile)
            .Where(r => r.ServiceId == serviceId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        // Calculate average rating
        var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
        
        ViewData["Service"] = service;
        ViewData["AverageRating"] = Math.Round(averageRating, 1);
        ViewData["TotalReviews"] = reviews.Count;
        
        // Calculate rating distribution
        var ratingDistribution = new int[5];
        foreach (var review in reviews)
        {
            if (review.Rating >= 1 && review.Rating <= 5)
            {
                ratingDistribution[review.Rating - 1]++;
            }
        }
        ViewData["RatingDistribution"] = ratingDistribution;

        return View(reviews);
    }

    // GET: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [Authorize]
    public async Task<IActionResult> Create(Guid serviceId)
    {
        var service = await _context.Services
            .Include(s => s.Provider!)
                .ThenInclude(p => p.Profile)
            .FirstOrDefaultAsync(s => s.Id == serviceId);

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var userId = _userManager.GetUserId(User);
        
        // Check if current user is the provider - providers cannot review their own service
        if (service.ProviderId.ToString() == userId)
        {
            return Forbid();
        }

        // Check if user already reviewed this service
        var existingReview = await _context.Reviews
            .FirstOrDefaultAsync(r => r.ServiceId == serviceId && r.ClientId.ToString() == userId);

        if (existingReview != null)
        {
            TempData["Error"] = "You have already reviewed this service.";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        // Check if user has completed booking for this service
        var hasCompletedBooking = await _context.Bookings
            .AnyAsync(b => b.ServiceId == serviceId 
                && b.ClientId.ToString() == userId 
                && b.Status == BookingStatus.Completed);

        ViewData["Service"] = service;
        ViewData["HasCompletedBooking"] = hasCompletedBooking;

        return View(new Review { ServiceId = serviceId });
    }

    // POST: /Services/{serviceId}/Reviews/Create
    [Route("Create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(Guid serviceId, [Bind("Rating,Comment")] Review review)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == serviceId);

        if (service == null)
        {
            return NotFound("Service not found");
        }

        var userId = _userManager.GetUserId(User);
        
        // Check if current user is the provider
        if (service.ProviderId.ToString() == userId)
        {
            return Forbid();
        }

        // Check if user already reviewed this service
        var existingReview = await _context.Reviews
            .FirstOrDefaultAsync(r => r.ServiceId == serviceId && r.ClientId.ToString() == userId);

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

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thank you for your review!";
            return RedirectToAction(nameof(Index), new { serviceId });
        }

        var serviceWithProvider = await _context.Services
            .Include(s => s.Provider!)
                .ThenInclude(p => p.Profile)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
        
        ViewData["Service"] = serviceWithProvider;
        return View(review);
    }
}