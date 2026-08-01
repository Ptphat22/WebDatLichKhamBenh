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
                .Where(b => b.ChuyenKhoaId == chuyenKhoaId && b.TaiKhoan != null)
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
                    .Select(l => new
                    {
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
        public async Task<IActionResult> Index(int? bacSiId, int? chuyenKhoaId, DateTime ngayKham, string gioKham, string lyDoKham)
        {
            // Lấy thông tin bệnh nhân từ session
            string tenDangNhap = User.Identity?.Name ?? "";
            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
            {
                TempData["Loi"] = "Vui lòng đăng nhập lại!";
                return RedirectToAction("DangNhap", "XacThuc");
            }

            var benhNhan = await _context.BenhNhan.FirstOrDefaultAsync(b => b.TaiKhoanId == taiKhoan.Id);
            if (benhNhan == null)
            {
                TempData["Loi"] = "Không tìm thấy thông tin bệnh nhân!";
                return RedirectToAction("Index");
            }

            // Validate bacSiId
            if (!bacSiId.HasValue || bacSiId.Value <= 0)
            {
                TempData["Loi"] = "Vui lòng chọn bác sĩ!";
                return RedirectToAction("Index");
            }

            // Validate ngày khám
            if (ngayKham.Date < DateTime.Now.Date)
            {
                TempData["Loi"] = "Ngày khám phải từ hôm nay trở đi!";
                return RedirectToAction("Index");
            }

            // Parse giờ khám
            if (!TimeSpan.TryParse(gioKham, out TimeSpan gioHenTimeSpan))
            {
                TempData["Loi"] = "Giờ khám không hợp lệ!";
                return RedirectToAction("Index");
            }

            // Kiểm tra lịch làm việc của bác sĩ
            var lichLamViec = await _context.LichLamViec.FirstOrDefaultAsync(l =>
                l.BacSiId == bacSiId.Value &&
                l.NgayLamViec.Date == ngayKham.Date &&
                l.KhungGio == gioHenTimeSpan &&
                l.IsTrong == true);

            if (lichLamViec == null)
            {
                TempData["Loi"] = "Khung giờ này không còn trống hoặc bác sĩ không làm việc trong ngày này!";
                return RedirectToAction("Index");
            }

            // Validate lý do khám
            if (string.IsNullOrWhiteSpace(lyDoKham))
            {
                TempData["Loi"] = "Vui lòng nhập lý do khám!";
                return RedirectToAction("Index");
            }

            try
            {
                // Lấy thông tin bác sĩ và chuyên khoa để xác định số tiền khám
                var bacSi = await _context.BacSi.Include(b => b.ChuyenKhoa).FirstOrDefaultAsync(b => b.Id == bacSiId.Value);
                decimal tienKham = 150000; // Giá mặc định nếu chưa cấu hình
                if (bacSi?.ChuyenKhoa?.GiaKham > 0)
                {
                    tienKham = bacSi.ChuyenKhoa.GiaKham;
                }

                // Tạo lịch hẹn mới kèm theo thông tin thanh toán
                var lichHen = new LichHen
                {
                    BenhNhanId = benhNhan.Id,
                    BacSiId = bacSiId.Value,
                    NgayHen = ngayKham,
                    GioHen = gioHenTimeSpan,
                    TrangThai = "Chờ xác nhận",
                    LyDoKham = lyDoKham,
                    TrangThaiThanhToan = false, // Mặc định chưa thanh toán
                    SoTien = tienKham           // Gán số tiền khám theo chuyên khoa
                };

                // Cập nhật lịch làm việc - đánh dấu slot này không còn trống
                lichLamViec.IsTrong = false;

                _context.LichHen.Add(lichHen);
                _context.LichLamViec.Update(lichLamViec);
                await _context.SaveChangesAsync();

                // Chuyển hướng sang trang thanh toán QR riêng của bệnh nhân
                return RedirectToAction("ThanhToanBenhNhan", "ThanhToan", new { id = lichHen.Id });
            }
            catch (Exception ex)
            {
                TempData["Loi"] = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index");
            }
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
                .Include(l => l.BacSi.ChuyenKhoa)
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
                TempData["Loi"] = "Không tìm thấy lịch hẹn!";
                return RedirectToAction("LichSu");
            }

            if (lichHen.TrangThai != "Chờ xác nhận")
            {
                TempData["Loi"] = "Lịch hẹn này đã được xử lý hoặc đã hủy, không thể thực hiện thao tác!";
                return RedirectToAction("LichSu");
            }

            try
            {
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
            }
            catch (Exception ex)
            {
                TempData["Loi"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction("LichSu");
        }
    }
}