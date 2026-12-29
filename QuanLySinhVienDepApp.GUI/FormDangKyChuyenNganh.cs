using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormDangKyChuyenNganh : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private readonly KhoaBLL khoaBLL = new KhoaBLL();
        private readonly ChuyenNganhBLL chuyenNganhBLL = new ChuyenNganhBLL();

        private bool _dangNap = false;

        public FormDangKyChuyenNganh()
        {
            InitializeComponent();
            Load += FormDangKyChuyenNganh_Load;
            cboSinhVien.SelectedIndexChanged += cboSinhVien_SelectedIndexChanged;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            btnDangKy.Click += btnDangKy_Click;
            btnDong.Click += (_, _) => Close();
        }

        private void FormDangKyChuyenNganh_Load(object? sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu(int? giuSinhVienId = null)
        {
            try
            {
                _dangNap = true;

                var dsKhoa = khoaBLL.LayDanhSach();
                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
                cboKhoa.ValueMember = nameof(Khoa.Id);
                cboKhoa.DataSource = dsKhoa;

                var dsSinhVien = sinhVienBLL.LayDanhSach()
                    .Select(sv => new SinhVienOption
                    {
                        Id = sv.Id,
                        TenHienThi = $"{sv.MaSV} - {sv.HoTen}",
                        ChuyenNganhId = sv.ChuyenNganhId,
                        KhoaId = sv.ChuyenNganh?.KhoaId,
                        MoTaHienTai = sv.ChuyenNganh != null
                            ? (sv.ChuyenNganh.Khoa != null
                                ? $"{sv.ChuyenNganh.TenChuyenNganh} ({sv.ChuyenNganh.Khoa.TenKhoa})"
                                : sv.ChuyenNganh.TenChuyenNganh)
                            : "Chưa đăng ký"
                    })
                    .ToList();

                cboSinhVien.DataSource = null;
                cboSinhVien.DisplayMember = nameof(SinhVienOption.TenHienThi);
                cboSinhVien.ValueMember = nameof(SinhVienOption.Id);
                cboSinhVien.DataSource = dsSinhVien;

                if (giuSinhVienId.HasValue)
                {
                    var match = dsSinhVien.FirstOrDefault(sv => sv.Id == giuSinhVienId.Value);
                    if (match != null) cboSinhVien.SelectedItem = match;
                }

                _dangNap = false;
                CapNhatThongTinSinhVienDangChon();
            }
            catch (Exception ex)
            {
                _dangNap = false;
                MessageBox.Show(ex.Message, "Lỗi tải dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiChuyenNganhTheoKhoa(int? chonChuyenNganhId = null)
        {
            try
            {
                var dsCN = new List<ChuyenNganh>();
                if (cboKhoa.SelectedItem is Khoa khoaChon)
                {
                    dsCN = chuyenNganhBLL.LayTheoKhoa(khoaChon.Id);
                }

                cboChuyenNganh.DataSource = null;
                cboChuyenNganh.DisplayMember = nameof(ChuyenNganh.TenChuyenNganh);
                cboChuyenNganh.ValueMember = nameof(ChuyenNganh.Id);
                cboChuyenNganh.DataSource = dsCN;

                if (chonChuyenNganhId.HasValue)
                {
                    var match = dsCN.FirstOrDefault(cn => cn.Id == chonChuyenNganhId.Value);
                    if (match != null) cboChuyenNganh.SelectedItem = match;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatThongTinSinhVienDangChon()
        {
            if (cboSinhVien.SelectedItem is not SinhVienOption sv)
            {
                lblHienTaiValue.Text = "Chưa có sinh viên";
                TaiChuyenNganhTheoKhoa();
                return;
            }

            lblHienTaiValue.Text = sv.MoTaHienTai;

            _dangNap = true;
            if (sv.KhoaId.HasValue)
            {
                foreach (var item in cboKhoa.Items)
                {
                    if (item is Khoa khoa && khoa.Id == sv.KhoaId.Value)
                    {
                        cboKhoa.SelectedItem = khoa;
                        break;
                    }
                }
            }
            else if (cboKhoa.Items.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
            _dangNap = false;

            TaiChuyenNganhTheoKhoa(sv.ChuyenNganhId);
        }

        private void cboSinhVien_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNap) return;
            CapNhatThongTinSinhVienDangChon();
        }

        private void cboKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNap) return;
            TaiChuyenNganhTheoKhoa();
        }

        private void btnDangKy_Click(object? sender, EventArgs e)
        {
            try
            {
                int sinhVienId = (cboSinhVien.SelectedItem as SinhVienOption)?.Id ?? 0;
                int? chuyenNganhId = (cboChuyenNganh.SelectedItem as ChuyenNganh)?.Id;

                sinhVienBLL.DangKyChuyenNganh(sinhVienId, chuyenNganhId);

                MessageBox.Show("Đăng ký chuyên ngành thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDuLieu(sinhVienId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể đăng ký chuyên ngành",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class SinhVienOption
        {
            public int Id { get; set; }
            public string TenHienThi { get; set; } = string.Empty;
            public int? ChuyenNganhId { get; set; }
            public int? KhoaId { get; set; }
            public string MoTaHienTai { get; set; } = "Chưa đăng ký";
        }
    }
}
