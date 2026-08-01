using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace datLichKhamBenh.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public ThongKeController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // 1. TRANG DASHBOARD THỐNG KÊ TỔNG HỢP
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lichHens = _context.LichHen != null ? _context.LichHen : _context.Set<LichHen>();

            // Tổng số lịch hẹn
            ViewBag.TongSoLich = await lichHens.CountAsync();

            // Thống kê theo trạng thái
            ViewBag.ChoDuyet = await lichHens.CountAsync(x => x.TrangThai == "Chờ duyệt");
            ViewBag.DaDuyet = await lichHens.CountAsync(x => x.TrangThai == "Đã duyệt");
            ViewBag.DaKham = await lichHens.CountAsync(x => x.TrangThai == "Đã khám");
            ViewBag.BiTuChoi = await lichHens.CountAsync(x => x.TrangThai == "Bị từ chối");
            ViewBag.DaHuy = await lichHens.CountAsync(x => x.TrangThai == "Đã hủy");

            // Lấy toàn bộ dữ liệu cần thiết về RAM trước để tránh lỗi dịch LINQ của EF Core
            var listData = await lichHens
                .Include(x => x.BacSi)
                .ToListAsync();

            // Thống kê theo bác sĩ (Xử lý an toàn ở phía C#)
            ViewBag.ThongKeBacSi = listData
                .GroupBy(x => x.BacSi != null ? x.BacSi.HoTen : "Chưa phân công")
                .Select(g => new { TenBacSi = g.Key, SoLuot = g.Count() })
                .ToList();

            // Thống kê theo ngày hẹn (Xử lý an toàn ở phía C#)
            ViewBag.ThongKeTheoNgay = listData
                .GroupBy(x => x.NgayHen.Date)
                .Select(g => new {
                    Ngay = g.Key.ToString("dd/MM/yyyy"),
                    SoLuot = g.Count(),
                    NgayGoc = g.Key
                })
                .OrderByDescending(g => g.NgayGoc)
                .ToList();

            return View();
        }

        // 2. XUẤT DỮ LIỆU THỐNG KÊ RA FILE CSV
        [HttpGet]
        public async Task<IActionResult> ExportCsv()
        {
            var builder = new StringBuilder();
            builder.Append('\uFEFF'); // Hỗ trợ tiếng Việt trên Excel
            builder.AppendLine("MaLichHen,BenhNhan,BacSi,TrangThai,NgayHen,GioHen,LyDoKham");

            var danhSach = await _context.LichHen
                .Include(x => x.BenhNhan)
                .Include(x => x.BacSi)
                .OrderByDescending(x => x.NgayHen)
                .ToListAsync();

            foreach (var item in danhSach)
            {
                var tenBenhNhan = item.BenhNhan?.HoTen ?? "N/A";
                var tenBacSi = item.BacSi?.HoTen ?? "N/A";
                var lyDo = item.LyDoKham?.Replace(",", " ") ?? "";

                builder.AppendLine($"{item.Id},\"{tenBenhNhan}\",\"{tenBacSi}\",\"{item.TrangThai}\",{item.NgayHen:dd/MM/yyyy},{item.GioHen},\"{lyDo}\"");
            }

            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "BaoCaoLichHen.csv");
        }
    }
}