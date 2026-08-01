using System.Collections.Generic;

namespace datLichKhamBenh.Models
{
    public class ChuyenKhoa
    {
        public int Id { get; set; }
        public string TenChuyenKhoa { get; set; }
        public string MoTa { get; set; }

        // Cột lưu giá tiền khám riêng của chuyên khoa
        public decimal GiaKham { get; set; }

        public ICollection<BacSi> BacSis { get; set; }
        public ICollection<LichHen> LichHens { get; set; }
    }
}