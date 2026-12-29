using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormQuanLyChuyenNganh : Form
    {
        private readonly ChuyenNganhBLL chuyenNganhBLL = new ChuyenNganhBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private int? idDangSua = null;

        public FormQuanLyChuyenNganh()
        {
            InitializeComponent();
            dgvChuyenNganh.AutoGenerateColumns = false;
            Load += FormQuanLyChuyenNganh_Load;
            dgvChuyenNganh.CellClick += dgvChuyenNganh_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
        }

        private void FormQuanLyChuyenNganh_Load(object? sender, EventArgs e)
        {
            TaiDanhSachKhoa();
            LamMoiForm();
            TaiDanhSachChuyenNganh();
        }

        private void TaiDanhSachKhoa()
        {
            try
            {
                var dsKhoa = khoaBLL.LayDanhSach();
                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
                cboKhoa.ValueMember = nameof(Khoa.Id);
                cboKhoa.DataSource = dsKhoa;
                if (cboKhoa.Items.Count > 0)
                {
                    cboKhoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachChuyenNganh()
        {
            try
            {
                var ds = chuyenNganhBLL.LayDanhSach()
                    .Select(cn => new ChuyenNganhRow
                    {
                        Id = cn.Id,
                        TenChuyenNganh = cn.TenChuyenNganh,
                        KhoaId = cn.KhoaId,
                        TenKhoa = cn.Khoa != null ? cn.Khoa.TenKhoa : ""
                    })
                    .ToList();

                dgvChuyenNganh.DataSource = ds;
                lblTongChuyenNganh.Text = $"Tổng số Chuyên ngành: {ds.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            txtTenChuyenNganh.Clear();
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            idDangSua = null;
            dgvChuyenNganh.ClearSelection();
            txtTenChuyenNganh.Focus();
        }

        private void dgvChuyenNganh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvChuyenNganh.Rows[e.RowIndex].DataBoundItem is not ChuyenNganhRow row) return;

            idDangSua = row.Id;
            txtTenChuyenNganh.Text = row.TenChuyenNganh;

            if (row.KhoaId.HasValue)
            {
                foreach (var item in cboKhoa.Items)
                {
                    if (item is Khoa khoa && khoa.Id == row.KhoaId.Value)
                    {
                        cboKhoa.SelectedItem = khoa;
                        break;
                    }
                }
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                int? khoaId = (cboKhoa.SelectedItem as Khoa)?.Id;
                chuyenNganhBLL.ThemMoi(txtTenChuyenNganh.Text, khoaId);
                TaiDanhSachChuyenNganh();
                LamMoiForm();
                MessageBox.Show("Thêm chuyên ngành thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành cần sửa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? khoaId = (cboKhoa.SelectedItem as Khoa)?.Id;
                chuyenNganhBLL.CapNhat(idDangSua.Value, txtTenChuyenNganh.Text, khoaId);
                TaiDanhSachChuyenNganh();
                LamMoiForm();
                MessageBox.Show("Cập nhật chuyên ngành thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành cần xóa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chuyên ngành này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                chuyenNganhBLL.Xoa(idDangSua.Value);
                TaiDanhSachChuyenNganh();
                LamMoiForm();
                MessageBox.Show("Xóa chuyên ngành thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
            TaiDanhSachKhoa();
            TaiDanhSachChuyenNganh();
        }

        private sealed class ChuyenNganhRow
        {
            public int Id { get; set; }
            public string TenChuyenNganh { get; set; } = string.Empty;
            public int? KhoaId { get; set; }
            public string TenKhoa { get; set; } = string.Empty;
        }
    }
}
