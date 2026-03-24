using System.Linq;
using System.Threading.Tasks;
using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Controllers;

[Route("Services")]
public class AllServicesController : Controller
{
    private readonly AppDbContext _context;

    public AllServicesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Services or /Services/Index - All services page with pagination
    [Route("Index")]
    [Route("")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 30)
    {
        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 30;
        if (pageSize > 30) pageSize = 30; // Max 30 per page as requested

        // Get total count for pagination
        var totalServices = await _context.Services
            .Where(s => s.IsActive)
            .CountAsync();

        // Calculate pagination values
        var totalPages = (int)System.Math.Ceiling(totalServices / (double)pageSize);
        if (page > totalPages && totalPages > 0) page = totalPages;

        // Get paginated services with related data
        var services = await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Set ViewData for pagination
        ViewData["CurrentPage"] = page;
        ViewData["PageSize"] = pageSize;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalServices"] = totalServices;

        return View(services);
    }

    // GET: /Services/Details/5
    [Route("Details/{id}")]
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .Include(s => s.Category)
            .Include(s => s.Provider!)
                .ThenInclude(u => u.Profile)
            .Include(s => s.Reviews)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
        {
            return NotFound();
        }

        return View(service);
    }
}
