using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
                .Include(sv => sv.ChuyenNganh)
                    .ThenInclude(cn => cn!.Khoa)
                .OrderBy(sv => sv.MaSV)
                .ToList();
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
                .Include(sv => sv.ChuyenNganh)
                    .ThenInclude(cn => cn!.Khoa)
                .FirstOrDefault(sv => sv.Id == id);
        }

        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Any(sv => sv.MaSV == maSV);
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == sv.Id);
            if (svTrongDb == null)
            {
                throw new KeyNotFoundException("Không tìm thấy sinh viên cần cập nhật.");
            }

            svTrongDb.HoTen = sv.HoTen;
            svTrongDb.NgaySinh = sv.NgaySinh;
            svTrongDb.GioiTinh = sv.GioiTinh;
            svTrongDb.ChuyenNganhId = sv.ChuyenNganhId;
            svTrongDb.DiemTB = sv.DiemTB;
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == id);
            if (svTrongDb == null)
            {
                return;
            }

            db.SinhViens.Remove(svTrongDb);
            db.SaveChanges();
        }

        public List<SinhVien> TimKiem(
            string? tuKhoaVanBan,
            int? khoaId,
            double diemTu,
            double diemDen,
            bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();
            IQueryable<SinhVien> truyVan = db.SinhViens
                .Include(sv => sv.ChuyenNganh)
                    .ThenInclude(cn => cn!.Khoa);

            if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
            {
                var keyword = tuKhoaVanBan.Trim().ToLower();
                truyVan = truyVan.Where(sv =>
                    sv.MaSV.ToLower().Contains(keyword) ||
                    sv.HoTen.ToLower().Contains(keyword));
            }

            if (khoaId.HasValue && khoaId.Value > 0)
            {
                truyVan = truyVan.Where(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId.Value);
            }

            var danhSachTam = truyVan.OrderBy(sv => sv.MaSV).ToList();

            return danhSachTam
                .Where(sv => sv.DiemTB.HasValue
                    ? (sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen)
                    : baoGomChuaCoDiem)
                .ToList();
        }

        public void DangKyChuyenNganh(int sinhVienId, int? chuyenNganhId)
        {
            using var db = new QuanLySinhVienDbContext();
            var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == sinhVienId);
            if (svTrongDb == null)
            {
                throw new KeyNotFoundException("Không tìm thấy sinh viên.");
            }

            svTrongDb.ChuyenNganhId = chuyenNganhId;
            db.SaveChanges();
        }
    }
}
