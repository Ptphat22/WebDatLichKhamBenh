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
using System.Text.Json;

namespace datLichKhamBenh.Controllers
{
    // ViewModel dùng để gộp nhóm dữ liệu hiển thị trên bảng Index (1 Bác sĩ / 1 Ngày = 1 Row)
    public class LichLamViecGomRowViewModel
    {
        public int BacSiId { get; set; }
        public string TenBacSi { get; set; } = "";
        public string TenChuyenKhoa { get; set; } = "";
        public DateTime NgayLamViec { get; set; }
        public List<string> DanhSachKhungGio { get; set; } = new();
        public bool IsTrong { get; set; }
        public List<int> DanhSachId { get; set; } = new();
    }

    [Authorize(Roles = "Admin,Doctor")]
    public class LichLamViecsController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public LichLamViecsController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // Hàm phụ trợ: Load danh sách bác sĩ đổ vào DropdownList
        private async Task LoadBacSiDropdownAsync(int? selectedId = null)
        {
            var username = User.Identity?.Name;
            var query = _context.BacSi.Include(b => b.TaiKhoan).AsQueryable();

            if (User.IsInRole("Doctor") && !string.IsNullOrEmpty(username))
            {
                query = query.Where(b => b.TaiKhoan.TenDangNhap == username);
            }

            var listBacSi = await query.Include(b => b.ChuyenKhoa).ToListAsync();
            // LƯU Ý: Đổi "HoTen" thành đúng tên thuộc tính Bác Sĩ trong Model BacSi của bạn nếu khác
            ViewData["BacSiId"] = new SelectList(listBacSi, "Id", "HoTen", selectedId);

            // Tạo bản đồ Id -> Tên chuyên khoa để client có thể hiển thị khi chọn Bác sĩ
            var map = listBacSi.ToDictionary(b => b.Id, b => b.ChuyenKhoa?.TenChuyenKhoa ?? "Chưa xếp chuyên khoa");
            ViewData["BacSiKhoaJson"] = JsonSerializer.Serialize(map);
        }

        // GET: LichLamViecs (Đã gom nhóm 1 Bác sĩ / 1 Ngày = 1 Row)
        public async Task<IActionResult> Index(int? bacSiId)
        {
            var query = _context.LichLamViec
                .Include(l => l.BacSi)
                    .ThenInclude(b => b.TaiKhoan)
                .Include(l => l.BacSi)
                    .ThenInclude(b => b.ChuyenKhoa)
                .AsQueryable();

            if (User.IsInRole("Doctor"))
            {
                var username = User.Identity?.Name;
                query = query.Where(l => l.BacSi != null && l.BacSi.TaiKhoan != null && l.BacSi.TaiKhoan.TenDangNhap == username);
            }

            // Allow admin (or others) to filter by BacSiId when coming from BacSi list
            if (bacSiId.HasValue)
            {
                query = query.Where(l => l.BacSiId == bacSiId.Value);
                ViewBag.FilterBacSiId = bacSiId.Value;
            }

            var listRaw = await query.ToListAsync();
            var resultList = new List<LichLamViecGomRowViewModel>();

            // Gom nhóm tuyệt đối: Mỗi (Bác sĩ + Ngày) = ĐÚNG 1 ROW
            var groupedByDoctorAndDate = listRaw.GroupBy(l => new { l.BacSiId, l.NgayLamViec.Date });

            foreach (var group in groupedByDoctorAndDate)
            {
                var sortedSlots = group.OrderBy(x => x.KhungGio).ToList();
                if (!sortedSlots.Any()) continue;

                var dsKhungGio = new List<string>();

                TimeSpan currentStart = sortedSlots[0].KhungGio;
                TimeSpan currentEnd = sortedSlots[0].KhungGio.Add(TimeSpan.FromHours(1));

                for (int i = 1; i < sortedSlots.Count; i++)
                {
                    var slot = sortedSlots[i];
                    TimeSpan slotStart = slot.KhungGio;
                    TimeSpan slotEnd = slot.KhungGio.Add(TimeSpan.FromHours(1));

                    // Nếu nối liền kề (ví dụ 08:30 nối tiếp 08:30)
                    if (slotStart == currentEnd)
                    {
                        currentEnd = slotEnd;
                    }
                    else
                    {
                        dsKhungGio.Add($"{currentStart.ToString(@"hh\:mm")} - {currentEnd.ToString(@"hh\:mm")}");
                        currentStart = slotStart;
                        currentEnd = slotEnd;
                    }
                }
                dsKhungGio.Add($"{currentStart.ToString(@"hh\:mm")} - {currentEnd.ToString(@"hh\:mm")}");

                resultList.Add(new LichLamViecGomRowViewModel
                {
                    BacSiId = group.Key.BacSiId,
                    TenBacSi = group.First().BacSi?.HoTen ?? "N/A",
                    TenChuyenKhoa = group.First().BacSi?.ChuyenKhoa?.TenChuyenKhoa ?? "",
                    NgayLamViec = group.Key.Date,
                    DanhSachKhungGio = dsKhungGio,
                    IsTrong = group.Any(x => x.IsTrong),
                    DanhSachId = group.Select(x => x.Id).ToList()
                });
            }

            return View(resultList.OrderByDescending(x => x.NgayLamViec).ToList());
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

            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(lichLamViec);
        }

