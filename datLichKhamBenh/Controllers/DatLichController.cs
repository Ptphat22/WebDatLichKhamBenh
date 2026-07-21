using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace datLichKhamBenh.Controllers
{
    public class DatLichController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public DatLichController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // 1. TRANG GIAO DIỆN ĐẶT LỊCH
        public async Task<IActionResult> Index()
        {
            var userSession = HttpContext.Session.GetString("UserSession");
            if (string.IsNullOrEmpty(userSession))
            {
                return RedirectToAction("DangNhap", "XacThuc");
            }

            ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");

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

        // 3. XỬ LÝ KHI BỆNH NHÂN NHẤN NÚT XÁC NHẬN ĐẶT LỊCH
        [HttpPost]
        public async Task<IActionResult> Index(int bacSiId, DateTime ngayKham, string gioKham, string lyDoKham)
        {
            var userSession = HttpContext.Session.GetString("UserSession");

            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == userSession);
            var benhNhan = await _context.BenhNhan.FirstOrDefaultAsync(b => b.TaiKhoanId == taiKhoan.Id);

            if (benhNhan == null)
            {
                ViewBag.Loi = "Không tìm thấy thông tin bệnh nhân hợp lệ!";
                ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
                return View();
            }

            var lichHen = new LichHen
            {
                BenhNhanId = benhNhan.Id,
                BacSiId = bacSiId,
                NgayHen = ngayKham,
                GioHen = TimeSpan.Parse(gioKham),
                TrangThai = "Chờ xác nhận",
                LyDoKham = string.IsNullOrEmpty(lyDoKham) ? "Khám bệnh định kỳ" : lyDoKham // Điền dữ liệu để SQL không bắt lỗi NULL
            };

            _context.LichHen.Add(lichHen);
            await _context.SaveChangesAsync();

            ViewBag.ThongBao = "Đặt lịch khám thành công! Vui lòng chờ bệnh viện xác nhận.";

            ViewBag.ChuyenKhoaList = new SelectList(await _context.ChuyenKhoa.ToListAsync(), "Id", "TenChuyenKhoa");
            return View();
        }
        // 4. TRANG LỊCH SỬ ĐẶT LỊCH CỦA BỆNH NHÂN
        public async Task<IActionResult> LichSu()
        {
            var userSession = HttpContext.Session.GetString("UserSession");
            if (string.IsNullOrEmpty(userSession))
            {
                return RedirectToAction("DangNhap", "XacThuc");
            }

            // Tìm thông tin bệnh nhân qua Session tài khoản đăng nhập
            var taiKhoan = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == userSession);
            var benhNhan = await _context.BenhNhan.FirstOrDefaultAsync(b => b.TaiKhoanId == taiKhoan.Id);

            if (benhNhan == null)
            {
                return NotFound("Không tìm thấy thông tin bệnh nhân hợp lệ!");
            }

            // Lấy danh sách lịch hẹn của bệnh nhân này, nạp kèm thông tin Bác sĩ để hiển thị tên
            var danhSachLichHen = await _context.LichHen
                .Include(l => l.BacSi)
                .Where(l => l.BenhNhanId == benhNhan.Id)
                .OrderByDescending(l => l.NgayHen) // Lịch mới đặt xếp lên đầu
                .ToListAsync();

            return View(danhSachLichHen);
        }
    }
}