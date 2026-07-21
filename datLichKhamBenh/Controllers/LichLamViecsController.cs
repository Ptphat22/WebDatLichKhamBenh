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
    public class LichLamViecsController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public LichLamViecsController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH LỊCH LÀM VIỆC
        public async Task<IActionResult> Index()
        {
            var lichLamViecList = await _context.LichLamViec
                .Include(l => l.BacSi)
                .OrderByDescending(l => l.NgayLamViec)
                .ThenBy(l => l.KhungGio)
                .ToListAsync();

            return View(lichLamViecList);
        }

        // 2. TẠO LỊCH LÀM VIỆC MỚI (GET)
        public IActionResult Create()
        {
            ViewData["BacSiId"] = new SelectList(_context.BacSi, "Id", "HoTen");
            return View();
        }

        // 3. TẠO LỊCH LÀM VIỆC MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LichLamViec lichLamViec)
        {
            // BẮT BUỘC: Bỏ qua kiểm tra navigation property BacSi để tránh lỗi ModelState
            ModelState.Remove("BacSi");

            // Mặc định khi tạo lịch mới thì slot đó đang trống
            lichLamViec.IsTrong = true;

            // Kiểm tra trùng lịch trùng khung giờ của cùng 1 Bác sĩ
            bool daTonTai = await _context.LichLamViec.AnyAsync(l =>
                l.BacSiId == lichLamViec.BacSiId &&
                l.NgayLamViec == lichLamViec.NgayLamViec &&
                l.KhungGio == lichLamViec.KhungGio);

            if (daTonTai)
            {
                ModelState.AddModelError("", "Bác sĩ đã có lịch làm việc vào khung giờ này rồi!");
            }

            if (ModelState.IsValid)
            {
                _context.Add(lichLamViec);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Thêm lịch làm việc thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["BacSiId"] = new SelectList(_context.BacSi, "Id", "HoTen", lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // 4. SỬA LỊCH LÀM VIỆC (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var lichLamViec = await _context.LichLamViec.FindAsync(id);
            if (lichLamViec == null) return NotFound();

            ViewData["BacSiId"] = new SelectList(_context.BacSi, "Id", "HoTen", lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // 5. SỬA LỊCH LÀM VIỆC (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LichLamViec lichLamViec)
        {
            if (id != lichLamViec.Id) return NotFound();

            // BẮT BUỘC: Bỏ qua kiểm tra navigation property BacSi khi sửa
            ModelState.Remove("BacSi");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lichLamViec);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Cập nhật lịch làm việc thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.LichLamViec.Any(e => e.Id == lichLamViec.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BacSiId"] = new SelectList(_context.BacSi, "Id", "HoTen", lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // 6. XÓA LỊCH LÀM VIỆC (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lichLamViec = await _context.LichLamViec.FindAsync(id);
            if (lichLamViec != null)
            {
                // Nếu slot đã được đặt (IsTrong == false), không cho xóa để tránh lỗi dữ liệu
                if (!lichLamViec.IsTrong)
                {
                    TempData["Error"] = "Không thể xóa lịch đã có bệnh nhân đặt!";
                    return RedirectToAction(nameof(Index));
                }

                _context.LichLamViec.Remove(lichLamViec);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Đã xóa lịch làm việc!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}