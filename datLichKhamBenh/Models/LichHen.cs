using System;

namespace datLichKhamBenh.Models
{
    public class LichHen
    {
        public int Id { get; set; }
        public int BenhNhanId { get; set; }
        public BenhNhan BenhNhan { get; set; }
        public int BacSiId { get; set; }
        public BacSi BacSi { get; set; }
        public DateTime NgayHen { get; set; }
        public TimeSpan GioHen { get; set; }
        public string LyDoKham { get; set; }
        public string TrangThai { get; set; } = "ChoXacNhan";
        public string? GhiChu { get; set; }

        public decimal SoTien { get; set; } 
        public bool TrangThaiThanhToan { get; set; } = false;
        public string? PhuongThucThanhToan { get; set; } 
        public DateTime? ThoiGianThanhToan { get; set; }
        public string? NhanVienThuTien { get; set; }
    }
}