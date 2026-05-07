namespace App.Application.DTOs.v1.Reviews;

public class ReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    
    public Guid ServiceId { get; set; }
    public string ServiceTitle { get; set; } = default!;
    
    public Guid ClientId { get; set; }
    public string ClientFirstName { get; set; } = default!;
    public string ClientLastName { get; set; } = default!;
    public string? ClientImageUrl { get; set; }
}

public class ReviewListDto
{
    public List<ReviewDto> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public int[] RatingDistribution { get; set; } = new int[5];
}

public class CreateReviewDto
{
    public Guid ServiceId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}