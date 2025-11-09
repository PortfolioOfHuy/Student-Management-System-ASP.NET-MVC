using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagerForTHPT.DAL.Data;
using StudentManagerForTHPT.DAL.Entities;

namespace StudentManagerForTHPT.Web.Controllers
{
    public class ConductsController : Controller
    {
        private readonly AppDbContext _context;

        public ConductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Conducts
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Conducts.Include(c => c.Student);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Conducts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conduct = await _context.Conducts
                .Include(c => c.Student)
                .FirstOrDefaultAsync(m => m.ConductID == id);
            if (conduct == null)
            {
                return NotFound();
            }

            return View(conduct);
        }

        // GET: Conducts/Create
        public IActionResult Create()
        {
            ViewData["StudentID"] = new SelectList(_context.Students, "StudentID", "FullName");
            return View();
        }

        // POST: Conducts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ConductID,StudentID,Semester,SchoolYear,ConductGrade")] Conduct conduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(conduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudentID"] = new SelectList(_context.Students, "StudentID", "FullName", conduct.StudentID);
            return View(conduct);
        }

        // GET: Conducts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conduct = await _context.Conducts.FindAsync(id);
            if (conduct == null)
            {
                return NotFound();
            }
            ViewData["StudentID"] = new SelectList(_context.Students, "StudentID", "FullName", conduct.StudentID);
            return View(conduct);
        }

        // POST: Conducts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConductID,StudentID,Semester,SchoolYear,ConductGrade")] Conduct conduct)
        {
            if (id != conduct.ConductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(conduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConductExists(conduct.ConductID))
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
            ViewData["StudentID"] = new SelectList(_context.Students, "StudentID", "FullName", conduct.StudentID);
            return View(conduct);
        }

        // GET: Conducts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conduct = await _context.Conducts
                .Include(c => c.Student)
                .FirstOrDefaultAsync(m => m.ConductID == id);
            if (conduct == null)
            {
                return NotFound();
            }

            return View(conduct);
        }

        // POST: Conducts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var conduct = await _context.Conducts.FindAsync(id);
            if (conduct != null)
            {
                _context.Conducts.Remove(conduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ConductExists(int id)
        {
            return _context.Conducts.Any(e => e.ConductID == id);
        }
    }
}
