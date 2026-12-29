using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas
                .OrderBy(k => k.TenKhoa)
                .ToList();
        }

        public Khoa? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.FirstOrDefault(k => k.Id == id);
        }

        public bool KiemTraTrungTen(string tenKhoa, int? idLoaiTru = null)
        {
            using var db = new QuanLySinhVienDbContext();
            var query = db.Khoas.Where(k => k.TenKhoa == tenKhoa);
            if (idLoaiTru.HasValue)
            {
                query = query.Where(k => k.Id != idLoaiTru.Value);
            }
            return query.Any();
        }

        public void ThemMoi(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void CapNhat(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            var khoaTrongDb = db.Khoas.FirstOrDefault(k => k.Id == khoa.Id);
            if (khoaTrongDb == null)
            {
                throw new KeyNotFoundException("Không tìm thấy khoa cần cập nhật.");
            }

            khoaTrongDb.TenKhoa = khoa.TenKhoa;
            khoaTrongDb.NamThanhLap = khoa.NamThanhLap;
            khoaTrongDb.TongSoGiangVien = khoa.TongSoGiangVien;
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var khoaTrongDb = db.Khoas.FirstOrDefault(k => k.Id == id);
            if (khoaTrongDb == null)
            {
                return;
            }

            db.Khoas.Remove(khoaTrongDb);
            db.SaveChanges();
        }

        public int DemSoChuyenNganhThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs.Count(cn => cn.KhoaId == khoaId);
        }

        public int DemSoSinhVienThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId);
        }
    }
}