        // GET: LichLamViecs/Create
        public async Task<IActionResult> Create()
        {
            await LoadBacSiDropdownAsync();
            return View();
        }

        // POST: LichLamViecs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BacSiId,NgayLamViec")] LichLamViec lichLamViec, List<string> selectedKhungGio)
        {
            ModelState.Remove("BacSi");
            ModelState.Remove("LichHens");

            if (selectedKhungGio == null || !selectedKhungGio.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một khung giờ làm việc!");
            }

            if (ModelState.IsValid && selectedKhungGio != null && selectedKhungGio.Any())
            {
                var danhSachLichMoi = new List<LichLamViec>();

                foreach (var khungGio in selectedKhungGio)
                {
                    // Lấy thời gian bắt đầu (Ví dụ "07:30 - 08:30" -> lấy "07:30")
                    var timeStr = khungGio.Split('-')[0].Trim();

                    if (TimeSpan.TryParse(timeStr, out TimeSpan timeStart))
                    {
                        bool isExist = await _context.LichLamViec.AnyAsync(l =>
                            l.BacSiId == lichLamViec.BacSiId &&
                            l.NgayLamViec.Date == lichLamViec.NgayLamViec.Date &&
                            l.KhungGio == timeStart);

                        if (!isExist)
                        {
                            danhSachLichMoi.Add(new LichLamViec
                            {
                                BacSiId = lichLamViec.BacSiId,
                                NgayLamViec = lichLamViec.NgayLamViec.Date,
                                KhungGio = timeStart,
                                IsTrong = true
                            });
                        }
                    }
                }

                if (danhSachLichMoi.Any())
                {
                    _context.LichLamViec.AddRange(danhSachLichMoi);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadBacSiDropdownAsync(lichLamViec.BacSiId);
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

            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity?.Name)
            {
                return Forbid();
            }

            await LoadBacSiDropdownAsync(lichLamViec.BacSiId);
            return View(lichLamViec);
        }

        // POST: LichLamViecs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BacSiId,NgayLamViec,KhungGio,IsTrong")] LichLamViec lichLamViec)
        {
            if (id != lichLamViec.Id) return NotFound();

            ModelState.Remove("BacSi");
            ModelState.Remove("LichHens");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lichLamViec);
                    await _context.SaveChangesAsync();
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

            await LoadBacSiDropdownAsync(lichLamViec.BacSiId);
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

            if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(lichLamViec);
        }

        // POST: LichLamViecs/Delete/5 (Xóa tất cả các slot trong ngày của Bác sĩ đó)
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
                if (User.IsInRole("Doctor") && lichLamViec.BacSi?.TaiKhoan?.TenDangNhap != User.Identity?.Name)
                {
                    return Forbid();
                }

                // Xóa tất cả slot của Bác sĩ trong ngày đó
                var danhSachCanXoa = await _context.LichLamViec
                    .Where(l => l.BacSiId == lichLamViec.BacSiId && l.NgayLamViec.Date == lichLamViec.NgayLamViec.Date)
                    .ToListAsync();

                _context.LichLamViec.RemoveRange(danhSachCanXoa);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}