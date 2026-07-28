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
        // POST: LichLamViecs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BacSiId,NgayLamViec")] LichLamViec lichLamViec, List<string> selectedKhungGio)
        {
            ModelState.Remove("BacSi");
            ModelState.Remove("LichHens");
            ModelState.Remove("KhungGio"); // Loại bỏ kiểm tra KhungGio bắt buộc trên Model gốc

            // Kiểm tra xem người dùng có tích chọn khung giờ nào không
            if (selectedKhungGio == null || !selectedKhungGio.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một khung giờ làm việc!");
            }

            if (ModelState.IsValid && selectedKhungGio != null && selectedKhungGio.Any())
            {
                var danhSachLichMoi = new List<LichLamViec>();

                foreach (var khungGio in selectedKhungGio)
                {
                    // Parse khungGio string (e.g., "07:30 - 08:30") để lấy giờ bắt đầu
                    var timeStart = TimeSpan.Parse(khungGio.Split(" - ")[0]);

                    // Kiểm tra xem trùng lịch của bác sĩ này trong ngày và giờ đó chưa
                    bool isExist = await _context.LichLamViec.AnyAsync(l =>
                        l.BacSiId == lichLamViec.BacSiId &&
                        l.NgayLamViec.Date == lichLamViec.NgayLamViec.Date &&
                        l.KhungGio == timeStart);

                    if (!isExist)
                    {
                        danhSachLichMoi.Add(new LichLamViec
                        {
                            BacSiId = lichLamViec.BacSiId,
                            NgayLamViec = lichLamViec.NgayLamViec,
                            KhungGio = timeStart,               // Lưu giờ bắt đầu
                            IsTrong = true                      // Trạng thái slot mặc định
                        });
                    }
                }

                if (danhSachLichMoi.Any())
                {
                    _context.LichLamViec.AddRange(danhSachLichMoi);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, load lại Dropdown Bác Sĩ đúng theo phân quyền Admin / Doctor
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