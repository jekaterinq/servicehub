using App.Domain.Entities;
using App.Domain.Identity;

namespace App.Application.Interfaces;

public interface IUnitOfWork
{
    IRepository<Category> Categories { get; }
    IRepository<Service> Services { get; }
    IRepository<AvailabilitySlot> AvailabilitySlots { get; }
    IRepository<Booking> Bookings { get; }
    IRepository<Review> Reviews { get; }
    IRepository<Profile> Profiles { get; }
    IRepository<AppRefreshToken> RefreshTokens { get; }
    IRepository<Tag> Tags { get; }
    IRepository<ServiceTag> ServiceTags { get; }
    IRepository<Report> Reports { get; }
    IRepository<ReportReason> ReportReasons { get; }
    IRepository<Currency> Currencies { get; }
    IRepository<Country> Countries { get; }
    IRepository<City> Cities { get; }
    
    Task<int> SaveChangesAsync();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    
    // Allow direct SQL execution for entity types
    Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters);
}