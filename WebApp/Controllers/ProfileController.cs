using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class ProfileController : Controller
{
    private readonly ProfileService _profileService;
    private readonly UserManager<AppUser> _userManager;

    public ProfileController(ProfileService profileService, UserManager<AppUser> userManager)
    {
        _profileService = profileService;
        _userManager = userManager;
    }

    // GET: /Profile or /Profile/Index - My Office
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        await _profileService.GetOrCreateProfileAsync(user.Id);

        var servicesCount = await _profileService.GetUserServicesCountAsync(user.Id);

        ViewData["ServicesCount"] = servicesCount;
        
        return View("~/Views/MyOffice/Index.cshtml");
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var profile = await _profileService.GetUserProfileAsync(user.Id);

        if (profile == null)
        {
            profile = await _profileService.GetOrCreateProfileAsync(user.Id);
        }

        var viewModel = new ProfileEditViewModel
        {
            Id = profile.Id,
            AppUserId = profile.AppUserId,
            Username = user.UserName ?? string.Empty,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Description = profile.Description
        };

        return View("~/Views/MyOffice/Profile/Edit.cshtml", viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/MyOffice/Profile/Edit.cshtml", viewModel);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var profile = await _profileService.GetProfileByIdAsync(viewModel.Id);

        if (profile == null)
        {
            ModelState.AddModelError(string.Empty, "Profile not found.");
            return View(viewModel);
        }

        // 🔐 SECURITY: Verify user can only edit their own profile
        if (profile.AppUserId != user.Id)
        {
            return Forbid();
        }

        // Update profile
        profile.FirstName = viewModel.FirstName;
        profile.LastName = viewModel.LastName;
        profile.Description = viewModel.Description;

        await _profileService.UpdateProfileAsync(profile);
        
        // Update username if changed
        if (!string.Equals(user.UserName, viewModel.Username, StringComparison.OrdinalIgnoreCase))
        {
            var result = await _userManager.SetUserNameAsync(user, viewModel.Username);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View("~/Views/MyOffice/Profile/Edit.cshtml", viewModel);
            }
        }

        TempData["SuccessMessage"] = "Profile updated successfully.";
        return RedirectToAction("Edit", "Profile");
    }
}
