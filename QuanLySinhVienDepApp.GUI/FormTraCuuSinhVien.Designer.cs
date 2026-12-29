using Font = System.Drawing.Font;

namespace QuanLySinhVienDepApp.GUI
{
    partial class FormTraCuuSinhVien
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Panel pnlBoLoc = null!;
        private TextBox txtTuKhoa = null!;
        private ComboBox cboKhoaLoc = null!;
        private NumericUpDown numDiemTu = null!;
        private NumericUpDown numDiemDen = null!;
        private CheckBox chkBaoGomChuaCoDiem = null!;
        private Button btnXoaBoLoc = null!;
        private Label lblKetQua = null!;
        private DataGridView dgvKetQua = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.FromArgb(219, 234, 254)
            };
            lblTieuDe = new Label
            {
                Text = "TRA CỨU SINH VIÊN",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140)
            };
            pnlHeader.Controls.Add(lblTieuDe);

            pnlBoLoc = new Panel
            {
                Dock = DockStyle.Top,
                Height = 310,
                BackColor = Color.White,
                Padding = new Padding(48, 24, 48, 20)
            };

            var lblTuKhoa = new Label
            {
                Text = "Mã SV / Họ tên:",
                Location = new Point(48, 30),
                Size = new Size(280, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };
            txtTuKhoa = new TextBox
            {
                Location = new Point(344, 28),
                Size = new Size(920, 46),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Nhập Mã SV hoặc Họ tên..."
            };

            var lblKhoa = new Label
            {
                Text = "Khoa:",
                Location = new Point(48, 96),
                Size = new Size(280, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };
            cboKhoaLoc = new ComboBox
            {
                Location = new Point(344, 94),
                Size = new Size(920, 46),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F)
            };

            var lblDiemTu = new Label
            {
                Text = "Điểm TB từ:",
                Location = new Point(48, 162),
                Size = new Size(220, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };
            numDiemTu = new NumericUpDown
            {
                Location = new Point(344, 160),
                Size = new Size(200, 46),
                DecimalPlaces = 1,
                Increment = 0.5M,
                Minimum = 0M,
                Maximum = 10M,
                Value = 0M,
                Font = new Font("Segoe UI", 10.5F)
            };

            var lblDiemDen = new Label
            {
                Text = "đến:",
                Location = new Point(576, 162),
                Size = new Size(105, 46),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };
            numDiemDen = new NumericUpDown
            {
                Location = new Point(692, 160),
                Size = new Size(200, 46),
                DecimalPlaces = 1,
                Increment = 0.5M,
                Minimum = 0M,
                Maximum = 10M,
                Value = 10M,
                Font = new Font("Segoe UI", 10.5F)
            };

            chkBaoGomChuaCoDiem = new CheckBox
            {
                Text = "Bao gồm SV chưa có điểm",
                Location = new Point(48, 234),
                Size = new Size(520, 44),
                Checked = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
            };

            btnXoaBoLoc = new Button
            {
                Text = "Xóa bộ lọc",
                Location = new Point(600, 230),
                Size = new Size(292, 54),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnXoaBoLoc.FlatAppearance.BorderSize = 0;

            pnlBoLoc.Controls.AddRange(new Control[]
            {
                lblTuKhoa, txtTuKhoa, lblKhoa, cboKhoaLoc,
                lblDiemTu, numDiemTu, lblDiemDen, numDiemDen,
                chkBaoGomChuaCoDiem, btnXoaBoLoc
            });

            lblKetQua = new Label
            {
                Text = "Tìm thấy: 0 sinh viên",
                Dock = DockStyle.Top,
                Height = 62,
                Padding = new Padding(48, 16, 48, 0),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140),
                BackColor = Color.FromArgb(244, 247, 252)
            };

            dgvKetQua = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(203, 213, 225),
                RowHeadersVisible = false,
                RowTemplate = { Height = 48 },
                ColumnHeadersHeight = 56,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 10.5F)
            };
            dgvKetQua.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(24, 64, 140),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(12, 0, 12, 0)
            };
            dgvKetQua.DefaultCellStyle = new DataGridViewCellStyle
            {
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(12, 0, 12, 0)
            };
            dgvKetQua.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };

            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", FillWeight = 6, MinimumWidth = 65 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSV", HeaderText = "Mã SV", FillWeight = 15, MinimumWidth = 140 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ tên", FillWeight = 21, MinimumWidth = 190 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgaySinhText", HeaderText = "Ngày sinh", FillWeight = 12, MinimumWidth = 130 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioiTinh", HeaderText = "Giới tính", FillWeight = 9, MinimumWidth = 100 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemTBText", HeaderText = "Điểm TB", FillWeight = 9, MinimumWidth = 100 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenChuyenNganh", HeaderText = "Chuyên ngành", FillWeight = 15, MinimumWidth = 160 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenKhoa", HeaderText = "Khoa", FillWeight = 13, MinimumWidth = 140 });

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1820, 1237);
            MinimumSize = new Size(1280, 800);
            BackColor = Color.FromArgb(244, 247, 252);
            Margin = new Padding(6);
            Name = "FormTraCuuSinhVien";
            Text = "Tra cứu Sinh viên";
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(dgvKetQua);
            Controls.Add(lblKetQua);
            Controls.Add(pnlBoLoc);
            Controls.Add(pnlHeader);
        }
    }
}
