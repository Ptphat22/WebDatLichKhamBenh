using datLichKhamBenh.Data;
using datLichKhamBenh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ThanhToanController : Controller
{
    private readonly datLichKhamBenhContext _context;

    public ThanhToanController(datLichKhamBenhContext context)
    {
        _context = context;
    }

    // 1. Trang tra cứu tích hợp danh sách, trạng thái, mã QR và nút bấm nhanh (Dành cho Admin/Nhân viên)
    public async Task<IActionResult> TraCuuThanhToan(string searchString)
    {
        var query = _context.LichHen
            .Include(l => l.BenhNhan)
            .Include(l => l.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(l => l.BenhNhan.HoTen.Contains(searchString) || l.Id.ToString() == searchString);
        }

        var listLichHen = await query.OrderByDescending(l => l.NgayHen).ToListAsync();
        return View(listLichHen);
    }

    // 2. Action xác nhận thanh toán nhanh (Không cần qua trang phụ)
    [HttpPost]
    public async Task<IActionResult> XacNhanNhanh(int id)
    {
        var lichHen = await _context.LichHen
            .Include(l => l.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lichHen != null)
        {
            lichHen.TrangThaiThanhToan = true; // Đổi thành true (đã thanh toán)
            lichHen.ThoiGianThanhToan = DateTime.Now;

            if (lichHen.SoTien <= 0 && lichHen.BacSi?.ChuyenKhoa != null)
            {
                lichHen.SoTien = lichHen.BacSi.ChuyenKhoa.GiaKham;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xác nhận thanh toán thành công cho lịch hẹn #{id}!";
        }
        return RedirectToAction(nameof(TraCuuThanhToan));
    }

    // 3. Action In phiếu khám / Biên lai
    public async Task<IActionResult> InPhieu(int id)
    {
        var lichHen = await _context.LichHen
            .Include(l => l.BenhNhan)
            .Include(l => l.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lichHen == null)
        {
            return NotFound();
        }

        return View(lichHen);
    }

    // 4. Trang hiển thị mã QR thanh toán dành riêng cho bệnh nhân sau khi đặt lịch
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> ThanhToanBenhNhan(int id)
    {
        var lichHen = await _context.LichHen
            .Include(l => l.BacSi)
                .ThenInclude(b => b.ChuyenKhoa)
            .Include(l => l.BenhNhan)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lichHen == null)
        {
            return NotFound();
        }

        return View(lichHen);
    }
}