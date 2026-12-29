using System;
using System.Collections.Generic;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL khoaDAL = new KhoaDAL();

        public List<Khoa> LayDanhSach()
        {
            return khoaDAL.LayDanhSach();
        }

        public Khoa? LayTheoId(int id)
        {
            return khoaDAL.LayTheoId(id);
        }

        private void ValidateDuLieu(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                throw new Exception("Tên khoa không được để trống.");
            }

            if (namThanhLap.HasValue)
            {
                int namHienTai = DateTime.Now.Year;
                if (namThanhLap.Value < 1900 || namThanhLap.Value > namHienTai)
                {
                    throw new Exception("Năm thành lập phải nằm trong khoảng 1900 đến " + namHienTai + ".");
                }
            }

            if (tongSoGiangVien.HasValue && tongSoGiangVien.Value < 0)
            {
                throw new Exception("Tổng số giảng viên không được là số âm.");
            }
        }

        public void ThemMoi(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
            string tenChuan = tenKhoa.Trim();

            if (khoaDAL.KiemTraTrungTen(tenChuan))
            {
                throw new Exception("Tên khoa đã tồn tại.");
            }

            khoaDAL.ThemMoi(new Khoa
            {
                TenKhoa = tenChuan,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
        }

        public void CapNhat(int id, string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
        {
            ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);
            string tenChuan = tenKhoa.Trim();

            if (khoaDAL.KiemTraTrungTen(tenChuan, id))
            {
                throw new Exception("Tên khoa đã tồn tại.");
            }

            khoaDAL.CapNhat(new Khoa
            {
                Id = id,
                TenKhoa = tenChuan,
                NamThanhLap = namThanhLap,
                TongSoGiangVien = tongSoGiangVien
            });
        }

        public void Xoa(int id)
        {
            int soChuyenNganh = khoaDAL.DemSoChuyenNganhThuocKhoa(id);
            if (soChuyenNganh > 0)
            {
                throw new Exception("Không thể xóa khoa vì hiện còn " + soChuyenNganh + " chuyên ngành thuộc khoa này.");
            }

            int soSinhVien = khoaDAL.DemSoSinhVienThuocKhoa(id);
            if (soSinhVien > 0)
            {
                throw new Exception("Không thể xóa khoa vì hiện còn " + soSinhVien + " sinh viên thuộc khoa này.");
            }

            khoaDAL.Xoa(id);
        }
    }
}
