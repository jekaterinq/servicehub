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
    public class ReportReasonsController : Controller
    {
        private readonly IUnitOfWork _uow;

        public ReportReasonsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: ReportReasons
        public async Task<IActionResult> Index()
        {
            return View(await _uow.ReportReasons.GetAllAsync());
        }

        // GET: ReportReasons/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reason = await _uow.ReportReasons.FirstOrDefaultAsync(r => r.Id == id);
            if (reason == null)
            {
                return NotFound();
            }

            return View(reason);
        }

        // GET: ReportReasons/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ReportReasons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NameEn,NameEt,NameRu,DescriptionEn,DescriptionEt,DescriptionRu,IsActive")] ReportReasonViewModel model)
        {
            if (ModelState.IsValid)
            {
                var reason = new ReportReason
                {
                    Id = Guid.NewGuid(),
                    IsActive = model.IsActive,
                    Name = MapToLangStr(model.NameEn, model.NameEt, model.NameRu),
                    Description = MapToLangStr(model.DescriptionEn, model.DescriptionEt, model.DescriptionRu)
                };
                
                await _uow.ReportReasons.AddAsync(reason);
                await _uow.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: ReportReasons/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reason = await _uow.ReportReasons.GetByIdAsync(id.Value);
            if (reason == null)
            {
                return NotFound();
            }

            var model = new ReportReasonViewModel
            {
                NameEn = reason.Name.Translate("en") ?? "",
                NameEt = reason.Name.Translate("et"),
                NameRu = reason.Name.Translate("ru"),
                DescriptionEn = reason.Description.Translate("en") ?? "",
                DescriptionEt = reason.Description.Translate("et"),
                DescriptionRu = reason.Description.Translate("ru"),
                IsActive = reason.IsActive
            };
            
            ViewData["Id"] = reason.Id;
            return View(model);
        }

        // POST: ReportReasons/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("NameEn,NameEt,NameRu,DescriptionEn,DescriptionEt,DescriptionRu,IsActive")] ReportReasonViewModel model)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var reason = await _uow.ReportReasons.GetByIdAsync(id);
            if (reason == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    reason.IsActive = model.IsActive;
                    reason.Name = MapToLangStr(model.NameEn, model.NameEt, model.NameRu);
                    reason.Description = MapToLangStr(model.DescriptionEn, model.DescriptionEt, model.DescriptionRu);
                    
                    _uow.ReportReasons.Update(reason);
                    await _uow.SaveChangesAsync();
                }
                catch
                {
                    if (!await ReportReasonExists(reason.Id))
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

        // GET: ReportReasons/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reason = await _uow.ReportReasons.FirstOrDefaultAsync(r => r.Id == id);
            if (reason == null)
            {
                return NotFound();
            }

            return View(reason);
        }

        // POST: ReportReasons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var reason = await _uow.ReportReasons.FirstOrDefaultAsync(r => r.Id == id);
            if (reason != null)
            {
                _uow.ReportReasons.Remove(reason);
            }

            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ReportReasonExists(Guid id)
        {
            return (await _uow.ReportReasons.GetByIdAsync(id)) != null;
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
