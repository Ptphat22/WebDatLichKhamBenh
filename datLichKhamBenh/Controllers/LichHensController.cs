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
    public class LichHensController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public LichHensController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // 1. XEM THÔNG TIN LỊCH HẸN & THEO DÕI TÌNH TRẠNG (Index)
        public async Task<IActionResult> Index()
        {
            var danhSachLichHen = await _context.LichHen
                .Include(l => l.BacSi)
                .Include(l => l.BenhNhan)
                .OrderByDescending(l => l.NgayHen)
                .ThenBy(l => l.GioHen)
                .ToListAsync();

            return View(danhSachLichHen);
        }

        // 2. XEM CHI TIẾT LỊCH HẸN (Details)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lichHen = await _context.LichHen
                .Include(l => l.BacSi)
                .Include(l => l.BenhNhan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (lichHen == null) return NotFound();

            return View(lichHen);
        }

        // 3. XEM LỊCH KHÁM CÒN TRỐNG ĐỂ ĐĂNG KÝ (Create - GET)
        public async Task<IActionResult> Create()
        {
            await LoadDataForCreateView();
            return View();
        }

        // 4. ĐĂNG KÝ LỊCH KHÁM (Create - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int lichLamViecId, int benhNhanId, string? ghiChu)
        {
            var lichLamViec = await _context.LichLamViec
                .Include(l => l.BacSi)
                .FirstOrDefaultAsync(l => l.Id == lichLamViecId);

            if (lichLamViec == null || !lichLamViec.IsTrong)
            {
                ModelState.AddModelError("", "Lịch khám này đã bị người khác đặt hoặc không tồn tại!");
                await LoadDataForCreateView();
                return View();
            }

            var lichHen = new LichHen
            {
                BacSiId = lichLamViec.BacSiId,
                BenhNhanId = benhNhanId,
                NgayHen = lichLamViec.NgayLamViec,
                GioHen = lichLamViec.KhungGio,
                TrangThai = "Chờ duyệt",
                LyDoKham = string.IsNullOrWhiteSpace(ghiChu) ? "Đăng ký khám" : ghiChu
            };

            lichLamViec.IsTrong = false;

            _context.Add(lichHen);
            _context.Update(lichLamViec);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đặt lịch khám thành công! Vui lòng chờ quản trị viên duyệt.";
            return RedirectToAction(nameof(Index));
        }

        // 5. HỦY LỊCH KHÁM (Delete - GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lichHen = await _context.LichHen
                .Include(l => l.BacSi)
                .Include(l => l.BenhNhan)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (lichHen == null) return NotFound();

            return View(lichHen);
        }

        // 6. HỦY LỊCH KHÁM (Delete - POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lichHen = await _context.LichHen.FindAsync(id);
            if (lichHen != null)
            {
                var lichLamViec = await _context.LichLamViec.FirstOrDefaultAsync(l =>
                    l.BacSiId == lichHen.BacSiId &&
                    l.NgayLamViec.Date == lichHen.NgayHen.Date &&
                    l.KhungGio == lichHen.GioHen);

                if (lichLamViec != null)
                {
                    lichLamViec.IsTrong = true;
                    _context.Update(lichLamViec);
                }

                _context.LichHen.Remove(lichHen);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Đã xóa lịch hẹn thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        // 7. CẬP NHẬT TRẠNG THÁI (Đã duyệt / Đã khám / Bị từ chối)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string trangThaiMoi)
        {
            var lichHen = await _context.LichHen.FindAsync(id);
            if (lichHen == null)
            {
                return NotFound();
            }

            if (trangThaiMoi == "Từ chối")
            {
                trangThaiMoi = "Bị từ chối";
            }

            lichHen.TrangThai = trangThaiMoi;

            if (trangThaiMoi == "Đã hủy" || trangThaiMoi == "Bị từ chối")
            {
                var lichLamViec = await _context.LichLamViec.FirstOrDefaultAsync(l =>
                    l.BacSiId == lichHen.BacSiId &&
                    l.NgayLamViec.Date == lichHen.NgayHen.Date &&
                    l.KhungGio == lichHen.GioHen);

                if (lichLamViec != null)
                {
                    lichLamViec.IsTrong = true;
                    _context.Update(lichLamViec);
                }
            }

            _context.Update(lichHen);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Đã cập nhật trạng thái lịch hẹn thành: {trangThaiMoi}";
            return RedirectToAction(nameof(Index));
        }

        // 8. XEM LỊCH HẸN PHỤ TRÁCH CỦA BÁC SĨ (LichHenCuaToi)
        public async Task<IActionResult> LichHenCuaToi(int? bacSiId)
        {
            if (bacSiId == null)
            {
                var bsDauTien = await _context.BacSi.FirstOrDefaultAsync();
                if (bsDauTien != null)
                {
                    bacSiId = bsDauTien.Id;
                }
                else
                {
                    return NotFound("Không tìm thấy thông tin bác sĩ trong hệ thống.");
                }
            }

            var danhSachLich = await _context.LichHen
                .Include(l => l.BenhNhan)
                .Include(l => l.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
                .Where(l => l.BacSiId == bacSiId)
                .OrderByDescending(l => l.NgayHen)
                .ThenBy(l => l.GioHen)
                .ToListAsync();

            var bacSi = await _context.BacSi.FindAsync(bacSiId);
            ViewData["TenBacSi"] = bacSi?.HoTen ?? "Bác sĩ";

            return View(danhSachLich);
        }

        // Hàm phụ trợ nạp danh sách lịch trống & bệnh nhân cho View Create
        private async Task LoadDataForCreateView()
        {
            var lichTrongRaw = await _context.LichLamViec
                .Include(l => l.BacSi)
                .Where(l => l.IsTrong == true && l.NgayLamViec.Date >= DateTime.Today)
                .ToListAsync();

            var lichTrong = lichTrongRaw
                .Select(l => new
                {
                    Id = l.Id,
                    MoTa = $"BS. {(l.BacSi != null ? l.BacSi.HoTen : "Chưa rõ")} - Ngày: {l.NgayLamViec:dd/MM/yyyy} - Giờ: {l.KhungGio:hh\\:mm}"
                })
                .ToList();

            ViewData["LichLamViecId"] = new SelectList(lichTrong, "Id", "MoTa");
            ViewData["BenhNhanId"] = new SelectList(await _context.BenhNhan.ToListAsync(), "Id", "HoTen");
        }
    }
}