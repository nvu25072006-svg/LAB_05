using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormChinh : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private readonly ChuyenNganhBLL chuyenNganhBLL = new ChuyenNganhBLL();

        private int? idDangSua = null;
        private bool _dangNapCombo = false;

        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using var formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    khoaBLL.ThemMoi(formThemKhoa.TenKhoaMoi ?? "", null, null);
                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Không thể thêm khoa",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                var listStudent = sinhVienBLL.LayDanhSach();
                var rows = listStudent.Select(sv => new SinhVienRow
                {
                    Id = sv.Id,
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh,
                    NgaySinhText = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    DiemTB = sv.DiemTB,
                    DiemTBText = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.#") : "",
                    ChuyenNganhId = sv.ChuyenNganhId,
                    KhoaId = sv.ChuyenNganh?.KhoaId,
                    TenChuyenNganh = sv.ChuyenNganh != null ? sv.ChuyenNganh.TenChuyenNganh : "Chưa đăng ký",
                    TenKhoa = sv.ChuyenNganh?.Khoa != null ? sv.ChuyenNganh.Khoa.TenKhoa : ""
                }).ToList();

                dgvSinhVien.DataSource = rows;
                lblTongSinhVien.Text = $"Tổng số sinh viên: {rows.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                _dangNapCombo = true;
                var danhSachKhoa = khoaBLL.LayDanhSach();
                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
                cboKhoa.ValueMember = nameof(Khoa.Id);
                cboKhoa.DataSource = danhSachKhoa;
                if (cboKhoa.Items.Count > 0)
                {
                    cboKhoa.SelectedIndex = 0;
                }
                _dangNapCombo = false;
                LayDanhSachChuyenNganhTheoKhoa();
            }
            catch (Exception ex)
            {
                _dangNapCombo = false;
                MessageBox.Show(ex.Message, "Lỗi tải danh sách khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayDanhSachChuyenNganhTheoKhoa(int? chonChuyenNganhId = null)
        {
            try
            {
                var items = new List<ChuyenNganhOption>
                {
                    new ChuyenNganhOption { Id = null, TenHienThi = "-- Chưa đăng ký --" }
                };

                if (cboKhoa.SelectedItem is Khoa khoaChon)
                {
                    items.AddRange(chuyenNganhBLL.LayTheoKhoa(khoaChon.Id)
                        .Select(cn => new ChuyenNganhOption
                        {
                            Id = cn.Id,
                            TenHienThi = cn.TenChuyenNganh
                        }));
                }

                cboChuyenNganh.DisplayMember = nameof(ChuyenNganhOption.TenHienThi);
                cboChuyenNganh.ValueMember = nameof(ChuyenNganhOption.Id);
                cboChuyenNganh.DataSource = items;

                if (chonChuyenNganhId.HasValue)
                {
                    var match = items.FirstOrDefault(x => x.Id == chonChuyenNganhId.Value);
                    cboChuyenNganh.SelectedItem = match ?? items[0];
                }
                else
                {
                    cboChuyenNganh.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapCombo) return;
            LayDanhSachChuyenNganhTheoKhoa();
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            LayDanhSachChuyenNganhTheoKhoa();
            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int? chuyenNganhId = (cboChuyenNganh.SelectedItem as ChuyenNganhOption)?.Id;
                sinhVienBLL.ThemMoi(
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    rdoNam.Checked ? "Nam" : "Nữ",
                    chuyenNganhId,
                    txtDiemTB.Text);

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVienRow row) return;

            txtMaSV.Text = row.MaSV;
            txtHoTen.Text = row.HoTen;
            dtpNgaySinh.Value = row.NgaySinh;
            rdoNam.Checked = row.GioiTinh == "Nam";
            rdoNu.Checked = row.GioiTinh == "Nữ";
            txtDiemTB.Text = row.DiemTB.HasValue ? row.DiemTB.Value.ToString() : "";

            _dangNapCombo = true;
            if (row.KhoaId.HasValue)
            {
                foreach (var item in cboKhoa.Items)
                {
                    if (item is Khoa khoaItem && khoaItem.Id == row.KhoaId.Value)
                    {
                        cboKhoa.SelectedItem = khoaItem;
                        break;
                    }
                }
            }
            _dangNapCombo = false;
            LayDanhSachChuyenNganhTheoKhoa(row.ChuyenNganhId);

            idDangSua = row.Id;
            txtMaSV.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? chuyenNganhId = (cboChuyenNganh.SelectedItem as ChuyenNganhOption)?.Id;
                sinhVienBLL.CapNhat(
                    idDangSua.Value,
                    txtMaSV.Text,
                    txtHoTen.Text,
                    dtpNgaySinh.Value,
                    rdoNu.Checked ? "Nữ" : "Nam",
                    chuyenNganhId,
                    txtDiemTB.Text);

                LayDanhSachSinhVien();
                LamMoiForm();
                MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                sinhVienBLL.Xoa(idDangSua.Value);
                LayDanhSachSinhVien();
                LamMoiForm();
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa sinh viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void mnuQuanLyKhoa_Click(object? sender, EventArgs e)
        {
            using var frm = new FormQuanLyKhoa();
            frm.ShowDialog(this);
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private void mnuQuanLyChuyenNganh_Click(object? sender, EventArgs e)
        {
            using var frm = new FormQuanLyChuyenNganh();
            frm.ShowDialog(this);
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private void mnuDangKyChuyenNganh_Click(object? sender, EventArgs e)
        {
            using var frm = new FormDangKyChuyenNganh();
            frm.ShowDialog(this);
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private void mnuTimKiem_Click(object? sender, EventArgs e)
        {
            using var frm = new FormTraCuuSinhVien();
            frm.ShowDialog(this);
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private sealed class ChuyenNganhOption
        {
            public int? Id { get; set; }
            public string TenHienThi { get; set; } = string.Empty;
        }

        private sealed class SinhVienRow
        {
            public int Id { get; set; }
            public string MaSV { get; set; } = string.Empty;
            public string HoTen { get; set; } = string.Empty;
            public DateTime NgaySinh { get; set; }
            public string NgaySinhText { get; set; } = string.Empty;
            public string GioiTinh { get; set; } = string.Empty;
            public double? DiemTB { get; set; }
            public string DiemTBText { get; set; } = string.Empty;
            public int? ChuyenNganhId { get; set; }
            public int? KhoaId { get; set; }
            public string TenChuyenNganh { get; set; } = string.Empty;
            public string TenKhoa { get; set; } = string.Empty;
        }
    }
}
