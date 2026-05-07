using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using App.Application.Services;
using App.Domain;
using App.Domain.Enums;
using WebApp.Areas.Root.ViewModels;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root, admin")]
    public class ServicesController : Controller
    {
        private readonly ServiceService _serviceService;

        public ServicesController(ServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        // GET: /Root/Services
        public async Task<IActionResult> Index(
            string? searchString,
            string? providerEmail,
            Guid? categoryId,
            bool? isActive)
        {
            var services = await _serviceService.GetAllServicesWithDetailsAsync();

            // Apply filters in memory (for admin panel, dataset is typically manageable)
            var query = services.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                var s = searchString.ToLower();
                query = query.Where(x => 
                    x.Title!.ToLower().Contains(s) ||
                    (x.Description != null && x.Description.ToLower().Contains(s)));
            }

            if (!string.IsNullOrEmpty(providerEmail))
            {
                var pe = providerEmail.ToLower();
                query = query.Where(x => 
                    x.Provider != null && x.Provider.UserName != null && 
                    x.Provider.UserName.ToLower().Contains(pe));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            var filteredServices = await Task.FromResult(query.OrderByDescending(x => x.CreatedAt).ToList());
            var categories = await _serviceService.GetCategoriesAsync();
            
            var viewModel = new ServicesIndexViewModel
            {
                Services = filteredServices,
                Categories = categories.ToList(),
                SearchString = searchString,
                ProviderEmail = providerEmail,
                CategoryId = categoryId,
                IsActive = isActive
            };

            return View(viewModel);
        }

        // GET: /Root/Services/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var service = await _serviceService.GetServiceWithDetailsAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // GET: /Root/Services/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var service = await _serviceService.GetServiceWithDetailsAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: /Root/Services/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, bool IsActive)
        {
            var success = await _serviceService.AdminToggleActiveAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Service updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: /Root/Services/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var service = await _serviceService.GetServiceWithDetailsAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: /Root/Services/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id, bool cascadeBookings = false)
        {
            // Note: cascadeBookings parameter is kept for UI compatibility but not used in admin delete
            // Admin delete always cancels active bookings (not full cascade delete)
            var success = await _serviceService.AdminDeleteServiceAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Service deleted successfully. Related bookings have been cancelled.";
            return RedirectToAction("Index");
        }

        // POST: /Root/Services/ToggleActive/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(Guid id)
        {
            var success = await _serviceService.AdminToggleActiveAsync(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Success"] = "Service status toggled successfully.";
            return RedirectToAction("Index");
        }
    }
}
