using System;
using System.Collections.Generic;
using System.Globalization;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();

        public List<SinhVien> LayDanhSach()
        {
            return sinhVienDAL.LayDanhSach();
        }

        public SinhVien? LayTheoId(int id)
        {
            return sinhVienDAL.LayTheoId(id);
        }

        private void ValidateDuLieu(
            string maSV,
            string hoTen,
            string? diemTBText,
            out double? diemTB)
        {
            if (string.IsNullOrWhiteSpace(maSV))
            {
                throw new Exception("Mã sinh viên không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                throw new Exception("Họ tên sinh viên không được để trống.");
            }

            diemTB = null;
            if (!string.IsNullOrWhiteSpace(diemTBText))
            {
                string text = diemTBText.Trim().Replace(',', '.');
                if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double diem))
                {
                    throw new Exception("Điểm trung bình không hợp lệ.");
                }

                if (diem < 0 || diem > 10)
                {
                    throw new Exception("Điểm trung bình phải nằm trong khoảng 0 đến 10.");
                }

                diemTB = diem;
            }
        }

        public void ThemMoi(
            string maSV,
            string hoTen,
            DateTime ngaySinh,
            string gioiTinh,
            int? chuyenNganhId,
            string? diemTBText)
        {
            ValidateDuLieu(maSV, hoTen, diemTBText, out double? diemTB);
            string maChuan = maSV.Trim();

            if (sinhVienDAL.KiemTraTrungMa(maChuan))
            {
                throw new Exception($"Mã sinh viên \"{maChuan}\" đã tồn tại.");
            }

            sinhVienDAL.ThemMoi(new SinhVien
            {
                MaSV = maChuan,
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh.Date,
                GioiTinh = gioiTinh,
                ChuyenNganhId = chuyenNganhId > 0 ? chuyenNganhId : null,
                DiemTB = diemTB
            });
        }

        public void CapNhat(
            int id,
            string maSVHienTai,
            string hoTen,
            DateTime ngaySinh,
            string gioiTinh,
            int? chuyenNganhId,
            string? diemTBText)
        {
            ValidateDuLieu(maSVHienTai, hoTen, diemTBText, out double? diemTB);

            sinhVienDAL.CapNhat(new SinhVien
            {
                Id = id,
                MaSV = maSVHienTai.Trim(),
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh.Date,
                GioiTinh = gioiTinh,
                ChuyenNganhId = chuyenNganhId > 0 ? chuyenNganhId : null,
                DiemTB = diemTB
            });
        }

        public void Xoa(int id)
        {
            sinhVienDAL.Xoa(id);
        }

        public List<SinhVien> TimKiem(
            string? tuKhoaVanBan,
            int? khoaId,
            double diemTu,
            double diemDen,
            bool baoGomChuaCoDiem)
        {
            if (diemTu > diemDen)
            {
                throw new Exception("Điểm bắt đầu không được lớn hơn điểm kết thúc.");
            }

            return sinhVienDAL.TimKiem(tuKhoaVanBan, khoaId, diemTu, diemDen, baoGomChuaCoDiem);
        }

        public void DangKyChuyenNganh(int sinhVienId, int? chuyenNganhId)
        {
            if (sinhVienId <= 0)
            {
                throw new Exception("Vui lòng chọn sinh viên hợp lệ.");
            }

            if (!chuyenNganhId.HasValue || chuyenNganhId.Value <= 0)
            {
                throw new Exception("Vui lòng chọn chuyên ngành muốn đăng ký.");
            }

            sinhVienDAL.DangKyChuyenNganh(sinhVienId, chuyenNganhId.Value);
        }
    }
}
