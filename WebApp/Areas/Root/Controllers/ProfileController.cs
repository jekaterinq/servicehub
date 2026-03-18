using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModels;

namespace WebApp.Areas.Root.Controllers;

[Area("Root")]
[Authorize]
public class ProfileController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public ProfileController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var profile = await _context.Profiles
            .FirstOrDefaultAsync(p => p.AppUserId == user.Id);

        if (profile == null)
        {
            // Create a new profile if it doesn't exist
            profile = new Profile
            {
                AppUserId = user.Id,
                FirstName = string.Empty,
                LastName = string.Empty
            };
            _context.Profiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        var viewModel = new ProfileEditViewModel
        {
            Id = profile.Id,
            AppUserId = profile.AppUserId,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Description = profile.Description
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var profile = await _context.Profiles
            .FirstOrDefaultAsync(p => p.Id == viewModel.Id);

        if (profile == null)
        {
            ModelState.AddModelError(string.Empty, "Profile not found.");
            return View(viewModel);
        }

        // Update profile
        profile.FirstName = viewModel.FirstName;
        profile.LastName = viewModel.LastName;
        profile.Description = viewModel.Description;

        _context.Profiles.Update(profile);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Edit));
    }
}
