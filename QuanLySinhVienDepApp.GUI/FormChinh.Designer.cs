namespace QuanLySinhVienDepApp.GUI
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer? components = null;
        private MenuStrip menuStripChinh = null!;
        private ToolStripMenuItem menuTap = null!;
        private ToolStripMenuItem menuDuLieu = null!;
        private ToolStripMenuItem menuQuanLyKhoa = null!;
        private ToolStripMenuItem menuQuanLyChuyenNganh = null!;
        private ToolStripMenuItem menuDangKyChuyenNganh = null!;
        private ToolStripMenuItem menuTimKiem = null!;
        private StatusStrip statusStripChinh = null!;
        private ToolStripStatusLabel lblTrangThai = null!;
        private ToolStripStatusLabel lblTongSinhVien = null!;
        private Label lblTieuDe = null!;
        private GroupBox grpThongTinSV = null!;
        private Label lblMaSV = null!;
        private TextBox txtMaSV = null!;
        private Label lblHoTen = null!;
        private TextBox txtHoTen = null!;
        private Label lblNgaySinh = null!;
        private DateTimePicker dtpNgaySinh = null!;
        private Label lblGioiTinh = null!;
        private RadioButton rdoNam = null!;
        private RadioButton rdoNu = null!;
        private Label lblKhoa = null!;
        private ComboBox cboKhoa = null!;
        private Button btnThemKhoa = null!;
        private Label lblChuyenNganh = null!;
        private ComboBox cboChuyenNganh = null!;
        private Label lblDiemTB = null!;
        private TextBox txtDiemTB = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private DataGridView dgvSinhVien = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripChinh = new MenuStrip();
            menuTap = new ToolStripMenuItem();
            menuDuLieu = new ToolStripMenuItem();
            menuQuanLyKhoa = new ToolStripMenuItem();
            menuQuanLyChuyenNganh = new ToolStripMenuItem();
            menuDangKyChuyenNganh = new ToolStripMenuItem();
            menuTimKiem = new ToolStripMenuItem();
            statusStripChinh = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSinhVien = new ToolStripStatusLabel();
            lblTieuDe = new Label();
            grpThongTinSV = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            btnThemKhoa = new Button();
            lblChuyenNganh = new Label();
            cboChuyenNganh = new ComboBox();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvSinhVien = new DataGridView();
            menuStripChinh.SuspendLayout();
            statusStripChinh.SuspendLayout();
            grpThongTinSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            menuStripChinh.ImageScalingSize = new Size(32, 32);
            menuStripChinh.Items.AddRange(new ToolStripItem[] { menuTap, menuDuLieu });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Padding = new Padding(11, 4, 0, 4);
            menuStripChinh.Size = new Size(1820, 46);
            menuStripChinh.TabIndex = 0;

            menuTap.Name = "menuTap";
            menuTap.Size = new Size(74, 38);
            menuTap.Text = "Tệp";

            menuDuLieu.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuQuanLyKhoa,
                menuQuanLyChuyenNganh,
                menuDangKyChuyenNganh,
                menuTimKiem
            });
            menuDuLieu.Name = "menuDuLieu";
            menuDuLieu.Size = new Size(111, 38);
            menuDuLieu.Text = "Dữ liệu";

            menuQuanLyKhoa.Name = "menuQuanLyKhoa";
            menuQuanLyKhoa.ShortcutKeys = Keys.F1;
            menuQuanLyKhoa.Size = new Size(340, 38);
            menuQuanLyKhoa.Text = "Quản lý Khoa";
            menuQuanLyKhoa.Click += mnuQuanLyKhoa_Click;

            menuQuanLyChuyenNganh.Name = "menuQuanLyChuyenNganh";
            menuQuanLyChuyenNganh.Size = new Size(340, 38);
            menuQuanLyChuyenNganh.Text = "Quản lý Chuyên ngành";
            menuQuanLyChuyenNganh.Click += mnuQuanLyChuyenNganh_Click;

            menuDangKyChuyenNganh.Name = "menuDangKyChuyenNganh";
            menuDangKyChuyenNganh.Size = new Size(340, 38);
            menuDangKyChuyenNganh.Text = "Đăng ký Chuyên ngành";
            menuDangKyChuyenNganh.Click += mnuDangKyChuyenNganh_Click;

            menuTimKiem.Name = "menuTimKiem";
            menuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
            menuTimKiem.Size = new Size(340, 38);
            menuTimKiem.Text = "Tra cứu Sinh viên";
            menuTimKiem.Click += mnuTimKiem_Click;

            statusStripChinh.ImageScalingSize = new Size(32, 32);
            statusStripChinh.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSinhVien });
            statusStripChinh.Location = new Point(0, 1195);
            statusStripChinh.Name = "statusStripChinh";
            statusStripChinh.Padding = new Padding(2, 0, 26, 0);
            statusStripChinh.Size = new Size(1820, 42);
            statusStripChinh.TabIndex = 1;

            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(110, 32);
            lblTrangThai.Text = "Sẵn sàng";

            lblTongSinhVien.Name = "lblTongSinhVien";
            lblTongSinhVien.Size = new Size(1682, 32);
            lblTongSinhVien.Spring = true;
            lblTongSinhVien.Text = "Tổng số sinh viên: 0";
            lblTongSinhVien.TextAlign = ContentAlignment.MiddleRight;

            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(24, 64, 140);
            lblTieuDe.Location = new Point(37, 65);
            lblTieuDe.Margin = new Padding(6, 0, 6, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1746, 72);
            lblTieuDe.TabIndex = 2;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            grpThongTinSV.Controls.Add(lblMaSV);
            grpThongTinSV.Controls.Add(txtMaSV);
            grpThongTinSV.Controls.Add(lblHoTen);
            grpThongTinSV.Controls.Add(txtHoTen);
            grpThongTinSV.Controls.Add(lblNgaySinh);
            grpThongTinSV.Controls.Add(dtpNgaySinh);
            grpThongTinSV.Controls.Add(lblGioiTinh);
            grpThongTinSV.Controls.Add(rdoNam);
            grpThongTinSV.Controls.Add(rdoNu);
            grpThongTinSV.Controls.Add(lblKhoa);
            grpThongTinSV.Controls.Add(cboKhoa);
            grpThongTinSV.Controls.Add(btnThemKhoa);
            grpThongTinSV.Controls.Add(lblChuyenNganh);
            grpThongTinSV.Controls.Add(cboChuyenNganh);
            grpThongTinSV.Controls.Add(lblDiemTB);
            grpThongTinSV.Controls.Add(txtDiemTB);
            grpThongTinSV.Controls.Add(btnThem);
            grpThongTinSV.Controls.Add(btnSua);
            grpThongTinSV.Controls.Add(btnXoa);
            grpThongTinSV.Controls.Add(btnLamMoi);
            grpThongTinSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTinSV.Location = new Point(37, 155);
            grpThongTinSV.Margin = new Padding(6);
            grpThongTinSV.Name = "grpThongTinSV";
            grpThongTinSV.Padding = new Padding(6);
            grpThongTinSV.Size = new Size(631, 1015);
            grpThongTinSV.TabIndex = 3;
            grpThongTinSV.TabStop = false;
            grpThongTinSV.Text = "Thông Tin Sinh Viên";

            lblMaSV.Font = new Font("Segoe UI", 9F);
            lblMaSV.Location = new Point(33, 56);
            lblMaSV.Margin = new Padding(6, 0, 6, 0);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(200, 38);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã Số SV:";

            txtMaSV.Font = new Font("Segoe UI", 9.5F);
            txtMaSV.Location = new Point(33, 98);
            txtMaSV.Margin = new Padding(6);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(554, 41);
            txtMaSV.TabIndex = 0;

            lblHoTen.Font = new Font("Segoe UI", 9F);
            lblHoTen.Location = new Point(33, 158);
            lblHoTen.Margin = new Padding(6, 0, 6, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(200, 38);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ Tên:";

            txtHoTen.Font = new Font("Segoe UI", 9.5F);
            txtHoTen.Location = new Point(33, 200);
            txtHoTen.Margin = new Padding(6);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(554, 41);
            txtHoTen.TabIndex = 1;

            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(33, 260);
            lblNgaySinh.Margin = new Padding(6, 0, 6, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(200, 38);
            lblNgaySinh.TabIndex = 2;
            lblNgaySinh.Text = "Ngày sinh:";

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 9.5F);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(33, 302);
            dtpNgaySinh.Margin = new Padding(6);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(554, 41);
            dtpNgaySinh.TabIndex = 2;

            lblGioiTinh.Font = new Font("Segoe UI", 9F);
            lblGioiTinh.Location = new Point(33, 362);
            lblGioiTinh.Margin = new Padding(6, 0, 6, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(200, 38);
            lblGioiTinh.TabIndex = 3;
            lblGioiTinh.Text = "Giới tính:";

            rdoNam.Checked = true;
            rdoNam.Font = new Font("Segoe UI", 9.5F);
            rdoNam.Location = new Point(33, 402);
            rdoNam.Margin = new Padding(6);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(121, 46);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";

            rdoNu.Font = new Font("Segoe UI", 9.5F);
            rdoNu.Location = new Point(171, 402);
            rdoNu.Margin = new Padding(6);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(121, 46);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";

            lblKhoa.Font = new Font("Segoe UI", 9F);
            lblKhoa.Location = new Point(33, 462);
            lblKhoa.Margin = new Padding(6, 0, 6, 0);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(200, 38);
            lblKhoa.TabIndex = 5;
            lblKhoa.Text = "Khoa:";

            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F);
            cboKhoa.Location = new Point(33, 504);
            cboKhoa.Margin = new Padding(6);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(483, 43);
            cboKhoa.TabIndex = 5;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;

            btnThemKhoa.BackColor = Color.FromArgb(245, 185, 20);
            btnThemKhoa.FlatStyle = FlatStyle.Flat;
            btnThemKhoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThemKhoa.Location = new Point(531, 501);
            btnThemKhoa.Margin = new Padding(6);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(59, 49);
            btnThemKhoa.TabIndex = 6;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;

            lblChuyenNganh.Font = new Font("Segoe UI", 9F);
            lblChuyenNganh.Location = new Point(33, 566);
            lblChuyenNganh.Margin = new Padding(6, 0, 6, 0);
            lblChuyenNganh.Name = "lblChuyenNganh";
            lblChuyenNganh.Size = new Size(280, 38);
            lblChuyenNganh.TabIndex = 7;
            lblChuyenNganh.Text = "Chuyên ngành:";

            cboChuyenNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChuyenNganh.Font = new Font("Segoe UI", 9.5F);
            cboChuyenNganh.Location = new Point(33, 608);
            cboChuyenNganh.Margin = new Padding(6);
            cboChuyenNganh.Name = "cboChuyenNganh";
            cboChuyenNganh.Size = new Size(554, 43);
            cboChuyenNganh.TabIndex = 7;

            lblDiemTB.Font = new Font("Segoe UI", 9F);
            lblDiemTB.Location = new Point(33, 670);
            lblDiemTB.Margin = new Padding(6, 0, 6, 0);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(200, 38);
            lblDiemTB.TabIndex = 8;
            lblDiemTB.Text = "Điểm TB:";

            txtDiemTB.Font = new Font("Segoe UI", 9.5F);
            txtDiemTB.Location = new Point(33, 712);
            txtDiemTB.Margin = new Padding(6);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(554, 41);
            txtDiemTB.TabIndex = 8;

            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(33, 800);
            btnThem.Margin = new Padding(6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(269, 77);
            btnThem.TabIndex = 9;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(321, 800);
            btnSua.Margin = new Padding(6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(269, 77);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;

            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(33, 892);
            btnXoa.Margin = new Padding(6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(269, 77);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(321, 892);
            btnLamMoi.Margin = new Padding(6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(269, 77);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.FixedSingle;
            dgvSinhVien.GridColor = Color.FromArgb(203, 213, 225);
            dgvSinhVien.ColumnHeadersHeight = 52;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.RowTemplate.Height = 46;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 64, 140),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(8, 0, 8, 0)
            };
            dgvSinhVien.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9.5F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(8, 0, 8, 0)
            };
            dgvSinhVien.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSV", HeaderText = "Mã SV", FillWeight = 15, MinimumWidth = 130 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", FillWeight = 22, MinimumWidth = 180 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgaySinhText", HeaderText = "Ngày sinh", FillWeight = 13, MinimumWidth = 120 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioiTinh", HeaderText = "Giới tính", FillWeight = 10, MinimumWidth = 90 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemTBText", HeaderText = "Điểm TB", FillWeight = 10, MinimumWidth = 90 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenChuyenNganh", HeaderText = "Chuyên ngành", FillWeight = 16, MinimumWidth = 150 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenKhoa", HeaderText = "Khoa", FillWeight = 14, MinimumWidth = 130 });

            dgvSinhVien.Location = new Point(695, 165);
            dgvSinhVien.Margin = new Padding(6);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Size = new Size(1088, 1005);
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.TabIndex = 4;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(1820, 1237);
            MinimumSize = new Size(1280, 800);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTinSV);
            Controls.Add(lblTieuDe);
            Controls.Add(statusStripChinh);
            Controls.Add(menuStripChinh);
            MainMenuStrip = menuStripChinh;
            KeyPreview = true;
            Margin = new Padding(6);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            Load += FormChinh_Load;

            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            statusStripChinh.ResumeLayout(false);
            statusStripChinh.PerformLayout();
            grpThongTinSV.ResumeLayout(false);
            grpThongTinSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
