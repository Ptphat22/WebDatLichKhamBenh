using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using Microsoft.AspNetCore.Http;

namespace datLichKhamBenh.Controllers
{
    public class BacSisController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public BacSisController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        private async Task<bool> IsAuthorizedAsync()
        {
            var userSession = HttpContext.Session.GetString("UserSession");
            if (string.IsNullOrEmpty(userSession))
            {
                return false;
            }

            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == userSession);
            if (taiKhoan == null ||
                (!taiKhoan.VaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                 !taiKhoan.VaiTro.Equals("Doctor", StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            return true;
        }

        public async Task<IActionResult> Index(string tuKhoa)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            var query = _context.BacSi.Include(b => b.ChuyenKhoa).Include(b => b.TaiKhoan).AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(b => b.HoTen.Contains(tuKhoa) || b.SoDienThoai.Contains(tuKhoa));
                ViewBag.TuKhoaCu = tuKhoa;
            }

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi
                .Include(b => b.ChuyenKhoa)
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bacSi == null) return NotFound();

            return View(bacSi);
        }

        public async Task<IActionResult> Create()
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ChuyenKhoaId"] = new SelectList(_context.ChuyenKhoa, "Id", "TenChuyenKhoa");
            ViewData["TaiKhoanId"] = new SelectList(_context.TaiKhoan.Where(t => t.VaiTro == "Doctor"), "Id", "TenDangNhap");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,HoTen,SoDienThoai,Email,ChuyenKhoaId,TaiKhoanId")] BacSi bacSi)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            // Loại bỏ kiểm định các trường liên kết dựa theo thông báo lỗi thực tế
            ModelState.Remove("ChuyenKhoa");
            ModelState.Remove("TaiKhoan");
            ModelState.Remove("LichHens");
            ModelState.Remove("LichLamViecs");

            if (ModelState.IsValid)
            {
                _context.Add(bacSi);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ChuyenKhoaId"] = new SelectList(_context.ChuyenKhoa, "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(_context.TaiKhoan.Where(t => t.VaiTro == "Doctor"), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi.FindAsync(id);
            if (bacSi == null) return NotFound();

            ViewData["ChuyenKhoaId"] = new SelectList(_context.ChuyenKhoa, "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(_context.TaiKhoan.Where(t => t.VaiTro == "Doctor"), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HoTen,SoDienThoai,Email,ChuyenKhoaId,TaiKhoanId")] BacSi bacSi)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            if (id != bacSi.Id) return NotFound();

            // Loại bỏ kiểm định các trường liên kết dựa theo thông báo lỗi thực tế
            ModelState.Remove("ChuyenKhoa");
            ModelState.Remove("TaiKhoan");
            ModelState.Remove("LichHens");
            ModelState.Remove("LichLamViecs");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bacSi);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.BacSi.Any(e => e.Id == bacSi.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ChuyenKhoaId"] = new SelectList(_context.ChuyenKhoa, "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(_context.TaiKhoan.Where(t => t.VaiTro == "Doctor"), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi
                .Include(b => b.ChuyenKhoa)
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bacSi == null) return NotFound();

            return View(bacSi);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await IsAuthorizedAsync())
            {
                return RedirectToAction("Index", "Home");
            }

            var bacSi = await _context.BacSi.FindAsync(id);
            if (bacSi != null) _context.BacSi.Remove(bacSi);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}