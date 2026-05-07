using System;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1;
using App.Application.DTOs.v1.Reviews;
using App.Application.Services;
using App.Application.Mappers;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Helpers;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly ReviewService _reviewService;

    public ReviewsController(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("service/{serviceId}")]
    [ProducesResponseType(typeof(ReviewListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReviewListDto>> GetServiceReviews(Guid serviceId)
    {
        var reviews = await _reviewService.GetServiceReviewsAsync(serviceId);
        
        var (average, distribution) = ReviewService.CalculateRatingStats(reviews);

         var reviewDtos = reviews.Select(ReviewMapper.ToDto).Where(x => x != null).ToList()!;

        return Ok(new ReviewListDto
        {
            Reviews = reviewDtos,
            AverageRating = average,
            RatingDistribution = distribution
        });
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReviewDto>> CreateReview([FromBody] CreateReviewDto createDto)
    {
        if (createDto.Rating < 1 || createDto.Rating > 5)
            return BadRequest(new Message("Rating must be between 1 and 5"));

        var userId = User.UserId();

        try
        {
            var review = await _reviewService.CreateOrUpdateReviewAsync(
                createDto.ServiceId,
                userId,
                createDto.Rating,
                createDto.Comment);

            var reviews = await _reviewService.GetServiceReviewsAsync(createDto.ServiceId);
            var createdReview = reviews.FirstOrDefault(r => r.Id == review.Id);

             if (createdReview == null)
                 return CreatedAtAction(nameof(GetServiceReviews), new { serviceId = createDto.ServiceId }, ReviewMapper.ToDto(review));

             return CreatedAtAction(nameof(GetServiceReviews), new { serviceId = createDto.ServiceId }, ReviewMapper.ToDto(createdReview));
        }
        catch (Exception)
        {
            // Log error internally, don't expose details
            return BadRequest(new Message("Failed to create review. Please try again."));
        }
    }
}