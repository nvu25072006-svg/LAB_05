namespace QuanLySinhVienDepApp.GUI
{
    partial class FormQuanLyChuyenNganh
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private GroupBox grpThongTin = null!;
        private TextBox txtTenChuyenNganh = null!;
        private ComboBox cboKhoa = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private Label lblTongChuyenNganh = null!;
        private DataGridView dgvChuyenNganh = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel
            {
                Location = new Point(37, 45),
                Size = new Size(1746, 86),
                BackColor = Color.FromArgb(219, 234, 254),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lblTieuDe = new Label
            {
                Text = "QUẢN LÝ CHUYÊN NGÀNH",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140)
            };
            pnlHeader.Controls.Add(lblTieuDe);

            grpThongTin = new GroupBox
            {
                Text = "Thông Tin Chuyên Ngành",
                Location = new Point(37, 160),
                Size = new Size(631, 640),
                Margin = new Padding(6),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            var lblTen = new Label
            {
                Text = "Tên chuyên ngành:",
                Location = new Point(33, 76),
                Size = new Size(340, 43),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            txtTenChuyenNganh = new TextBox
            {
                Location = new Point(33, 126),
                Size = new Size(554, 41),
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblKhoa = new Label
            {
                Text = "Khoa:",
                Location = new Point(33, 210),
                Size = new Size(260, 43),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            cboKhoa = new ComboBox
            {
                Location = new Point(33, 260),
                Size = new Size(554, 43),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            btnThem = new Button
            {
                Text = "+ Thêm",
                Location = new Point(33, 360),
                Size = new Size(269, 77),
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnThem.FlatAppearance.BorderSize = 0;

            btnSua = new Button
            {
                Text = "Sửa",
                Location = new Point(321, 360),
                Size = new Size(269, 77),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnSua.FlatAppearance.BorderSize = 0;

            btnXoa = new Button
            {
                Text = "Xóa",
                Location = new Point(33, 456),
                Size = new Size(269, 77),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnXoa.FlatAppearance.BorderSize = 0;

            btnLamMoi = new Button
            {
                Text = "Làm mới",
                Location = new Point(321, 456),
                Size = new Size(269, 77),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnLamMoi.FlatAppearance.BorderSize = 0;

            grpThongTin.Controls.AddRange(new Control[]
            {
                lblTen, txtTenChuyenNganh, lblKhoa, cboKhoa,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            lblTongChuyenNganh = new Label
            {
                Text = "Tổng số Chuyên ngành: 0",
                Location = new Point(695, 160),
                Size = new Size(600, 44),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140)
            };

            dgvChuyenNganh = new DataGridView
            {
                Location = new Point(695, 212),
                Size = new Size(1088, 960),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(203, 213, 225),
                RowHeadersVisible = false,
                RowTemplate = { Height = 48 },
                ColumnHeadersHeight = 52,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 10.5F)
            };
            dgvChuyenNganh.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 64, 140),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(12, 0, 12, 0)
            };
            dgvChuyenNganh.DefaultCellStyle = new DataGridViewCellStyle
            {
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(12, 0, 12, 0)
            };
            dgvChuyenNganh.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };

            dgvChuyenNganh.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "Id",
                FillWeight = 14,
                MinimumWidth = 90
            });
            dgvChuyenNganh.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenChuyenNganh",
                HeaderText = "Chuyên ngành",
                FillWeight = 46,
                MinimumWidth = 260
            });
            dgvChuyenNganh.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenKhoa",
                HeaderText = "Khoa",
                FillWeight = 40,
                MinimumWidth = 220
            });

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(1820, 1220);
            MinimumSize = new Size(1200, 760);
            Name = "FormQuanLyChuyenNganh";
            Text = "Quản lý Chuyên ngành";
            StartPosition = FormStartPosition.CenterParent;
            Controls.AddRange(new Control[] { pnlHeader, grpThongTin, lblTongChuyenNganh, dgvChuyenNganh });
        }
    }
}
