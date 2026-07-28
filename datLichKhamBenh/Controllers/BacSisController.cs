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
    // Cấu hình phân quyền chuẩn Cookie: Cho phép Admin và Doctor truy cập
    [Authorize(Roles = "Admin,Doctor")]
    public class BacSisController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public BacSisController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // GET: BacSis
        public async Task<IActionResult> Index(string tuKhoa)
        {
            var query = _context.BacSi.Include(b => b.ChuyenKhoa).Include(b => b.TaiKhoan).AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(b => b.HoTen.Contains(tuKhoa) || b.SoDienThoai.Contains(tuKhoa));
                ViewBag.TuKhoaCu = tuKhoa;
            }

            return View(await query.ToListAsync());
        }

        // GET: BacSis/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi
                .Include(b => b.ChuyenKhoa)
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bacSi == null) return NotFound();

            return View(bacSi);
        }

        // GET: BacSis/Create
        public async Task<IActionResult> Create()
        {
            ViewData["ChuyenKhoaId"] = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
            ViewData["TaiKhoanId"] = new SelectList(await _context.TaiKhoan.Where(t => t.VaiTro == "Doctor").ToListAsync(), "Id", "TenDangNhap");
            return View();
        }

        // POST: BacSis/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,HoTen,SoDienThoai,Email,ChuyenKhoaId,TaiKhoanId")] BacSi bacSi)
        {
            // Loại bỏ kiểm định các trường liên kết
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

            ViewData["ChuyenKhoaId"] = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(await _context.TaiKhoan.Where(t => t.VaiTro == "Doctor").ToListAsync(), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        // GET: BacSis/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi.FindAsync(id);
            if (bacSi == null) return NotFound();

            ViewData["ChuyenKhoaId"] = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(await _context.TaiKhoan.Where(t => t.VaiTro == "Doctor").ToListAsync(), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        // POST: BacSis/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HoTen,SoDienThoai,Email,ChuyenKhoaId,TaiKhoanId")] BacSi bacSi)
        {
            if (id != bacSi.Id) return NotFound();

            // Loại bỏ kiểm định các trường liên kết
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

                // Điều hướng thông minh sau khi lưu thành công theo vai trò:
                if (User.IsInRole("Doctor"))
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["ChuyenKhoaId"] = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa", bacSi.ChuyenKhoaId);
            ViewData["TaiKhoanId"] = new SelectList(await _context.TaiKhoan.Where(t => t.VaiTro == "Doctor").ToListAsync(), "Id", "TenDangNhap", bacSi.TaiKhoanId);
            return View(bacSi);
        }

        // GET: BacSis/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.BacSi == null) return NotFound();

            var bacSi = await _context.BacSi
                .Include(b => b.ChuyenKhoa)
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bacSi == null) return NotFound();

            return View(bacSi);
        }

        // POST: BacSis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bacSi = await _context.BacSi.FindAsync(id);
            if (bacSi != null) _context.BacSi.Remove(bacSi);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: BacSis/TraCuu - Cho bệnh nhân tra cứu bác sĩ (không cần Authorize)
        [AllowAnonymous]
        public async Task<IActionResult> TraCuu(string searchString)
        {
            var query = _context.BacSi
                .Include(b => b.ChuyenKhoa)
                .Where(b => b.TaiKhoan != null && !string.IsNullOrEmpty(b.TaiKhoan.TenDangNhap))
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b =>
                    b.HoTen.Contains(searchString) ||
                    b.SoDienThoai.Contains(searchString) ||
                    b.Email.Contains(searchString) ||
                    b.ChuyenKhoa.TenChuyenKhoa.Contains(searchString)
                );
                ViewBag.SearchString = searchString;
            }

            var bacSis = await query.OrderBy(b => b.HoTen).ToListAsync();
            return View(bacSis);
        }
    }
}