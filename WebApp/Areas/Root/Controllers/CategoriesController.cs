using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using App.Application.Services;
using App.Domain;
using App.Domain.Entities;
using WebApp.Areas.Root.ViewModels;

namespace WebApp.Areas.Root.Controllers
{
    [Area("Root")]
    [Authorize(Roles = "root, admin")]
    public class CategoriesController : Controller
    {
        private readonly CategoryService _categoryService;

        public CategoriesController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            return View(await _categoryService.GetAllAsync());
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _categoryService.GetByIdAsync(id.Value);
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
                
                await _categoryService.AddAsync(category);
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

            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryViewModel
            {
                Id = category.Id,
                NameEn = category.Name.Translate("en") ?? "",
                NameEt = category.Name.Translate("et"),
                NameRu = category.Name.Translate("ru"),
                DescriptionEn = category.Description.Translate("en") ?? "",
                DescriptionEt = category.Description.Translate("et"),
                DescriptionRu = category.Description.Translate("ru"),
                Slug = category.Slug,
                IsActive = category.IsActive
            };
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

            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                category.Slug = model.Slug;
                category.IsActive = model.IsActive;
                category.Name = MapToLangStr(model.NameEn, model.NameEt, model.NameRu);
                category.Description = MapToLangStr(model.DescriptionEn, model.DescriptionEt, model.DescriptionRu);
                
                await _categoryService.UpdateAsync(category);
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

            var category = await _categoryService.GetByIdAsync(id.Value);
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
            await _categoryService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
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
