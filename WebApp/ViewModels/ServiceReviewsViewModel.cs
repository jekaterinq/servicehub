namespace WebApp.ViewModels;

public class ServiceReviewsViewModel
{
    public Guid ServiceId { get; set; }
    public string ServiceTitle { get; set; } = default!;
    public string? ProviderName { get; set; }

    // INDEX
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public int[] RatingDistribution { get; set; } = new int[5];
    public List<ServiceReviewItemViewModel> Reviews { get; set; } = new();

    // CREATE
    public bool HasCompletedBooking { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public bool CanWriteReview { get; set; }
}

public class ServiceReviewItemViewModel
{
    public string ClientName { get; set; } = default!;
    public string? ClientInitial { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}