using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using datLichKhamBenh.Data;
using datLichKhamBenh.Models;

namespace datLichKhamBenh.Controllers
{
    [Authorize] // Yêu cầu đăng nhập chung cho toàn bộ controller
    public class BenhNhansController : Controller
    {
        private readonly datLichKhamBenhContext _context;

        public BenhNhansController(datLichKhamBenhContext context)
        {
            _context = context;
        }

        // GET: BenhNhans
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var datLichKhamBenhContext = _context.BenhNhan.Include(b => b.TaiKhoan);
            return View(await datLichKhamBenhContext.ToListAsync());
        }

        // GET: BenhNhans/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (benhNhan == null)
            {
                return NotFound();
            }

            return View(benhNhan);
        }

        // GET: BenhNhans/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "TenDangNhap");
            return View();
        }

        // POST: BenhNhans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,HoTen,NgaySinh,GioiTinh,SoDienThoai,TaiKhoanId")] BenhNhan benhNhan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(benhNhan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "TenDangNhap", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // GET: BenhNhans/Edit/5
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan.FindAsync(id);
            if (benhNhan == null)
            {
                return NotFound();
            }
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "TenDangNhap", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // POST: BenhNhans/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HoTen,NgaySinh,GioiTinh,SoDienThoai,TaiKhoanId")] BenhNhan benhNhan)
        {
            if (id != benhNhan.Id)
            {
                return NotFound();
            }

            // Loại bỏ kiểm tra ModelState của các thuộc tính liên kết để tránh lỗi validation khi submit form
            ModelState.Remove("TaiKhoan");
            ModelState.Remove("LichHens");
            ModelState.Remove("PhieuKhamBenhs");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(benhNhan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BenhNhanExists(benhNhan.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                // Nếu là Admin sửa xong thì về danh sách, nếu là Patient sửa xong thì về Trang Chủ
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "TenDangNhap", benhNhan.TaiKhoanId);
            return View(benhNhan);
        }

        // GET: BenhNhans/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.BenhNhan == null)
            {
                return NotFound();
            }

            var benhNhan = await _context.BenhNhan
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (benhNhan == null)
            {
                return NotFound();
            }

            return View(benhNhan);
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> HoSoCuaToi()
        {
            var tenDangNhap = User.Identity.Name;

            // Tìm hồ sơ bệnh nhân dựa vào tên đăng nhập của tài khoản hiện tại
            var benhNhan = await _context.BenhNhan
                .Include(b => b.TaiKhoan)
                .FirstOrDefaultAsync(b => b.TaiKhoan.TenDangNhap == tenDangNhap);

            if (benhNhan == null)
            {
                return NotFound("Không tìm thấy hồ sơ bệnh nhân liên kết với tài khoản này.");
            }

            ViewData["TaiKhoanId"] = new SelectList(_context.Set<TaiKhoan>(), "Id", "TenDangNhap", benhNhan.TaiKhoanId);

            // Trả về trực tiếp giao diện Edit.cshtml hiện có của bạn
            return View("Edit", benhNhan);
        }

        // POST: BenhNhans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.BenhNhan == null)
            {
                return Problem("Entity set 'datLichKhamBenhContext.BenhNhan'  is null.");
            }
            var benhNhan = await _context.BenhNhan.FindAsync(id);
            if (benhNhan != null)
            {
                _context.BenhNhan.Remove(benhNhan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BenhNhanExists(int id)
        {
            return (_context.BenhNhan?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}