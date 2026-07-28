using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace datLichKhamBenh.Controllers
{
    [Authorize(Roles = "Patient")]
    public class DatLichController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public DatLichController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // 1. TRANG GIAO DIỆN ĐẶT LỊCH
        public async Task<IActionResult> Index(int? bacSiId)
        {
            // Nếu có bacSiId từ trang Tra Cứu Bác Sĩ
            if (bacSiId.HasValue)
            {
                var bacSi = await _context.BacSi
                    .Include(b => b.ChuyenKhoa)
                    .FirstOrDefaultAsync(b => b.Id == bacSiId.Value);

                if (bacSi != null)
                {
                    ViewBag.BacSiId = bacSiId.Value;
                    ViewBag.BacSiName = bacSi.HoTen;
                    ViewBag.ChuyenKhoa = bacSi.ChuyenKhoa?.TenChuyenKhoa ?? "Chưa xác định";
                }
            }
            else
            {
                // Nếu không có bacSiId, load danh sách chuyên khoa
                ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
            }

            return View();
        }

        // 2. HÀM API LẤY DANH SÁCH BÁC SĨ THEO CHUYÊN KHOA
        [HttpGet]
        public async Task<JsonResult> LayBacSiTheoChuyenKhoa(int chuyenKhoaId)
        {
            var danhSachBacSi = await _context.BacSi
                .Where(b => b.ChuyenKhoaId == chuyenKhoaId)
                .Select(b => new { id = b.Id, hoTen = b.HoTen })
                .ToListAsync();

            return Json(danhSachBacSi);
        }

        // 3. HÀM API LẤY KHUNG GIỜ CÒN TRỐNG CỦA BÁC SĨ THEO NGÀY
        [HttpGet]
        public async Task<JsonResult> LayKhungGioTrong(int bacSiId, DateTime ngayKham)
        {
            try
            {
                var danhSachRaw = await _context.LichLamViec
                    .Where(l => l.BacSiId == bacSiId
                             && l.NgayLamViec.Date == ngayKham.Date
                             && l.IsTrong == true)
                    .ToListAsync();

                var danhSachKhungGio = danhSachRaw
                    .Select(l => new {
                        id = l.Id,
                        khungGio = l.KhungGio.ToString(@"hh\:mm")
                    })
                    .ToList();

                return Json(danhSachKhungGio);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // 4. XỬ LÝ KHI BỆNH NHÂN NHẤN NÚT XÁC NHẬN ĐẶT LỊCH
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(int bacSiId, DateTime ngayKham, string gioKham, string lyDoKham)
        {
            string tenDangNhap = User.Identity?.Name ?? "";

            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
            if (taiKhoan == null)
            {
                return RedirectToAction("DangNhap", "XacThuc");
            }

            var benhNhan = await _context.BenhNhan.FirstOrDefaultAsync(b => b.TaiKhoanId == taiKhoan.Id);

            if (benhNhan == null)
            {
                ViewBag.Loi = "Không tìm thấy thông tin bệnh nhân hợp lệ!";
                ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
                return View();
            }

            if (!TimeSpan.TryParse(gioKham, out TimeSpan gioHenTimeSpan))
            {
                ViewBag.Loi = "Khung giờ khám không hợp lệ!";
                ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
                return View();
            }

            var lichLamViec = await _context.LichLamViec.FirstOrDefaultAsync(l =>
                l.BacSiId == bacSiId &&
                l.NgayLamViec.Date == ngayKham.Date &&
                l.KhungGio == gioHenTimeSpan &&
                l.IsTrong == true);

            if (lichLamViec == null)
            {
                ViewBag.Loi = "Khung giờ này vừa có người đặt hoặc không còn trống, vui lòng chọn khung giờ khác!";
                ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
                return View();
            }

            var lichHen = new LichHen
            {
                BenhNhanId = benhNhan.Id,
                BacSiId = bacSiId,
                NgayHen = ngayKham,
                GioHen = gioHenTimeSpan,
                TrangThai = "Chờ xác nhận",
                LyDoKham = string.IsNullOrEmpty(lyDoKham) ? "Khám bệnh định kỳ" : lyDoKham
            };

            lichLamViec.IsTrong = false;

            _context.LichHen.Add(lichHen);
            _context.LichLamViec.Update(lichLamViec);
            await _context.SaveChangesAsync();

            ViewBag.ThongBao = "Đặt lịch khám thành công! Vui lòng chờ bệnh viện xác nhận.";
            ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
            return View();
        }

        // 5. TRANG LỊCH SỬ ĐẶT LỊCH CỦA BỆNH NHÂN
        public async Task<IActionResult> LichSu()
        {
            string tenDangNhap = User.Identity?.Name ?? "";

            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
            if (taiKhoan == null)
            {
                return RedirectToAction("DangNhap", "XacThuc");
            }

            var benhNhan = await _context.BenhNhan.FirstOrDefaultAsync(b => b.TaiKhoanId == taiKhoan.Id);

            if (benhNhan == null)
            {
                return NotFound("Không tìm thấy thông tin bệnh nhân hợp lệ!");
            }

            var danhSachLichHen = await _context.LichHen
                .Include(l => l.BacSi)
                .Where(l => l.BenhNhanId == benhNhan.Id)
                .OrderByDescending(l => l.NgayHen)
                .ToListAsync();

            return View(danhSachLichHen);
        }

        // 6. XỬ LÝ HỦY LỊCH HẸN DÀNH CHO BỆNH NHÂN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyLich(int id)
        {
            var lichHen = await _context.LichHen.FindAsync(id);
            if (lichHen == null)
            {
                return NotFound("Không tìm thấy lịch hẹn!");
            }

            if (lichHen.TrangThai != "Chờ xác nhận")
            {
                TempData["Loi"] = "Lịch hẹn này đã được xử lý hoặc đã hủy, không thể thực hiện thao tác!";
                return RedirectToAction("LichSu");
            }

            lichHen.TrangThai = "Đã hủy";

            var lichLamViec = await _context.LichLamViec.FirstOrDefaultAsync(l =>
                l.BacSiId == lichHen.BacSiId &&
                l.NgayLamViec.Date == lichHen.NgayHen.Date &&
                l.KhungGio == lichHen.GioHen);

            if (lichLamViec != null)
            {
                lichLamViec.IsTrong = true;
                _context.LichLamViec.Update(lichLamViec);
            }

            _context.LichHen.Update(lichHen);
            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Hủy lịch hẹn thành công!";
            return RedirectToAction("LichSu");
        }
    }
}