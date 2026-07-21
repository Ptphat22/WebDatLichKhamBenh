using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        // 1. TRANG ĐĂNG KÝ
        public IActionResult Register()
        {
            // Chỉ định rõ tên file View là DangKy
            return View("DangKy");
        }

        [HttpGet]
        public IActionResult DangKy() // Đổi tên hàm từ Register -> DangKy
        {
            return View(); // Tự động tìm file DangKy.cshtml cùng tên với hàm
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(string tenDangNhap, string matKhau, string hoTen, string soDienThoai)
        {
            var checkUser = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
            if (checkUser != null)
            {
                ViewBag.Loi = "Tên đăng nhập này đã tồn tại!";
                return View();
            }

            var taiKhoan = new TaiKhoan { TenDangNhap = tenDangNhap, MatKhau = matKhau, VaiTro = "Patient" };
            _context.TaiKhoan.Add(taiKhoan);
            await _context.SaveChangesAsync();

            var benhNhan = new BenhNhan
            {
                HoTen = hoTen,
                SoDienThoai = soDienThoai,
                TaiKhoanId = taiKhoan.Id,
                NgaySinh = DateTime.Now,
                GioiTinh = "Nam"
            };
            _context.BenhNhan.Add(benhNhan);
            await _context.SaveChangesAsync();

            return RedirectToAction("DangNhap"); // Chuyển hướng về hàm DangNhap
        }

        // 2. TRANG ĐĂNG NHẬP
        public IActionResult Login()
        {
            // Chỉ định rõ tên file View là DangNhap
            return View("DangNhap");
        }

        [HttpGet]
        public IActionResult DangNhap() // Đổi tên hàm từ Login -> DangNhap
        {
            return View(); // Tự động tìm file DangNhap.cshtml cùng tên với hàm
        }

        [HttpPost]
        public async Task<IActionResult> DangNhap(string tenDangNhap, string matKhau)
        {
            var user = await _context.TaiKhoan.FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap && t.MatKhau == matKhau);

            if (user != null)
            {
                HttpContext.Session.SetString("UserSession", user.TenDangNhap);
                HttpContext.Session.SetString("RoleSession", user.VaiTro);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Loi = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // 3. ĐĂNG XUẤT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
