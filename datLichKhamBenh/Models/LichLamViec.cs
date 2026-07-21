namespace datLichKhamBenh.Models
{
    public class LichLamViec
    {
        public int Id { get; set; }
        public int BacSiId { get; set; }
        public BacSi BacSi { get; set; }
        public DateTime NgayLamViec { get; set; }
        public TimeSpan KhungGio { get; set; }
        public bool IsTrong { get; set; } = true;
    }
}
