using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Wprawka1.Data;
using Wprawka1.Models;

namespace Wprawka2.Controllers
{
    public class ProjektsController : Controller
    {
        private readonly KontekstBazy _context;

        public ProjektsController(KontekstBazy context)
        {
            _context = context;
        }

        // GET: Projekts
        // optional filtering: search by name, minBudzet
        public async Task<IActionResult> Index(string? searchString, decimal? minBudzet)
        {
            var query = _context.Projekt
                .Include(p => p.Pracownicy)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(p => p.Nazwa.Contains(searchString));
            }

            if (minBudzet.HasValue)
            {
                query = query.Where(p => p.Budzet >= minBudzet.Value);
            }

            var list = await query.OrderBy(p => p.Nazwa).ToListAsync();

            ViewData["SearchString"] = searchString;
            ViewData["MinBudzet"] = minBudzet;

            return View(list);
        }

        // GET: Projekts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var projekt = await _context.Projekt
                .Include(p => p.Pracownicy)
                .FirstOrDefaultAsync(m => m.ProjektId == id);

            if (projekt == null) return NotFound();

            return View(projekt);
        }

        // GET: Projekts/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Pracownicy = await GetPracownicySelectListAsync();
            return View();
        }

        // POST: Projekts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProjektId,Nazwa,Opis,Budzet,DataRozpoczecia,DataZakonczenia")] Projekt projekt, int[] selectedPracownicy)
        {
            if (ModelState.IsValid)
            {
                if (selectedPracownicy != null && selectedPracownicy.Length > 0)
                {
                    projekt.Pracownicy = await _context.Pracownik
                        .Where(r => selectedPracownicy.Contains(r.PracownikId))
                        .ToListAsync();
                }

                _context.Add(projekt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pracownicy = await GetPracownicySelectListAsync();
            return View(projekt);
        }

        // GET: Projekts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var projekt = await _context.Projekt
                .Include(p => p.Pracownicy)
                .FirstOrDefaultAsync(p => p.ProjektId == id);

            if (projekt == null) return NotFound();

            ViewBag.Pracownicy = await GetPracownicySelectListAsync(projekt.Pracownicy?.Select(p => p.PracownikId).ToArray());
            return View(projekt);
        }

        // POST: Projekts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProjektId,Nazwa,Opis,Budzet,DataRozpoczecia,DataZakonczenia")] Projekt projekt, int[] selectedPracownicy)
        {
            if (id != projekt.ProjektId) return NotFound();

            var projektToUpdate = await _context.Projekt
                .Include(p => p.Pracownicy)
                .FirstOrDefaultAsync(p => p.ProjektId == id);

            if (projektToUpdate == null) return NotFound();

            if (await TryUpdateModelAsync(projektToUpdate, "", p => p.Nazwa, p => p.Opis, p => p.Budzet, p => p.DataRozpoczecia, p => p.DataZakonczenia))
            {
                // aktualizuj many-to-many
                projektToUpdate.Pracownicy = selectedPracownicy != null && selectedPracownicy.Length > 0
                    ? await _context.Pracownik.Where(r => selectedPracownicy.Contains(r.PracownikId)).ToListAsync()
                    : new List<Pracownik>();

                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjektExists(projektToUpdate.ProjektId)) return NotFound();
                    throw;
                }
            }

            ViewBag.Pracownicy = await GetPracownicySelectListAsync(selectedPracownicy);
            return View(projektToUpdate);
        }

        // GET: Projekts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var projekt = await _context.Projekt
                .Include(p => p.Pracownicy)
                .FirstOrDefaultAsync(m => m.ProjektId == id);

            if (projekt == null) return NotFound();

            return View(projekt);
        }

        // POST: Projekts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projekt = await _context.Projekt.FindAsync(id);
            if (projekt != null)
            {
                _context.Projekt.Remove(projekt);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProjektExists(int id) => _context.Projekt.Any(e => e.ProjektId == id);

        // pomocnik: przygotuj SelectListItem z pełnym imieniem i nazwiskiem
        private async Task<List<SelectListItem>> GetPracownicySelectListAsync(int[] selected = null)
        {
            var pracownicy = await _context.Pracownik
                .OrderBy(p => p.Nazwisko).ThenBy(p => p.Imie)
                .ToListAsync();

            return pracownicy.Select(p => new SelectListItem
            {
                Value = p.PracownikId.ToString(),
                Text = $"{p.Imie} {p.Nazwisko}",
                Selected = selected != null && selected.Contains(p.PracownikId)
            }).ToList();
        }
    }
}
