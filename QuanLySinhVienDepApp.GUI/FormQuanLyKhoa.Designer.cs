namespace QuanLySinhVienDepApp.GUI
{
    partial class FormQuanLyKhoa
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private GroupBox grpThongTin = null!;
        private TextBox txtTenKhoa = null!;
        private NumericUpDown numNamThanhLap = null!;
        private CheckBox chkNamThanhLapChuaRo = null!;
        private NumericUpDown numTongSoGiangVien = null!;
        private CheckBox chkTongSoGiangVienChuaRo = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;
        private DataGridView dgvKhoa = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblTrangThai = null!;
        private ToolStripStatusLabel lblTongKhoa = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel
            {
                Location = new Point(37, 73),
                Size = new Size(1746, 77),
                BackColor = Color.FromArgb(219, 234, 254),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lblTieuDe = new Label
            {
                Text = "QUẢN LÝ KHOA",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140)
            };
            pnlHeader.Controls.Add(lblTieuDe);

            grpThongTin = new GroupBox
            {
                Text = "Thông Tin Khoa",
                Location = new Point(37, 175),
                Size = new Size(631, 981),
                Margin = new Padding(6),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };

            var lblTen = new Label
            {
                Text = "Tên Khoa:",
                Location = new Point(33, 73),
                Size = new Size(260, 43),
                Margin = new Padding(6, 0, 6, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            txtTenKhoa = new TextBox
            {
                Location = new Point(33, 119),
                Size = new Size(554, 41),
                Margin = new Padding(6),
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblNam = new Label
            {
                Text = "Năm thành lập:",
                Location = new Point(33, 200),
                Size = new Size(260, 43),
                Margin = new Padding(6, 0, 6, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            numNamThanhLap = new NumericUpDown
            {
                Location = new Point(33, 248),
                Size = new Size(340, 41),
                Margin = new Padding(6),
                Minimum = 1800,
                Maximum = 2100,
                Value = 1900,
                Font = new Font("Segoe UI", 9.5F)
            };
            chkNamThanhLapChuaRo = new CheckBox
            {
                Text = "Chưa rõ",
                Location = new Point(402, 248),
                Size = new Size(185, 45),
                Margin = new Padding(6),
                Checked = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };

            var lblGV = new Label
            {
                Text = "Tổng số Giảng viên:",
                Location = new Point(33, 332),
                Size = new Size(320, 43),
                Margin = new Padding(6, 0, 6, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            numTongSoGiangVien = new NumericUpDown
            {
                Location = new Point(33, 380),
                Size = new Size(340, 41),
                Margin = new Padding(6),
                Minimum = 0,
                Maximum = 5000,
                Value = 0,
                Font = new Font("Segoe UI", 9.5F)
            };
            chkTongSoGiangVienChuaRo = new CheckBox
            {
                Text = "Chưa rõ",
                Location = new Point(402, 380),
                Size = new Size(185, 45),
                Margin = new Padding(6),
                Checked = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };

            btnThem = new Button
            {
                Text = "+ Thêm",
                Location = new Point(33, 779),
                Size = new Size(269, 77),
                Margin = new Padding(6),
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
                Location = new Point(321, 779),
                Size = new Size(269, 77),
                Margin = new Padding(6),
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
                Location = new Point(33, 870),
                Size = new Size(269, 77),
                Margin = new Padding(6),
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
                Location = new Point(321, 870),
                Size = new Size(269, 77),
                Margin = new Padding(6),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnLamMoi.FlatAppearance.BorderSize = 0;

            grpThongTin.Controls.AddRange(new Control[]
            {
                lblTen, txtTenKhoa, lblNam, numNamThanhLap, chkNamThanhLapChuaRo,
                lblGV, numTongSoGiangVien, chkTongSoGiangVienChuaRo,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            dgvKhoa = new DataGridView
            {
                Location = new Point(695, 175),
                Size = new Size(1088, 981),
                Margin = new Padding(6),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(203, 213, 225),
                RowTemplate = { Height = 46 },
                RowHeadersWidth = 52,
                ColumnHeadersHeight = 52,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 10.5F)
            };
            dgvKhoa.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 64, 140),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgvKhoa.DefaultCellStyle = new DataGridViewCellStyle
            {
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(10, 0, 10, 0)
            };
            dgvKhoa.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };

            dgvKhoa.Columns.Clear();
            dgvKhoa.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenKhoa",
                HeaderText = "Tên Khoa",
                FillWeight = 40,
                MinimumWidth = 180
            });
            dgvKhoa.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NamThanhLapText",
                HeaderText = "Năm thành lập",
                FillWeight = 24,
                MinimumWidth = 150
            });
            dgvKhoa.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TongSoGiangVienText",
                HeaderText = "Tổng số Giảng viên",
                FillWeight = 36,
                MinimumWidth = 220
            });

            lblTrangThai = new ToolStripStatusLabel("Sẵn sàng")
            {
                Name = "lblTrangThai",
                Size = new Size(110, 32)
            };
            var spring = new ToolStripStatusLabel { Spring = true };
            lblTongKhoa = new ToolStripStatusLabel("Tổng số Khoa: 0")
            {
                Name = "lblTongKhoa",
                Size = new Size(260, 32),
                TextAlign = ContentAlignment.MiddleRight
            };
            statusStrip = new StatusStrip
            {
                Location = new Point(0, 1195),
                Size = new Size(1820, 42),
                Padding = new Padding(2, 0, 26, 0),
                ImageScalingSize = new Size(32, 32),
                BackColor = Color.FromArgb(241, 245, 249),
                SizingGrip = false
            };
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, spring, lblTongKhoa });

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(1820, 1237);
            MinimumSize = new Size(1280, 800);
            Margin = new Padding(6);
            Name = "FormQuanLyKhoa";
            Text = "Quản lý Khoa";
            StartPosition = FormStartPosition.CenterParent;
            Controls.AddRange(new Control[] { pnlHeader, grpThongTin, dgvKhoa, statusStrip });
        }
    }
}
