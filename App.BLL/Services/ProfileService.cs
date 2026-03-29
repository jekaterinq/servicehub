using System;
using System.Linq;
using System.Threading.Tasks;
using App.Domain;
using Contracts.DAL;
using Contracts.DAL.Repositories;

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
        var profiles = await _uow.Profiles.FindAsync(p => p.AppUserId == userId, p => p.Services!);
        return profiles.FirstOrDefault();
    }

    public async Task<Profile?> GetProfileByIdAsync(Guid profileId)
    {
        return await _uow.Profiles.GetByIdAsync(profileId);
    }

    public async Task<Profile> GetOrCreateProfileAsync(Guid userId)
    {
        var profiles = await _uow.Profiles.FindAsync(p => p.AppUserId == userId);
        var profile = profiles.FirstOrDefault();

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
        var services = await _uow.Services.FindAsync(s => s.ProviderId == userId);
        return services.Count();
    }
}