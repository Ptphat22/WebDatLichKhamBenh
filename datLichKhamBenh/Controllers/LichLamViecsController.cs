using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using Microsoft.AspNetCore.Authorization;

namespace datLichKhamBenh.Controllers
{
    [Authorize(Roles = "Admin,Doctor")]
    public class LichLamViecsController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public LichLamViecsController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // GET: LichLamViecs
        public async Task<IActionResult> Index()
        {
            var query = _context.LichLamViec
                .Include(l => l.BacSi)
                .ThenInclude(b => b.TaiKhoan)
                .AsQueryable();

            // Nếu người dùng đang đăng nhập là Doctor -> Chỉ lọc lấy lịch của chính Bác sĩ đó
            if (User.IsInRole("Doctor"))
            {
                var username = User.Identity.Name;
                query = query.Where(l => l.BacSi.TaiKhoan.TenDangNhap == username);
            }

            return View(await query.ToListAsync());
        }

        // GET: LichLamViecs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.LichLamViec == null) return NotFound();

            var lichLamViec = await _context.LichLamViec
                .Include(l => l.BacSi)
                .ThenInclude(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (lichLamViec == null) return NotFound();

            // Chống truy cập trái phép qua URL (nếu bác sĩ cố tình gõ id của bác sĩ khác)
            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity.Name)
            {
                return Forbid();
            }

            return View(lichLamViec);
        }

        // GET: LichLamViecs/Create
        public async Task<IActionResult> Create()
        {
            if (User.IsInRole("Doctor"))
            {
                // Nếu là Bác sĩ -> Chỉ cho chọn chính mình trong DropdownList
                var username = User.Identity.Name;
                var currentBacSi = await _context.BacSi
                    .Include(b => b.TaiKhoan)
                    .Where(b => b.TaiKhoan.TenDangNhap == username)
                    .ToListAsync();

                ViewData["BacSiId"] = new SelectList(currentBacSi, "Id", "HoTen");
            }
            else
            {
                // Admin xem toàn bộ
                ViewData["BacSiId"] = new SelectList(await _context.BacSi.ToListAsync(), "Id", "HoTen");
            }

            return View();
        }

        // POST: LichLamViecs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BacSiId,NgayLamViec,KhungGio,TrangThaiSlot")] LichLamViec lichLamViec)
        {
            ModelState.Remove("BacSi");
            ModelState.Remove("LichHens");

            if (ModelState.IsValid)
            {
                _context.Add(lichLamViec);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Doctor"))
            {
                var username = User.Identity.Name;
                var currentBacSi = await _context.BacSi
                    .Include(b => b.TaiKhoan)
                    .Where(b => b.TaiKhoan.TenDangNhap == username)
                    .ToListAsync();

                ViewData["BacSiId"] = new SelectList(currentBacSi, "Id", "HoTen", lichLamViec.BacSiId);
            }
            else
            {
                ViewData["BacSiId"] = new SelectList(await _context.BacSi.ToListAsync(), "Id", "HoTen", lichLamViec.BacSiId);
            }

            return View(lichLamViec);
        }

        // GET: LichLamViecs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.LichLamViec == null) return NotFound();

            var lichLamViec = await _context.LichLamViec
                .Include(l => l.BacSi)
                .ThenInclude(b => b.TaiKhoan)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lichLamViec == null) return NotFound();

            // Khóa không cho bác sĩ sửa lịch của người khác
            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity.Name)
            {
                return Forbid();
            }

            ViewData["BacSiId"] = new SelectList(await _context.BacSi.ToListAsync(), "Id", "HoTen", lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // POST: LichLamViecs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BacSiId,NgayLamViec,KhungGio,TrangThaiSlot")] LichLamViec lichLamViec)
        {
            if (id != lichLamViec.Id) return NotFound();

            ModelState.Remove("BacSi");
            ModelState.Remove("LichHens");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lichLamViec);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.LichLamViec.Any(e => e.Id == lichLamViec.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BacSiId"] = new SelectList(await _context.BacSi.ToListAsync(), "Id", "HoTen", lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // GET: LichLamViecs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.LichLamViec == null) return NotFound();

            var lichLamViec = await _context.LichLamViec
                .Include(l => l.BacSi)
                .ThenInclude(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (lichLamViec == null) return NotFound();

            // Khóa không cho bác sĩ xóa lịch của người khác
            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity.Name)
            {
                return Forbid();
            }

            return View(lichLamViec);
        }

        // POST: LichLamViecs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lichLamViec = await _context.LichLamViec
                .Include(l => l.BacSi)
                .ThenInclude(b => b.TaiKhoan)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lichLamViec != null)
            {
                if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity.Name)
                {
                    return Forbid();
                }

                _context.LichLamViec.Remove(lichLamViec);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}