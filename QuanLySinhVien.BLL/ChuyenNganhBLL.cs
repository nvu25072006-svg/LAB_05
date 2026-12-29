using System;
using System.Collections.Generic;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class ChuyenNganhBLL
    {
        private readonly ChuyenNganhDAL chuyenNganhDAL = new ChuyenNganhDAL();

        public List<ChuyenNganh> LayDanhSach()
        {
            return chuyenNganhDAL.LayDanhSach();
        }

        public List<ChuyenNganh> LayTheoKhoa(int khoaId)
        {
            return chuyenNganhDAL.LayTheoKhoa(khoaId);
        }

        public ChuyenNganh? LayTheoId(int id)
        {
            return chuyenNganhDAL.LayTheoId(id);
        }

        private void ValidateDuLieu(string tenChuyenNganh, int? khoaId)
        {
            if (string.IsNullOrWhiteSpace(tenChuyenNganh))
            {
                throw new Exception("Tên chuyên ngành không được để trống.");
            }

            if (!khoaId.HasValue || khoaId.Value <= 0)
            {
                throw new Exception("Vui lòng chọn khoa hợp lệ.");
            }
        }

        public void ThemMoi(string tenChuyenNganh, int? khoaId)
        {
            ValidateDuLieu(tenChuyenNganh, khoaId);
            string tenChuan = tenChuyenNganh.Trim();

            if (chuyenNganhDAL.KiemTraTrungTen(tenChuan, khoaId))
            {
                throw new Exception("Tên chuyên ngành đã tồn tại trong khoa này.");
            }

            chuyenNganhDAL.ThemMoi(new ChuyenNganh
            {
                TenChuyenNganh = tenChuan,
                KhoaId = khoaId
            });
        }

        public void CapNhat(int id, string tenChuyenNganh, int? khoaId)
        {
            ValidateDuLieu(tenChuyenNganh, khoaId);
            string tenChuan = tenChuyenNganh.Trim();

            if (chuyenNganhDAL.KiemTraTrungTen(tenChuan, khoaId, id))
            {
                throw new Exception("Tên chuyên ngành đã tồn tại trong khoa này.");
            }

            chuyenNganhDAL.CapNhat(new ChuyenNganh
            {
                Id = id,
                TenChuyenNganh = tenChuan,
                KhoaId = khoaId
            });
        }

        public void Xoa(int id)
        {
            int soSinhVien = chuyenNganhDAL.DemSoSinhVienThuocChuyenNganh(id);
            if (soSinhVien > 0)
            {
                throw new Exception("Không thể xóa chuyên ngành vì hiện còn " + soSinhVien + " sinh viên đang theo học.");
            }

            chuyenNganhDAL.Xoa(id);
        }
    }
}
