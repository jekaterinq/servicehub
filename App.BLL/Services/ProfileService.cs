using System;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace App.BLL.Services;

public class ProfileService
{
    private readonly AppDbContext _context;

    public ProfileService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Profile?> GetUserProfileAsync(Guid userId)
    {
        return await _context.Profiles
            .Include(p => p.Services)
            .FirstOrDefaultAsync(p => p.AppUserId == userId);
    }

    public async Task<Profile?> GetProfileByIdAsync(Guid profileId)
    {
        return await _context.Profiles
            .FirstOrDefaultAsync(p => p.Id == profileId);
    }

    public async Task<Profile> GetOrCreateProfileAsync(Guid userId)
    {
        var profile = await _context.Profiles
            .FirstOrDefaultAsync(p => p.AppUserId == userId);

        if (profile == null)
        {
            profile = new Profile
            {
                AppUserId = userId,
                FirstName = string.Empty,
                LastName = string.Empty
            };
            _context.Profiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        return profile;
    }

    public async Task<int> GetUserServicesCountAsync(Guid userId)
    {
        return await _context.Services
            .CountAsync(s => s.ProviderId == userId);
    }

    public async Task UpdateProfileAsync(Profile profile)
    {
        _context.Profiles.Update(profile);
        await _context.SaveChangesAsync();
    }
}