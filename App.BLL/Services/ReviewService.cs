using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;
using Contracts.DAL.Repositories;

namespace App.BLL.Services;

public class ReviewService
{
    private readonly IUnitOfWork _uow;

    public ReviewService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    #pragma warning disable CS8603
    public async Task<Service?> GetServiceWithProviderAsync(Guid serviceId)
    {
        var services = await _uow.Services.GetAllAsync(
            s => s.Provider!.Profile);
        
        foreach (var s in services)
        {
            if (s.Id == serviceId)
            {
                return s;
            }
        }
        return null;
    }

    public async Task<IEnumerable<Review>> GetServiceReviewsAsync(Guid serviceId)
    {
        var reviews = await _uow.Reviews.FindAsync(
            r => r.ServiceId == serviceId,
            r => r.Client!.Profile);
            
        List<Review> result = new List<Review>();
        foreach (var r in reviews.OrderByDescending(r => r.CreatedAt))
        {
            result.Add(r);
        }
        return result;
    }
    #pragma warning restore CS8603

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

    public async Task<Review?> GetExistingReviewAsync(Guid serviceId, string clientId)
    {
        if (!Guid.TryParse(clientId, out var clientGuid))
        {
            return null;
        }
        var reviews = await _uow.Reviews.FindAsync(r => r.ServiceId == serviceId && r.ClientId == clientGuid);
        return reviews.FirstOrDefault();
    }

    public async Task<bool> HasCompletedBookingAsync(Guid serviceId, string clientId)
    {
        if (!Guid.TryParse(clientId, out var clientGuid))
        {
            return false;
        }
        var bookings = await _uow.Bookings.FindAsync(b => 
            b.ServiceId == serviceId && 
            b.ClientId == clientGuid && 
            b.Status == BookingStatus.Completed);
        return bookings.Any();
    }

    public async Task<Review> CreateReviewAsync(Review review)
    {
        await _uow.Reviews.AddAsync(review);
        await _uow.SaveChangesAsync();
        return review;
    }
}