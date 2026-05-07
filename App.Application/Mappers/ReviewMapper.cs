using App.Application.DTOs.v1.Reviews;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class ReviewMapper
    {
        public static ReviewDto ToDto(Review review)
        {
            
            return new ReviewDto
            {
                Id = review.Id,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                RespondedAt = review.RespondedAt,
                ServiceId = review.ServiceId,
                ServiceTitle = review.Service?.Title ?? string.Empty,
                ClientId = review.ClientId,
                ClientFirstName = review.Client?.Profile?.FirstName ?? string.Empty,
                ClientLastName = review.Client?.Profile?.LastName ?? string.Empty,
                ClientImageUrl = null
            };
        }
    }
}