using App.Domain;
using App.Domain.Enums;
using Contracts.DAL;

namespace App.BLL.Services;

public class ReviewService
{
    private readonly IUnitOfWork _uow;

    public ReviewService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // 🔹 Сервис с провайдером
    public async Task<Service?> GetServiceWithProviderAsync(Guid serviceId)
    {
        return await _uow.Services.FirstOrDefaultAsync(
            s => s.Id == serviceId,
            s => s.Provider!.Profile!
        );
    }

    // 🔹 Все отзывы сервиса
    public async Task<IEnumerable<Review>> GetServiceReviewsAsync(Guid serviceId)
    {
        var reviews = await _uow.Reviews.GetAllAsync(
            r => r.ServiceId == serviceId,
            r => r.Client!.Profile!
        );

        return reviews.OrderByDescending(r => r.CreatedAt);
    }

    // 🔹 Проверка существующего отзыва
    public async Task<Review?> GetExistingReviewAsync(Guid serviceId, Guid clientId)
    {
        return await _uow.Reviews.FirstOrDefaultAsync(
            r => r.ServiceId == serviceId && r.ClientId == clientId
        );
    }

    // 🔹 Проверка, был ли booking
    public async Task<Booking?> GetCompletedBookingAsync(Guid serviceId, Guid clientId)
    {
        return await _uow.Bookings.FirstOrDefaultAsync(b =>
            b.ServiceId == serviceId &&
            b.ClientId == clientId &&
            b.Status == BookingStatus.Completed
        );
    }

    // 🔥 UPSERT (главный метод)
    public async Task<Review> CreateOrUpdateReviewAsync(
        Guid serviceId,
        Guid clientId,
        int rating,
        string? comment)
    {
        // проверка booking
        var booking = await GetCompletedBookingAsync(serviceId, clientId);
        if (booking == null)
            throw new Exception("User has not completed this service");

        var existing = await GetExistingReviewAsync(serviceId, clientId);

        if (existing != null)
        {
            // update
            existing.Rating = rating;
            existing.Comment = comment;
            existing.UpdatedAt = DateTime.UtcNow;

            _uow.Reviews.Update(existing);
            await _uow.SaveChangesAsync();

            return existing;
        }

        // Получаем сервис для получения ProviderId
        var service = await GetServiceWithProviderAsync(serviceId);
        if (service == null || service.ProviderId == Guid.Empty)
            throw new Exception("Service or provider not found");

        // create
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

    // 🔹 Статистика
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