using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Enums;

namespace App.Application.Services;

public class ReviewService
{
    private readonly IUnitOfWork _uow;

    public ReviewService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Service?> GetServiceWithProviderAsync(Guid serviceId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId,
            s => s.Provider!.Profile!
        );
    }

    public async Task<IEnumerable<Review>> GetServiceReviewsAsync(Guid serviceId)
    {
        var reviews = await _uow.Reviews.GetAllAsync(
            r => r.ServiceId == serviceId,
            r => r.Client!.Profile!
        );

        return reviews.OrderByDescending(r => r.CreatedAt);
    }

    public async Task<Review?> GetExistingReviewAsync(Guid serviceId, Guid clientId)
    {
        return await _uow.Reviews.FirstOrDefaultAsync(
            r => r.ServiceId == serviceId && r.ClientId == clientId
        );
    }

    public async Task<Booking?> GetCompletedBookingAsync(Guid serviceId, Guid clientId)
    {
        return await _uow.Bookings.FirstOrDefaultAsync(b =>
            b.ServiceId == serviceId &&
            b.ClientId == clientId &&
            b.Status == BookingStatus.Completed
        );
    }

    public async Task<Review> CreateOrUpdateReviewAsync(
        Guid serviceId,
        Guid clientId,
        int rating,
        string? comment)
    {
        var booking = await GetCompletedBookingAsync(serviceId, clientId);
        if (booking == null)
            throw new Exception("User has not completed this service");

        var existing = await GetExistingReviewAsync(serviceId, clientId);

        if (existing != null)
        {
            existing.Rating = rating;
            existing.Comment = comment;
            existing.UpdatedAt = DateTime.UtcNow;

            _uow.Reviews.Update(existing);
            await _uow.SaveChangesAsync();

            return existing;
        }

        var service = await GetServiceWithProviderAsync(serviceId);
        if (service == null || service.ProviderId == Guid.Empty)
            throw new Exception("Service or provider not found");

        var review = new Review
        {
            Id = Guid.NewGuid(),
            ServiceId = serviceId,
            ClientId = clientId,
            ProviderId = service.ProviderId,
            BookingId = booking.Id,
            Rating = rating,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Reviews.AddAsync(review);
        await _uow.SaveChangesAsync();

        return review;
    }

    public static (double Average, int[] Distribution) CalculateRatingStats(IEnumerable<Review> reviews)
    {
        var reviewList = reviews.ToList();
        var average = reviewList.Any() ? reviewList.Average(r => r.Rating) : 0;

        var distribution = new int[5];
        foreach (var r in reviewList)
        {
            if (r.Rating >= 1 && r.Rating <= 5)
            {
                distribution[r.Rating - 1]++;
            }
        }

        return (Math.Round(average, 1), distribution);
    }
}