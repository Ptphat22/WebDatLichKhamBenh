namespace datLichKhamBenh.Models
{
    public class BacSi
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public int ChuyenKhoaId { get; set; }
        public ChuyenKhoa ChuyenKhoa { get; set; }
        public int TaiKhoanId { get; set; }
        public TaiKhoan TaiKhoan { get; set; }
        public ICollection<LichLamViec> LichLamViecs { get; set; }
        public ICollection<LichHen> LichHens { get; set; }
    }
}
