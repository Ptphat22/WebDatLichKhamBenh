using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using datLichKhamBenh.Models;

namespace datLichKhamBenh.Data
{
    public class datLichKhamBenhContext : DbContext
    {
        public datLichKhamBenhContext (DbContextOptions<datLichKhamBenhContext> options)
            : base(options)
        {
        }

        public DbSet<datLichKhamBenh.Models.BacSi> BacSi { get; set; } = default!;

        public DbSet<datLichKhamBenh.Models.BenhNhan>? BenhNhan { get; set; }

        public DbSet<datLichKhamBenh.Models.ChuyenKhoa>? ChuyenKhoa { get; set; }

        public DbSet<datLichKhamBenh.Models.LichHen>? LichHen { get; set; }

        public DbSet<datLichKhamBenh.Models.LichLamViec>? LichLamViec { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // BỔ SUNG ĐOẠN NÀY ĐỂ SỬA LỖI MULTIPLE CASCADE PATHS
            modelBuilder.Entity<LichHen>()
                .HasOne(lh => lh.BenhNhan)
                .WithMany(bn => bn.LichHens)
                .HasForeignKey(lh => lh.BenhNhanId)
                .OnDelete(DeleteBehavior.Restrict); // Thay đổi từ Cascade sang Restrict

            modelBuilder.Entity<LichHen>()
                .HasOne(lh => lh.BacSi)
                .WithMany(bs => bs.LichHens)
                .HasForeignKey(lh => lh.BacSiId)
                .OnDelete(DeleteBehavior.Restrict); // Thay đổi từ Cascade sang Restrict


            modelBuilder.Entity<ChuyenKhoa>().HasData(
                new ChuyenKhoa { Id = 1, TenChuyenKhoa = "Khoa Nội", MoTa = "Khám nội tổng quát" },
                new ChuyenKhoa { Id = 2, TenChuyenKhoa = "Khoa Nhi", MoTa = "Chăm sóc sức khỏe trẻ em" }
            );

            // 2. Chèn dữ liệu mẫu cho Tài Khoản (Mật khẩu để đơn giản tạm thời để text thô)
            modelBuilder.Entity<TaiKhoan>().HasData(
                new TaiKhoan { Id = 1, TenDangNhap = "admin", MatKhau = "123", VaiTro = "Admin" },
                new TaiKhoan { Id = 2, TenDangNhap = "nhanvien", MatKhau = "123", VaiTro = "Receptionist" },
                new TaiKhoan { Id = 3, TenDangNhap = "bacsi1", MatKhau = "123", VaiTro = "Doctor" }
            );

            // 3. Chèn dữ liệu mẫu cho Bác Sĩ (Liên kết với TaiKhoanId = 3 và ChuyenKhoaId = 1)
            modelBuilder.Entity<BacSi>().HasData(
                new BacSi { Id = 1, HoTen = "Nguyễn Văn A", SoDienThoai = "0987654321", Email = "basaia@gmail.com", ChuyenKhoaId = 1, TaiKhoanId = 3 }
            );
        }

        public DbSet<datLichKhamBenh.Models.TaiKhoan>? TaiKhoan { get; set; }
    }
}
