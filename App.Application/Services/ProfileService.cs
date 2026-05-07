using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace App.Application.Services;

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
    
    public async Task<bool> DeleteUserWithRelatedDataAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        var reviews = await _uow.Reviews.FindAsync(r => r.ClientId == userId || r.ProviderId == userId);
        _uow.Reviews.RemoveRange(reviews);

        var bookings = await _uow.Bookings.FindAsync(b => b.ClientId == userId || b.ProviderId == userId);
        _uow.Bookings.RemoveRange(bookings);

        await _uow.SaveChangesAsync();

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }
}