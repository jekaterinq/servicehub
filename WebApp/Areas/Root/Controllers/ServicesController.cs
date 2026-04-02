using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Contracts.DAL;
using App.Domain;
using App.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root")]
    public class ServicesController : Controller
    {
        private readonly IUnitOfWork _uow;

        public ServicesController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: /Root/Services
        public async Task<IActionResult> Index(
            string? searchString,
            string? providerEmail,
            Guid? categoryId,
            bool? isActive)
        {
            var query = _uow.Services.Query()
                .Include(s => s.Category)
                .Include(s => s.Provider)
                .ThenInclude(p => p!.Profile)
                .AsQueryable();

            // Apply filters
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

            var services = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
            var categories = await _uow.Categories.GetAllAsync();
            
            ViewData["Categories"] = categories.ToList();
            ViewData["SearchString"] = searchString;
            ViewData["ProviderEmail"] = providerEmail;
            ViewData["CategoryId"] = categoryId;
            ViewData["IsActive"] = isActive;

            return View(services);
        }

        // GET: /Root/Services/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var service = await _uow.Services.Query()
                .Include(s => s.Category)
                .Include(s => s.Provider)
                .ThenInclude(p => p!.Profile)
                .Include(s => s.Reviews)
                .ThenInclude(r => r.Client)
                .ThenInclude(c => c!.Profile)
                .Include(s => s.ServiceTags)
                .ThenInclude(st => st.Tag)
                .FirstOrDefaultAsync(s => s.Id == id);
                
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
            var service = await _uow.Services.GetByIdAsync(id);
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
            var service = await _uow.Services.GetByIdAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            service.IsActive = IsActive;
            _uow.Services.Update(service);
            await _uow.SaveChangesAsync();

            TempData["Success"] = "Service updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: /Root/Services/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var service = await _uow.Services.Query()
                .Include(s => s.Category)
                .Include(s => s.Provider)
                .ThenInclude(p => p!.Profile)
                .FirstOrDefaultAsync(s => s.Id == id);
                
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
            var service = await _uow.Services.GetByIdAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            if (cascadeBookings)
            {
                // Cancel related bookings before deleting
                var bookings = await _uow.Bookings.FindAsync(b => b.ServiceId == id);
                foreach (var booking in bookings)
                {
                    if (booking.Status != BookingStatus.CancelledByClient && 
                        booking.Status != BookingStatus.CancelledByProvider &&
                        booking.Status != BookingStatus.Completed)
                    {
                        booking.Status = BookingStatus.CancelledByProvider;
                        booking.CancelledAt = DateTime.UtcNow;
                        _uow.Bookings.Update(booking);
                    }
                }
            }

            _uow.Services.Remove(service);
            await _uow.SaveChangesAsync();

            TempData["Success"] = cascadeBookings 
                ? "Service deleted successfully. Related bookings have been cancelled." 
                : "Service deleted successfully.";
            
            return RedirectToAction("Index");
        }

        // POST: /Root/Services/ToggleActive/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(Guid id)
        {
            var service = await _uow.Services.GetByIdAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            service.IsActive = !service.IsActive;
            _uow.Services.Update(service);
            await _uow.SaveChangesAsync();

            TempData["Success"] = service.IsActive 
                ? "Service is now active." 
                : "Service is now inactive.";
            
            return RedirectToAction("Index");
        }
    }
}
