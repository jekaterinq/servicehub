using System;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using App.BLL.Services;
using App.Domain.Identity;
using Contracts.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApp.Areas.Root.ViewModels;

namespace WebApp.Areas.Root.Controllers;

[Area("Root")]
[Authorize(Roles = "root,admin")]
public class UsersController : Controller
{
    private readonly ILogger<UsersController> _logger;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly ProfileService _profileService;


    public UsersController(ILogger<UsersController> logger, UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager, ProfileService profileService)
    {
        _logger = logger;
        _userManager = userManager;
        _roleManager = roleManager;
        _profileService = profileService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _userManager.Users.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => 
                u.UserName!.ToLower().Contains(search.ToLower()) || 
                u.Email!.ToLower().Contains(search.ToLower()));
        }
        
        var res = await query.OrderBy(u => u.Email).ToListAsync();
        var viewModel = new UsersIndexViewModel
        {
            Users = res,
            Search = search
        };
        return View(viewModel);
    }

    public async Task<IActionResult> RoleRemove(Guid userId, string role)
    {
        if (userId.ToString() == _userManager.GetUserId(User))
            return Forbid();
        
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return RedirectToAction("Index", new { error = "User Not Found" });
        }

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        if (result.Succeeded)
        {
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index", new { error = result.Errors.Select(e => e.Description).First() });
    }

    public async Task<IActionResult> RoleAdd(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return RedirectToAction("Index", new { error = "User Not Found" });
        }

        var result = await _userManager.AddToRoleAsync(user, role);
        if (result.Succeeded)
        {
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index", new { error = result.Errors.Select(e => e.Description).First() });
    }

    public async Task<IActionResult> PasswordLink(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return RedirectToAction("Index", new { error = "User Not Found" });
        }
        
        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = Url.Page(
            "/Account/ResetPassword",
            pageHandler: null,
            values: new { area = "Identity", code },
            protocol: Request.Scheme);


        var url = HtmlEncoder.Default.Encode(callbackUrl!);

        var vm = new PasswordLinkViewModel()
        {
            AppUser = user,
            PasswordLink = url,
        };

        return View(vm);
    }

    // GET: Users/Delete/5
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id.ToString() == _userManager.GetUserId(User))
            return Forbid();
        
        if (id == null)
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id.Value.ToString());
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // POST: Users/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var success = await _profileService.DeleteUserWithRelatedDataAsync(id);
        if (!success)
        {
            return RedirectToAction("Index", new { error = "User not found or could not be deleted." });
        }

        return RedirectToAction(nameof(Index));
    }

}