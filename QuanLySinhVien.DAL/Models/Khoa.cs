using System.Collections.Generic;

namespace QuanLySinhVien.DAL.Models
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public int? NamThanhLap { get; set; }
        public int? TongSoGiangVien { get; set; }
        public ICollection<ChuyenNganh> ChuyenNganhs { get; set; } = new List<ChuyenNganh>();

        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
