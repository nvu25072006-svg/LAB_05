using QuanLySinhVien.BLL;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormTraCuuSinhVien : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private bool _dangKhoiTao = true;

        public FormTraCuuSinhVien()
        {
            InitializeComponent();
            Load += FormTraCuuSinhVien_Load;
            txtTuKhoa.TextChanged += (_, _) => LocDanhSach();
            cboKhoaLoc.SelectedIndexChanged += (_, _) => LocDanhSach();
            numDiemTu.ValueChanged += (_, _) => LocDanhSach();
            numDiemDen.ValueChanged += (_, _) => LocDanhSach();
            chkBaoGomChuaCoDiem.CheckedChanged += (_, _) => LocDanhSach();
            btnXoaBoLoc.Click += (_, _) => XoaBoLoc();
        }

        private void FormTraCuuSinhVien_Load(object? sender, EventArgs e)
        {
            TaiDanhSachKhoa();
            _dangKhoiTao = false;
            LocDanhSach();
        }

        private void TaiDanhSachKhoa()
        {
            try
            {
                var items = new List<KhoaFilterItem>
                {
                    new KhoaFilterItem { Id = null, TenKhoa = "-- Tất cả Khoa --" }
                };

                items.AddRange(khoaBLL.LayDanhSach()
                    .Select(k => new KhoaFilterItem { Id = k.Id, TenKhoa = k.TenKhoa }));

                cboKhoaLoc.DisplayMember = nameof(KhoaFilterItem.TenKhoa);
                cboKhoaLoc.ValueMember = nameof(KhoaFilterItem.Id);
                cboKhoaLoc.DataSource = items;
                cboKhoaLoc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaBoLoc()
        {
            _dangKhoiTao = true;
            txtTuKhoa.Clear();
            cboKhoaLoc.SelectedIndex = 0;
            numDiemTu.Value = 0M;
            numDiemDen.Value = 10M;
            chkBaoGomChuaCoDiem.Checked = true;
            _dangKhoiTao = false;
            LocDanhSach();
        }

        private void LocDanhSach()
        {
            if (_dangKhoiTao) return;

            try
            {
                double diemTu = (double)numDiemTu.Value;
                double diemDen = (double)numDiemDen.Value;
                int? khoaId = (cboKhoaLoc.SelectedItem as KhoaFilterItem)?.Id;

                var ketQua = sinhVienBLL.TimKiem(
                        txtTuKhoa.Text,
                        khoaId,
                        diemTu,
                        diemDen,
                        chkBaoGomChuaCoDiem.Checked)
                    .Select(sv => new KetQuaRow
                    {
                        Id = sv.Id,
                        MaSV = sv.MaSV,
                        HoTen = sv.HoTen,
                        NgaySinhText = sv.NgaySinh.ToString("dd/MM/yyyy"),
                        GioiTinh = sv.GioiTinh,
                        DiemTBText = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.#") : "",
                        TenChuyenNganh = sv.ChuyenNganh != null ? sv.ChuyenNganh.TenChuyenNganh : "Chưa đăng ký",
                        TenKhoa = sv.ChuyenNganh?.Khoa != null ? sv.ChuyenNganh.Khoa.TenKhoa : ""
                    })
                    .ToList();

                dgvKetQua.DataSource = ketQua;
                lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể tra cứu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class KhoaFilterItem
        {
            public int? Id { get; set; }
            public string TenKhoa { get; set; } = string.Empty;
        }

        private sealed class KetQuaRow
        {
            public int Id { get; set; }
            public string MaSV { get; set; } = string.Empty;
            public string HoTen { get; set; } = string.Empty;
            public string NgaySinhText { get; set; } = string.Empty;
            public string GioiTinh { get; set; } = string.Empty;
            public string DiemTBText { get; set; } = string.Empty;
            public string TenChuyenNganh { get; set; } = string.Empty;
            public string TenKhoa { get; set; } = string.Empty;
        }
    }
}
