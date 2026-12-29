using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class ChuyenNganhDAL
    {
        public List<ChuyenNganh> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs
                .Include(cn => cn.Khoa)
                .OrderBy(cn => cn.Id)
                .ToList();
        }

        public List<ChuyenNganh> LayTheoKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs
                .Include(cn => cn.Khoa)
                .Where(cn => cn.KhoaId == khoaId)
                .OrderBy(cn => cn.TenChuyenNganh)
                .ToList();
        }

        public ChuyenNganh? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs
                .Include(cn => cn.Khoa)
                .FirstOrDefault(cn => cn.Id == id);
        }

        public bool KiemTraTrungTen(string tenChuyenNganh, int? khoaId, int? idLoaiTru = null)
        {
            using var db = new QuanLySinhVienDbContext();
            var query = db.ChuyenNganhs.Where(cn =>
                cn.TenChuyenNganh == tenChuyenNganh && cn.KhoaId == khoaId);
            if (idLoaiTru.HasValue)
            {
                query = query.Where(cn => cn.Id != idLoaiTru.Value);
            }
            return query.Any();
        }

        public void ThemMoi(ChuyenNganh chuyenNganh)
        {
            using var db = new QuanLySinhVienDbContext();
            db.ChuyenNganhs.Add(chuyenNganh);
            db.SaveChanges();
        }

        public void CapNhat(ChuyenNganh chuyenNganh)
        {
            using var db = new QuanLySinhVienDbContext();
            var cnTrongDb = db.ChuyenNganhs.FirstOrDefault(cn => cn.Id == chuyenNganh.Id);
            if (cnTrongDb == null)
            {
                throw new KeyNotFoundException("Không tìm thấy chuyên ngành cần cập nhật.");
            }

            cnTrongDb.TenChuyenNganh = chuyenNganh.TenChuyenNganh;
            cnTrongDb.KhoaId = chuyenNganh.KhoaId;
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var cnTrongDb = db.ChuyenNganhs.FirstOrDefault(cn => cn.Id == id);
            if (cnTrongDb == null)
            {
                return;
            }

            db.ChuyenNganhs.Remove(cnTrongDb);
            db.SaveChanges();
        }

        public int DemSoSinhVienThuocChuyenNganh(int chuyenNganhId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.ChuyenNganhId == chuyenNganhId);
        }
    }
}
