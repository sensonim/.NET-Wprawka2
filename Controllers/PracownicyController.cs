using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Wprawka1.Data;
using Wprawka1.Models;

namespace Wprawka2.Controllers
{
    public class PracownicyController : Controller
    {
        private readonly KontekstBazy _context;
        private readonly ILogger<PracownicyController> _logger;

        public PracownicyController(KontekstBazy context, ILogger<PracownicyController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Pracownicy
        public async Task<IActionResult> Index(string? searchString)
        {
            var query = _context.Pracownik.Include(p => p.Departament).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(p => p.Nazwisko.Contains(searchString) || p.Imie.Contains(searchString));
            }

            return View(await query.ToListAsync());
        }

        // GET: Pracownicy/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pracownik = await _context.Pracownik
                .Include(p => p.Departament)
                .Include(p => p.Projekty)
                .FirstOrDefaultAsync(m => m.PracownikId == id);
            if (pracownik == null) return NotFound();

            return View(pracownik);
        }

        // GET: Pracownicy/Create
        public IActionResult Create()
        {
            ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa");

            ViewData["Projekty"] = new MultiSelectList(_context.Projekt.ToList(), "ProjektId", "Nazwa");
            return View();
        }

        // POST: Pracownicy/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PracownikId,Imie,Nazwisko,Stanowisko,Pensja,DepartamentId")] Pracownik pracownik, int[] wybraneProjekty)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create Pracownik - ModelState invalid. Errors: {Errors}",
                    string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa", pracownik?.DepartamentId);
                return View(pracownik);
            }

            if (wybraneProjekty != null && wybraneProjekty.Length > 0)
            {
                pracownik.Projekty = _context.Projekt.Where(p => wybraneProjekty.Contains(p.ProjektId)).ToList();
            }

            try
            {
                _context.Add(pracownik);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas zapisu Pracownik");
                ModelState.AddModelError(string.Empty, "Wystąpił błąd zapisu do bazy.");
                ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa", pracownik.DepartamentId);
                return View(pracownik);
            }
        }

        // GET: Pracownicy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pracownik = await _context.Pracownik
                .Include(p => p.Projekty)
                .FirstOrDefaultAsync(p => p.PracownikId == id);

            if (pracownik == null) return NotFound();

            ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa", pracownik.DepartamentId);

            var wybraneIds = pracownik.Projekty.Select(p => p.ProjektId).ToList();
            ViewData["Projekty"] = new MultiSelectList(_context.Projekt.ToList(), "ProjektId", "Nazwa", wybraneIds);

            return View(pracownik);
        }

        // POST: Pracownicy/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PracownikId,Imie,Nazwisko,Stanowisko,Pensja,DepartamentId")] Pracownik pracownik, int[] wybraneProjekty)
        {
            if (id != pracownik.PracownikId) return NotFound();

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Edit Pracownik - ModelState invalid. Errors: {Errors}",
                    string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa", pracownik.DepartamentId);
                return View(pracownik);
            }

            try
            {
                var pracownikZBazy = await _context.Pracownik
                    .Include(p => p.Projekty)
                    .FirstOrDefaultAsync(p => p.PracownikId == id);


                _context.Entry(pracownikZBazy).CurrentValues.SetValues(pracownik);


                pracownikZBazy.Projekty.Clear();
                if (wybraneProjekty != null && wybraneProjekty.Length > 0)
                {
                    pracownikZBazy.Projekty = _context.Projekt.Where(p => wybraneProjekty.Contains(p.ProjektId)).ToList();
                }


                //_context.Update(pracownik);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PracownikExists(pracownik.PracownikId)) return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas edycji Pracownik");
                ModelState.AddModelError(string.Empty, "Wystąpił błąd zapisu do bazy.");
                ViewData["DepartamentId"] = new SelectList(_context.Departament.OrderBy(d => d.Nazwa).ToList(), "DepartamentId", "Nazwa", pracownik.DepartamentId);
                return View(pracownik);
            }
        }

        // GET: Pracownicy/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pracownik = await _context.Pracownik
                .Include(p => p.Departament)
                .FirstOrDefaultAsync(m => m.PracownikId == id);
            if (pracownik == null) return NotFound();

            return View(pracownik);
        }

        // POST: Pracownicy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pracownik = await _context.Pracownik.FindAsync(id);
            if (pracownik != null)
            {
                _context.Pracownik.Remove(pracownik);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PracownikExists(int id) => _context.Pracownik.Any(e => e.PracownikId == id);
    }
}
