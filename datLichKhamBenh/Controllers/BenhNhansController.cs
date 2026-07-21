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
    public class BenhNhansController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public BenhNhansController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // GET: BenhNhans
        public async Task<IActionResult> Index()
        {
            var datLichKhamBenhContext = _context.BenhNhan.Include(b => b.TaiKhoan);
            return View(await datLichKhamBenhContext.ToListAsync());
        }

        // GET: BenhNhans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (benhNhan == null)
            {
                return NotFound();
            }

            return View(benhNhan);
        }

        // GET: BenhNhans/Create
        public IActionResult Create()
        {
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "Id");
            return View();
        }

        // POST: BenhNhans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,HoTen,NgaySinh,GioiTinh,SoDienThoai,TaiKhoanId")] BenhNhan benhNhan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(benhNhan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "Id", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // GET: BenhNhans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan.FindAsync(id);
            if (benhNhan == null)
            {
                return NotFound();
            }
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "Id", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // POST: BenhNhans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HoTen,NgaySinh,GioiTinh,SoDienThoai,TaiKhoanId")] BenhNhan benhNhan)
        {
            if (id != benhNhan.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(benhNhan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BenhNhanExists(benhNhan.Id))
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
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "Id", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // GET: BenhNhans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (benhNhan == null)
            {
                return NotFound();
            }

            return View(benhNhan);
        }

        // POST: BenhNhans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.BenhNhan == null)
            {
                return Problem("Entity set 'datLichKhamBenhContext.BenhNhan'  is null.");
            }
            var benhNhan = await _context.BenhNhan.FindAsync(id);
            if (benhNhan != null)
            {
                _context.BenhNhan.Remove(benhNhan);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BenhNhanExists(int id)
        {
          return (_context.BenhNhan?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
