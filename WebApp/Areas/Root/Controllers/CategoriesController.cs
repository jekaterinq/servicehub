using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Contracts.DAL;
using App.Domain;
using WebApp.Areas.Root.ViewModels;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root")]
    [Authorize(Roles = "admin")]
    public class CategoriesController : Controller
    {
        private readonly IUnitOfWork _uow;

        public CategoriesController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            return View(await _uow.Categories.GetAllAsync());
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NameEn,NameEt,NameRu,DescriptionEn,DescriptionEt,DescriptionRu,Slug,IsActive")] CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                var category = new Category
                {
                    Id = Guid.NewGuid(),
                    Slug = model.Slug,
                    IsActive = model.IsActive,
                    Name = MapToLangStr(model.NameEn, model.NameEt, model.NameRu),
                    Description = MapToLangStr(model.DescriptionEn, model.DescriptionEt, model.DescriptionRu)
                };
                
                await _uow.Categories.AddAsync(category);
                await _uow.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _uow.Categories.GetByIdAsync(id.Value);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryViewModel
            {
                NameEn = category.Name.Translate("en") ?? "",
                NameEt = category.Name.Translate("et"),
                NameRu = category.Name.Translate("ru"),
                DescriptionEn = category.Description.Translate("en") ?? "",
                DescriptionEt = category.Description.Translate("et"),
                DescriptionRu = category.Description.Translate("ru"),
                Slug = category.Slug,
                IsActive = category.IsActive
            };
            
            ViewData["Id"] = category.Id;
            return View(model);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("NameEn,NameEt,NameRu,DescriptionEn,DescriptionEt,DescriptionRu,Slug,IsActive")] CategoryViewModel model)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var category = await _uow.Categories.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    category.Slug = model.Slug;
                    category.IsActive = model.IsActive;
                    category.Name = MapToLangStr(model.NameEn, model.NameEt, model.NameRu);
                    category.Description = MapToLangStr(model.DescriptionEn, model.DescriptionEt, model.DescriptionRu);
                    
                    _uow.Categories.Update(category);
                    await _uow.SaveChangesAsync();
                }
                catch
                {
                    if (!await CategoryExists(category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var category = await _uow.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                _uow.Categories.Remove(category);
            }

            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CategoryExists(Guid id)
        {
            return (await _uow.Categories.GetByIdAsync(id)) != null;
        }

        private static LangStr MapToLangStr(string nameEn, string? nameEt, string? nameRu)
        {
            var lang = new LangStr(nameEn, "en");

            if (!string.IsNullOrWhiteSpace(nameEt))
                lang.SetTranslation(nameEt, "et");

            if (!string.IsNullOrWhiteSpace(nameRu))
                lang.SetTranslation(nameRu, "ru");

            return lang;
        }
    }
}
