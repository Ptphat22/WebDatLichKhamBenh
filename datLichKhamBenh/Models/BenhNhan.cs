namespace datLichKhamBenh.Models
{
    public class BenhNhan
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public int TaiKhoanId { get; set; }
        public TaiKhoan TaiKhoan { get; set; }
        public ICollection<LichHen> LichHens { get; set; }
    }
}
