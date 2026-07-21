namespace datLichKhamBenh.Models
{
    public class ChuyenKhoa
    {
        public int Id { get; set; }
        public string TenChuyenKhoa { get; set; }
        public string MoTa { get; set; }
        public ICollection<BacSi> BacSis { get; set; }
    }
}
