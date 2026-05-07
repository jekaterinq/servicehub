using System;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1.Profile;
using App.Application.Services;
using App.Domain.Entities;
using App.Domain.Identity;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Helpers;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ProfileController : ControllerBase
{
    private readonly ProfileService _profileService;
    private readonly UserManager<AppUser> _userManager;

    public ProfileController(ProfileService profileService, UserManager<AppUser> userManager)
    {
        _profileService = profileService;
        _userManager = userManager;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProfileDto>> GetProfile()
    {
        var userId = User.UserId();
        
        var profile = await _profileService.GetUserProfileAsync(userId);
        if (profile == null)
            return NotFound();

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return NotFound();

        var servicesCount = await _profileService.GetUserServicesCountAsync(userId);

        return Ok(new ProfileDto
        {
            Id = profile.Id,
            AppUserId = profile.AppUserId,
            FirstName = profile.FirstName ?? string.Empty,
            LastName = profile.LastName ?? string.Empty,
            Description = profile.Description,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName,
            ServicesCount = servicesCount
        });
    }

    [HttpPut]
    [ProducesResponseType(typeof(ProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProfileDto>> UpdateProfile([FromBody] UpdateProfileDto updateDto)
    {
        var userId = User.UserId();

        var profile = await _profileService.GetUserProfileAsync(userId);
        if (profile == null)
        {
            profile = new Profile
            {
                AppUserId = userId,
                FirstName = updateDto.FirstName,
                LastName = updateDto.LastName,
                Description = updateDto.Description
            };
            await _profileService.UpdateProfileAsync(profile);
        }
        else
        {
            profile.FirstName = updateDto.FirstName;
            profile.LastName = updateDto.LastName;
            profile.Description = updateDto.Description;
            await _profileService.UpdateProfileAsync(profile);
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        var servicesCount = await _profileService.GetUserServicesCountAsync(userId);

        return Ok(new ProfileDto
        {
            Id = profile.Id,
            AppUserId = profile.AppUserId,
            FirstName = profile.FirstName ?? string.Empty,
            LastName = profile.LastName ?? string.Empty,
            Description = profile.Description,
            Email = user?.Email ?? string.Empty,
            UserName = user?.UserName,
            ServicesCount = servicesCount
        });
    }
}