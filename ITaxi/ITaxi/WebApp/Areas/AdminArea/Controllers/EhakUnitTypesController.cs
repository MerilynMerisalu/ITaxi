using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using App.DAL.EF;
using App.Domain;
using App.BLL;
using App.Contracts.BLL;

namespace WebApp.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class EhakUnitTypesController : Controller
    {
        private readonly IAppBLL _appBLL;

        public EhakUnitTypesController(IAppBLL appBLL)
        {
            _appBLL = appBLL;
        }

        // GET: AdminArea/EhakUnitTypes
        public async Task<IActionResult> Index()
        {
            var res = await _appBLL.EhakUnitTypes.GetAllEhakUnitTypesAsync(noIncludes: false);
            return View(res);
        }

        // GET: AdminArea/EhakUnitTypes/Details/5
        //        public async Task<IActionResult> Details(Guid? id)
        //        {
        //            if (id == null)
        //            {
        //                return NotFound();
        //            }

        //            var ehakUnitType = await _context.EhakUnitTypes
        //                .FirstOrDefaultAsync(m => m.Id == id);
        //            if (ehakUnitType == null)
        //            {
        //                return NotFound();
        //            }

        //            return View(ehakUnitType);
        //        }

        //        // GET: AdminArea/EhakUnitTypes/Create
        //        public IActionResult Create()
        //        {
        //            return View();
        //        }

        //        // POST: AdminArea/EhakUnitTypes/Create
        //        // To protect from overposting attacks, enable the specific properties you want to bind to.
        //        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //        [HttpPost]
        //        [ValidateAntiForgeryToken]
        //        public async Task<IActionResult> Create([Bind("EhakUnitTypeCode,CreatedBy,CreatedAt,UpdatedBy,UpdatedAt,DeletedBy,DeletedAt,DataOrigin,Id,IsDeleted,IsIgnored")] EhakUnitType ehakUnitType)
        //        {
        //            if (ModelState.IsValid)
        //            {
        //                ehakUnitType.Id = Guid.NewGuid();
        //                _context.Add(ehakUnitType);
        //                await _context.SaveChangesAsync();
        //                return RedirectToAction(nameof(Index));
        //            }
        //            return View(ehakUnitType);
        //        }

        //        // GET: AdminArea/EhakUnitTypes/Edit/5
        //        public async Task<IActionResult> Edit(Guid? id)
        //        {
        //            if (id == null)
        //            {
        //                return NotFound();
        //            }

        //            var ehakUnitType = await _context.EhakUnitTypes.FindAsync(id);
        //            if (ehakUnitType == null)
        //            {
        //                return NotFound();
        //            }
        //            return View(ehakUnitType);
        //        }

        //        // POST: AdminArea/EhakUnitTypes/Edit/5
        //        // To protect from overposting attacks, enable the specific properties you want to bind to.
        //        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //        [HttpPost]
        //        [ValidateAntiForgeryToken]
        //        public async Task<IActionResult> Edit(Guid id, [Bind("EhakUnitTypeCode,CreatedBy,CreatedAt,UpdatedBy,UpdatedAt,DeletedBy,DeletedAt,DataOrigin,Id,IsDeleted,IsIgnored")] EhakUnitType ehakUnitType)
        //        {
        //            if (id != ehakUnitType.Id)
        //            {
        //                return NotFound();
        //            }

        //            if (ModelState.IsValid)
        //            {
        //                try
        //                {
        //                    _context.Update(ehakUnitType);
        //                    await _context.SaveChangesAsync();
        //                }
        //                catch (DbUpdateConcurrencyException)
        //                {
        //                    if (!EhakUnitTypeExists(ehakUnitType.Id))
        //                    {
        //                        return NotFound();
        //                    }
        //                    else
        //                    {
        //                        throw;
        //                    }
        //                }
        //                return RedirectToAction(nameof(Index));
        //            }
        //            return View(ehakUnitType);
        //        }

        //        // GET: AdminArea/EhakUnitTypes/Delete/5
        //        public async Task<IActionResult> Delete(Guid? id)
        //        {
        //            if (id == null)
        //            {
        //                return NotFound();
        //            }

        //            var ehakUnitType = await _context.EhakUnitTypes
        //                .FirstOrDefaultAsync(m => m.Id == id);
        //            if (ehakUnitType == null)
        //            {
        //                return NotFound();
        //            }

        //            return View(ehakUnitType);
        //        }

        //        // POST: AdminArea/EhakUnitTypes/Delete/5
        //        [HttpPost, ActionName("Delete")]
        //        [ValidateAntiForgeryToken]
        //        public async Task<IActionResult> DeleteConfirmed(Guid id)
        //        {
        //            var ehakUnitType = await _context.EhakUnitTypes.FindAsync(id);
        //            if (ehakUnitType != null)
        //            {
        //                _context.EhakUnitTypes.Remove(ehakUnitType);
        //            }

        //            await _context.SaveChangesAsync();
        //            return RedirectToAction(nameof(Index));
        //        }

        //        private bool EhakUnitTypeExists(Guid id)
        //        {
        //            return _context.EhakUnitTypes.Any(e => e.Id == id);
        //        }
        //    }

    }
}
