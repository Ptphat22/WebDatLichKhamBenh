using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;

namespace datLichKhamBenh.Controllers
{
    public class XacThucController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public XacThucController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        #region 1. ĐĂNG KÝ (DÀNH CHO BỆNH NHÂN)

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(string tenDangNhap, string matKhau, string hoTen, string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            tenDangNhap = tenDangNhap.Trim();

            var checkUser = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
            if (checkUser != null)
            {
                ViewBag.Loi = "Tên đăng nhập này đã tồn tại!";
                return View();
            }

            // Tạo Tài khoản mới với Vai trò mặc định là "Patient"
            var taiKhoan = new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau,
                VaiTro = "Patient"
            };
            _context.TaiKhoan.Add(taiKhoan);
            await _context.SaveChangesAsync();

            // Tạo hồ sơ Bệnh nhân
            var benhNhan = new BenhNhan
            {
                HoTen = hoTen ?? "",
                SoDienThoai = soDienThoai ?? "",
                TaiKhoanId = taiKhoan.Id,
                NgaySinh = DateTime.Now,
                GioiTinh = "Nam"
            };
            _context.BenhNhan.Add(benhNhan);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(DangNhap));
        }

        #endregion

        #region 2. ĐĂNG NHẬP (ĐIỀU HƯỚNG 4 VAI TRÒ)

        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!";
                return View();
            }

            tenDangNhap = tenDangNhap.Trim();
            matKhau = matKhau.Trim();

            var user = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap && t.MatKhau == matKhau);

            if (user == null)
            {
                ViewBag.Loi = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }

            // Lấy VaiTro và làm sạch
            string vaiTro = user.VaiTro?.Trim() ?? "";

            // Tạo Claims danh tính người dùng
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.TenDangNhap ?? ""),
                new Claim(ClaimTypes.Role, vaiTro)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Ghi nhận đăng nhập vào Cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            // Điều hướng theo các vai trò tiếng Anh trong DB
            switch (vaiTro)
            {
                case "Admin":
                    return RedirectToAction("Index", "Home");

                case "Receptionist":
                    return RedirectToAction("Index", "Home");

                case "Doctor":
                    // Chuyển thẳng về trang Lịch hẹn của bác sĩ
                    return RedirectToAction("Index", "Home");

                case "Patient":
                    return RedirectToAction("Index", "Home");

                default:
                    return RedirectToAction("Index", "Home");
            }
        }

        #endregion

        #region 3. ĐĂNG XUẤT

        [HttpGet]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(DangNhap));
        }

        #endregion
    }
}