using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionStages.Data;
using GestionStages.Models;

namespace GestionStages.Controllers
{
    public class OffreStagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OffreStagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OffreStages
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.OffresStages.Include(o => o.Entreprise);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: OffreStages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreStage = await _context.OffresStages
                .Include(o => o.Entreprise)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreStage == null)
            {
                return NotFound();
            }

            return View(offreStage);
        }

        // GET: OffreStages/Create
        public IActionResult Create()
        {
            ViewData["EntrepriseId"] = new SelectList(_context.Entreprises, "Id", "Email");
            return View();
        }

        // POST: OffreStages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titre,Description,EntrepriseId")] OffreStage offreStage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(offreStage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EntrepriseId"] = new SelectList(_context.Entreprises, "Id", "Email", offreStage.EntrepriseId);
            return View(offreStage);
        }

        // GET: OffreStages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreStage = await _context.OffresStages.FindAsync(id);
            if (offreStage == null)
            {
                return NotFound();
            }
            ViewData["EntrepriseId"] = new SelectList(_context.Entreprises, "Id", "Email", offreStage.EntrepriseId);
            return View(offreStage);
        }

        // POST: OffreStages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,EntrepriseId")] OffreStage offreStage)
        {
            if (id != offreStage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(offreStage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OffreStageExists(offreStage.Id))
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
            ViewData["EntrepriseId"] = new SelectList(_context.Entreprises, "Id", "Email", offreStage.EntrepriseId);
            return View(offreStage);
        }

        // GET: OffreStages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreStage = await _context.OffresStages
                .Include(o => o.Entreprise)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreStage == null)
            {
                return NotFound();
            }

            return View(offreStage);
        }

        // POST: OffreStages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var offreStage = await _context.OffresStages.FindAsync(id);
            if (offreStage != null)
            {
                _context.OffresStages.Remove(offreStage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OffreStageExists(int id)
        {
            return _context.OffresStages.Any(e => e.Id == id);
        }
    }
}
