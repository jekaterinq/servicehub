using System.Linq;
using System.Threading.Tasks;
using App.Application.Services;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
public class MyServicesController : Controller
{
    private readonly MyServicesService _myServicesService;
    private readonly UserManager<AppUser> _userManager;
    private readonly TagService _tagService;

    public MyServicesController(MyServicesService myServicesService, UserManager<AppUser> userManager, TagService tagService)
    {
        _myServicesService = myServicesService;
        _userManager = userManager;
        _tagService = tagService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var services = await _myServicesService.GetUserServicesAsync(user.Id);

        var vm = new MyServicesIndexViewModel
        {
            Services = services.Select(s => new MyServiceItemViewModel
            {
                Id = s.Id,
                Title = s.Title ?? "",
                Category = s.Category?.Name?.Translate() ?? "N/A",

                Price = s.Price,
                DurationMinutes = s.DurationMinutes,

                City = s.City?.Name,
                Country = s.Country.Name,

                IsActive = s.IsActive
            }).ToList()
        };

        return View("~/Views/MyOffice/MyServices/Index.cshtml", vm);
    }

    // GET: /MyServices/Create
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var viewModel = await LoadDropdownsForViewModel(new MyServicesViewModel(), user.Id);
        return View("~/Views/MyOffice/MyServices/Create.cshtml", viewModel);
    }

    // POST: /MyServices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MyServicesViewModel viewModel)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            viewModel = await LoadDropdownsForViewModel(viewModel, user.Id);
            return View("~/Views/MyOffice/MyServices/Create.cshtml", viewModel);
        }

        var service = new Service
        {
            Title = viewModel.Title,
            Description = viewModel.Description,
            Price = viewModel.Price,
            CurrencyId = viewModel.CurrencyId,
            CountryId = viewModel.CountryId,
            CityId = viewModel.CityId,
            AddressLine = viewModel.AddressLine,
            DurationMinutes = viewModel.DurationMinutes,
            IsActive = viewModel.IsActive,
            ImageUrl = viewModel.ImageUrl,
            ProviderId = user.Id,
            CategoryId = viewModel.CategoryId
        };

        await _myServicesService.CreateServiceAsync(service, viewModel.Tags);

        TempData["SuccessMessage"] = App.Resources.Views.MyOffice.MyServices.Create.Success;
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

        var service = await _myServicesService.GetServiceAsync(id.Value, user.Id);

        if (service == null)
        {
            return NotFound();
        }

        // Load tags for the service
        var tagsString = await _tagService.GetTagsStringForServiceAsync(service.Id);
        
        var viewModel = new MyServicesViewModel
        {
            Id = service.Id,
            Title = service.Title,
            Description = service.Description,
            Price = service.Price,
            CurrencyId = service.CurrencyId,
            CountryId = service.CountryId,
            CityId = service.CityId,
            AddressLine = service.AddressLine,
            DurationMinutes = service.DurationMinutes,
            IsActive = service.IsActive,
            ImageUrl = service.ImageUrl,
            ProviderId = service.ProviderId,
            CategoryId = service.CategoryId,
            Tags = tagsString
        };

        viewModel = await LoadDropdownsForViewModel(viewModel, user.Id);
        return View("~/Views/MyOffice/MyServices/Edit.cshtml", viewModel);
    }

    // POST: /MyServices/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, MyServicesViewModel viewModel)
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
            viewModel = await LoadDropdownsForViewModel(viewModel, user.Id);
            return View("~/Views/MyOffice/MyServices/Edit.cshtml", viewModel);
        }

        var service = await _myServicesService.GetServiceAsync(id, user.Id);

        if (service == null)
        {
            return NotFound();
        }

        service.Title = viewModel.Title;
        service.Description = viewModel.Description;
        service.Price = viewModel.Price;
        service.CurrencyId = viewModel.CurrencyId;
        service.CountryId = viewModel.CountryId;
        service.CityId = viewModel.CityId;
        service.AddressLine = viewModel.AddressLine;
        service.DurationMinutes = viewModel.DurationMinutes;
        service.IsActive = viewModel.IsActive;
        service.ImageUrl = viewModel.ImageUrl;
        service.CategoryId = viewModel.CategoryId;

        await _myServicesService.UpdateServiceAsync(service, viewModel.Tags);

        TempData["SuccessMessage"] = App.Resources.Views.MyOffice.MyServices.Edit.Success;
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

        var service = await _myServicesService.GetServiceWithCategoryAsync(id.Value, user.Id);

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

        await _myServicesService.DeleteServiceAsync(id, user.Id);

        TempData["SuccessMessage"] = App.Resources.Views.MyOffice.MyServices.Delete.SuccessDelete;
        return RedirectToAction("Index", "MyServices");
    }

    // GET: /MyServices/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index", "Home");

        var service = await _myServicesService.GetServiceWithCategoryAsync(id.Value, user.Id);
        if (service == null) return NotFound();

        var vm = new MyServiceDetailsViewModel
        {
            Id = service.Id,
            Title = service.Title ?? "",
            Description = service.Description ?? "",
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,

            Category = service.Category?.Name?.Translate(),
            City = service.City?.Name,
            Country = service.Country?.Name,

            IsActive = service.IsActive
        };

        return View("~/Views/MyOffice/MyServices/Details.cshtml", vm);
    }

    // API: Get cities by country
    [HttpGet]
    public async Task<IActionResult> GetCities(Guid? countryId)
    {
        var cities = await _myServicesService.GetCitiesAsync(countryId);
        return Json(cities.Select(c => new { id = c.Id, name = c.Name.ToString() }));
    }

    private async Task<MyServicesViewModel> LoadDropdownsForViewModel(MyServicesViewModel viewModel, Guid userId)
    {
        var categories = await _myServicesService.GetCategoriesAsync();
        var currencies = await _myServicesService.GetCurrenciesAsync();
        var countries = await _myServicesService.GetCountriesAsync();
        
        // Get cities - if a country is selected, filter by country; otherwise get all
        var cities = viewModel.CountryId != Guid.Empty
            ? await _myServicesService.GetCitiesAsync(viewModel.CountryId)
            : await _myServicesService.GetCitiesAsync();

        viewModel.Categories = categories
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name.ToString(),
                Selected = c.Id == viewModel.CategoryId
            })
            .ToList();

        viewModel.Currencies = currencies
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.Code} ({c.Symbol})",
                Selected = c.Id == viewModel.CurrencyId
            })
            .ToList();

        viewModel.Countries = countries
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name.ToString(),
                Selected = c.Id == viewModel.CountryId
            })
            .ToList();

        viewModel.Cities = cities
            .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name.ToString(),
                Selected = c.Id == viewModel.CityId
            })
            .ToList();

        return viewModel;
    }
}
