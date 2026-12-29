using QuanLySinhVien.BLL;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormQuanLyKhoa : Form
    {
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private int? idDangSua = null;

        public FormQuanLyKhoa()
        {
            InitializeComponent();
            dgvKhoa.AutoGenerateColumns = false;
            chkNamThanhLapChuaRo.CheckedChanged += (_, _) =>
                numNamThanhLap.Enabled = !chkNamThanhLapChuaRo.Checked;
            chkTongSoGiangVienChuaRo.CheckedChanged += (_, _) =>
                numTongSoGiangVien.Enabled = !chkTongSoGiangVienChuaRo.Checked;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            Load += FormQuanLyKhoa_Load;
        }

        private void FormQuanLyKhoa_Load(object? sender, EventArgs e)
        {
            LamMoiForm();
            LayDanhSachKhoa();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                var ds = khoaBLL.LayDanhSach()
                    .Select(k => new KhoaRow
                    {
                        Id = k.Id,
                        TenKhoa = k.TenKhoa,
                        NamThanhLapText = k.NamThanhLap.HasValue ? k.NamThanhLap.Value.ToString() : "Chưa có",
                        TongSoGiangVienText = k.TongSoGiangVien.HasValue ? k.TongSoGiangVien.Value.ToString() : "Chưa có",
                        NamThanhLap = k.NamThanhLap,
                        TongSoGiangVien = k.TongSoGiangVien
                    })
                    .ToList();

                dgvKhoa.DataSource = ds;
                lblTongKhoa.Text = $"Tổng số Khoa: {ds.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi tải dữ liệu";
                MessageBox.Show(ex.Message, "Lỗi tải danh sách khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            txtTenKhoa.Clear();
            numNamThanhLap.Value = 1900;
            numTongSoGiangVien.Value = 0;
            chkNamThanhLapChuaRo.Checked = true;
            chkTongSoGiangVienChuaRo.Checked = true;
            numNamThanhLap.Enabled = false;
            numTongSoGiangVien.Enabled = false;
            idDangSua = null;
            dgvKhoa.ClearSelection();
            txtTenKhoa.Focus();
        }

        private void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvKhoa.Rows[e.RowIndex].DataBoundItem is not KhoaRow row) return;

            idDangSua = row.Id;
            txtTenKhoa.Text = row.TenKhoa;

            if (row.NamThanhLap.HasValue)
            {
                chkNamThanhLapChuaRo.Checked = false;
                numNamThanhLap.Value = Math.Clamp(row.NamThanhLap.Value, numNamThanhLap.Minimum, numNamThanhLap.Maximum);
            }
            else
            {
                chkNamThanhLapChuaRo.Checked = true;
                numNamThanhLap.Value = 1900;
            }

            if (row.TongSoGiangVien.HasValue)
            {
                chkTongSoGiangVienChuaRo.Checked = false;
                numTongSoGiangVien.Value = Math.Clamp(row.TongSoGiangVien.Value, numTongSoGiangVien.Minimum, numTongSoGiangVien.Maximum);
            }
            else
            {
                chkTongSoGiangVienChuaRo.Checked = true;
                numTongSoGiangVien.Value = 0;
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                int? namThanhLap = chkNamThanhLapChuaRo.Checked ? null : (int)numNamThanhLap.Value;
                int? tongGiangVien = chkTongSoGiangVienChuaRo.Checked ? null : (int)numTongSoGiangVien.Value;

                khoaBLL.ThemMoi(txtTenKhoa.Text, namThanhLap, tongGiangVien);

                LayDanhSachKhoa();
                LamMoiForm();
                MessageBox.Show("Thêm khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? namThanhLap = chkNamThanhLapChuaRo.Checked ? null : (int)numNamThanhLap.Value;
                int? tongGiangVien = chkTongSoGiangVienChuaRo.Checked ? null : (int)numTongSoGiangVien.Value;

                khoaBLL.CapNhat(idDangSua.Value, txtTenKhoa.Text, namThanhLap, tongGiangVien);

                LayDanhSachKhoa();
                LamMoiForm();
                MessageBox.Show("Cập nhật khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!idDangSua.HasValue)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa trên danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                khoaBLL.Xoa(idDangSua.Value);

                LayDanhSachKhoa();
                LamMoiForm();
                MessageBox.Show("Xóa khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa khoa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
            LayDanhSachKhoa();
        }

        private sealed class KhoaRow
        {
            public int Id { get; set; }
            public string TenKhoa { get; set; } = string.Empty;
            public string NamThanhLapText { get; set; } = "Chưa có";
            public string TongSoGiangVienText { get; set; } = "Chưa có";
            public int? NamThanhLap { get; set; }
            public int? TongSoGiangVien { get; set; }
        }
    }
}
