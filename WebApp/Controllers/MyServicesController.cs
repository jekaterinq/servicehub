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

namespace WebApp.Controllers;

[Authorize]
public class MyServicesController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public MyServicesController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /MyServices
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var services = await _context.Services
            .Include(s => s.Category)
            .Where(s => s.ProviderId == user.Id)
            .ToListAsync();

        return View("~/Views/MyOffice/MyServices/Index.cshtml", services);
    }

    // GET: /MyServices/Create
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var viewModel = await LoadCategoriesForViewModel(new ServiceViewModel(), user.Id);
        return View("~/Views/MyOffice/MyServices/Create.cshtml", viewModel);
    }

    // POST: /MyServices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceViewModel viewModel)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            viewModel = await LoadCategoriesForViewModel(viewModel, user.Id);
            return View("~/Views/MyOffice/MyServices/Create.cshtml", viewModel);
        }

        var service = new Service
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            Price = viewModel.Price,
            DurationMinutes = viewModel.DurationMinutes,
            IsActive = viewModel.IsActive,
            ProviderId = user.Id,
            CategoryId = viewModel.CategoryId
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Service created successfully.";
        return RedirectToAction("Index", "MyServices");
    }

    // GET: /MyServices/Edit/5
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == user.Id);

        if (service == null)
        {
            return NotFound();
        }

        var viewModel = new ServiceViewModel
        {
            Id = service.Id,
            Title = service.Title,
            Description = service.Description,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            IsActive = service.IsActive,
            ProviderId = service.ProviderId,
            CategoryId = service.CategoryId
        };

        viewModel = await LoadCategoriesForViewModel(viewModel, user.Id);
        return View("~/Views/MyOffice/MyServices/Edit.cshtml", viewModel);
    }

    // POST: /MyServices/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ServiceViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            viewModel = await LoadCategoriesForViewModel(viewModel, user.Id);
            return View("~/Views/MyOffice/MyServices/Edit.cshtml", viewModel);
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == user.Id);

        if (service == null)
        {
            return NotFound();
        }

        service.Title = viewModel.Title;
        service.Description = viewModel.Description;
        service.Price = viewModel.Price;
        service.DurationMinutes = viewModel.DurationMinutes;
        service.IsActive = viewModel.IsActive;
        service.CategoryId = viewModel.CategoryId;

        _context.Services.Update(service);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Service updated successfully.";
        return RedirectToAction("Index", "MyServices");
    }

    // GET: /MyServices/Delete/5
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var service = await _context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == user.Id);

        if (service == null)
        {
            return NotFound();
        }

        return View("~/Views/MyOffice/MyServices/Delete.cshtml", service);
    }

    // POST: /MyServices/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == user.Id);

        if (service == null)
        {
            return NotFound();
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Service deleted successfully.";
        return RedirectToAction("Index", "MyServices");
    }

    // GET: /MyServices/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var service = await _context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == user.Id);

        if (service == null)
        {
            return NotFound();
        }

        return View("~/Views/MyOffice/MyServices/Details.cshtml", service);
    }

    private async Task<ServiceViewModel> LoadCategoriesForViewModel(ServiceViewModel viewModel, Guid userId)
    {
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .ToListAsync();

        viewModel.Categories = categories
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == viewModel.CategoryId
            })
            .ToList();

        return viewModel;
    }
}
