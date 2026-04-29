using App.Domain;
using App.Domain.Identity;
using Contracts.DAL;
using Microsoft.AspNetCore.Identity;

namespace App.BLL.Services;

public class ProfileService
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<AppUser> _userManager;

    public ProfileService(IUnitOfWork uow, UserManager<AppUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<Profile?> GetUserProfileAsync(Guid userId)
    {
        return await _uow.Profiles.FirstOrDefaultAsync(
            p => p.AppUserId == userId,
            p => p.Services!
        );
    }

    public async Task<Profile?> GetProfileByIdAsync(Guid profileId)
    {
        return await _uow.Profiles.GetByIdAsync(profileId);
    }

    public async Task<Profile> GetOrCreateProfileAsync(Guid userId)
    {
        var profile = await _uow.Profiles.FirstOrDefaultAsync(p => p.AppUserId == userId);

        if (profile == null)
        {
            profile = new Profile
            {
                AppUserId = userId,
                FirstName = string.Empty,
                LastName = string.Empty
            };

            await _uow.Profiles.AddAsync(profile);
            await _uow.SaveChangesAsync();
        }

        return profile;
    }

    public async Task UpdateProfileAsync(Profile profile)
    {
        _uow.Profiles.Update(profile);
        await _uow.SaveChangesAsync();
    }

    public async Task<int> GetUserServicesCountAsync(Guid userId)
    {
        return await _uow.Services.CountAsync(s => s.ProviderId == userId);
    }

    /// <summary>
    /// Deletes a user and all their related data (reviews, bookings, profile, services, slots)
    /// </summary>
    public async Task<bool> DeleteUserWithRelatedDataAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        // Delete related reviews where user is client or provider
        var reviews = await _uow.Reviews.FindAsync(r => r.ClientId == userId || r.ProviderId == userId);
        _uow.Reviews.RemoveRange(reviews);

        // Delete related bookings where user is client or provider
        var bookings = await _uow.Bookings.FindAsync(b => b.ClientId == userId || b.ProviderId == userId);
        _uow.Bookings.RemoveRange(bookings);

        // Save changes before deleting user (cascade will handle profile, services, availability slots)
        await _uow.SaveChangesAsync();

        // Delete the user (cascade deletes Profile, Services, AvailabilitySlots via EF Core relationships)
        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}