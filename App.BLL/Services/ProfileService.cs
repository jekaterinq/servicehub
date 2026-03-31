using App.Domain;
using Contracts.DAL;

namespace App.BLL.Services;

public class ProfileService
{
    private readonly IUnitOfWork _uow;

    public ProfileService(IUnitOfWork uow)
    {
        _uow = uow;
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
}