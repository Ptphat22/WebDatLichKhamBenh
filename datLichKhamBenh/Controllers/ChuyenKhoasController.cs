using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;

namespace datLichKhamBenh.Controllers
{
    public class ChuyenKhoasController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public ChuyenKhoasController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // GET: ChuyenKhoas
        public async Task<IActionResult> Index()
        {
            return _context.ChuyenKhoa != null ?
                        View(await _context.ChuyenKhoa.ToListAsync()) :
                        Problem("Entity set 'datLichKhamBenhContext.ChuyenKhoa'  is null.");
        }

        // GET: ChuyenKhoas/TraCuu
        public async Task<IActionResult> TraCuu(string searchString)
        {
            if (_context.ChuyenKhoa == null)
            {
                return Problem("Entity set 'datLichKhamBenhContext.ChuyenKhoa' is null.");
            }

            var chuyenKhoas = from c in _context.ChuyenKhoa
                              select c;

            if (!String.IsNullOrEmpty(searchString))
            {
                chuyenKhoas = chuyenKhoas.Where(s => s.TenChuyenKhoa!.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await chuyenKhoas.AsNoTracking().ToListAsync());
        }

        // GET: ChuyenKhoas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.ChuyenKhoa == null)
            {
                return NotFound();
            }

            var chuyenKhoa = await _context.ChuyenKhoa
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chuyenKhoa == null)
            {
                return NotFound();
            }

            return View(chuyenKhoa);
        }

        // GET: ChuyenKhoas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ChuyenKhoas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenChuyenKhoa,MoTa")] ChuyenKhoa chuyenKhoa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chuyenKhoa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chuyenKhoa);
        }

        // GET: ChuyenKhoas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.ChuyenKhoa == null)
            {
                return NotFound();
            }

            var chuyenKhoa = await _context.ChuyenKhoa.FindAsync(id);
            if (chuyenKhoa == null)
            {
                return NotFound();
            }
            return View(chuyenKhoa);
        }

        // POST: ChuyenKhoas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenChuyenKhoa,MoTa")] ChuyenKhoa chuyenKhoa)
        {
            if (id != chuyenKhoa.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chuyenKhoa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChuyenKhoaExists(chuyenKhoa.Id))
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
            return View(chuyenKhoa);
        }

        // GET: ChuyenKhoas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.ChuyenKhoa == null)
            {
                return NotFound();
            }

            var chuyenKhoa = await _context.ChuyenKhoa
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chuyenKhoa == null)
            {
                return NotFound();
            }

            return View(chuyenKhoa);
        }

        // POST: ChuyenKhoas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.ChuyenKhoa == null)
            {
                return Problem("Entity set 'datLichKhamBenhContext.ChuyenKhoa'  is null.");
            }
            var chuyenKhoa = await _context.ChuyenKhoa.FindAsync(id);
            if (chuyenKhoa != null)
            {
                _context.ChuyenKhoa.Remove(chuyenKhoa);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChuyenKhoaExists(int id)
        {
            return (_context.ChuyenKhoa?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}