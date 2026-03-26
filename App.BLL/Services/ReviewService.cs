using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class ReviewService
{
    private readonly AppDbContext _context;

    public ReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Service?> GetServiceWithProviderAsync(Guid serviceId)
    {
        return await _context.Services
            .Include(s => s.Provider!)
                .ThenInclude(p => p.Profile)
            .FirstOrDefaultAsync(s => s.Id == serviceId);
    }

    public async Task<IEnumerable<Review>> GetServiceReviewsAsync(Guid serviceId)
    {
        return await _context.Reviews
            .Include(r => r.Client!)
                .ThenInclude(c => c.Profile)
            .Where(r => r.ServiceId == serviceId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public static (double Average, int[] Distribution) CalculateRatingStats(IEnumerable<Review> reviews)
    {
        var reviewList = reviews.ToList();
        var averageRating = reviewList.Any() ? reviewList.Average(r => r.Rating) : 0;

        var ratingDistribution = new int[5];
        foreach (var review in reviewList)
        {
            if (review.Rating >= 1 && review.Rating <= 5)
            {
                ratingDistribution[review.Rating - 1]++;
            }
        }

        return (Math.Round(averageRating, 1), ratingDistribution);
    }

    public async Task<Review?> GetExistingReviewAsync(Guid serviceId, string userId)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(r => r.ServiceId == serviceId && r.ClientId.ToString() == userId);
    }

    public async Task<bool> HasCompletedBookingAsync(Guid serviceId, string userId)
    {
        return await _context.Bookings
            .AnyAsync(b => b.ServiceId == serviceId
                && b.ClientId.ToString() == userId
                && b.Status == BookingStatus.Completed);
    }

    public async Task<Review> CreateReviewAsync(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        return review;
    }
}