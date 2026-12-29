using System.ComponentModel;

namespace QuanLySinhVien.DAL.Models
{
    public class ChuyenNganh
    {
        public int Id { get; set; }

        [DisplayName("Tên chuyên ngành")]
        public string TenChuyenNganh { get; set; } = "";

        [Browsable(false)]
        public int? KhoaId { get; set; }

        public Khoa? Khoa { get; set; }

        public override string ToString()
        {
            return TenChuyenNganh;
        }
    }
}
