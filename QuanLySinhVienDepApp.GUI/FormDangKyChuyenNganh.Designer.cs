namespace QuanLySinhVienDepApp.GUI
{
    partial class FormDangKyChuyenNganh
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlHeader = null!;
        private Label lblTieuDe = null!;
        private Label lblChonSV = null!;
        private ComboBox cboSinhVien = null!;
        private Label lblKhoa = null!;
        private ComboBox cboKhoa = null!;
        private Label lblChuyenNganh = null!;
        private ComboBox cboChuyenNganh = null!;
        private Label lblHienTaiTitle = null!;
        private Label lblHienTaiValue = null!;
        private Button btnDangKy = null!;
        private Button btnDong = null!;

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
                Text = "ĐĂNG KÝ CHUYÊN NGÀNH CHO SINH VIÊN",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 64, 140)
            };
            pnlHeader.Controls.Add(lblTieuDe);

            lblChonSV = new Label
            {
                Text = "Chọn sinh viên:",
                Location = new Point(56, 136),
                Size = new Size(300, 38),
                Font = new Font("Segoe UI", 9.5F)
            };
            cboSinhVien = new ComboBox
            {
                Location = new Point(56, 180),
                Size = new Size(888, 43),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            lblKhoa = new Label
            {
                Text = "Khoa:",
                Location = new Point(56, 252),
                Size = new Size(300, 38),
                Font = new Font("Segoe UI", 9.5F)
            };
            cboKhoa = new ComboBox
            {
                Location = new Point(56, 296),
                Size = new Size(888, 43),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            lblChuyenNganh = new Label
            {
                Text = "Chuyên ngành:",
                Location = new Point(56, 368),
                Size = new Size(300, 38),
                Font = new Font("Segoe UI", 9.5F)
            };
            cboChuyenNganh = new ComboBox
            {
                Location = new Point(56, 412),
                Size = new Size(888, 43),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            lblHienTaiTitle = new Label
            {
                Text = "Chuyên ngành hiện tại:",
                Location = new Point(56, 490),
                Size = new Size(310, 42),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(71, 85, 105)
            };
            lblHienTaiValue = new Label
            {
                Text = "Chưa đăng ký",
                Location = new Point(372, 490),
                Size = new Size(572, 48),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.FromArgb(24, 64, 140)
            };

            btnDangKy = new Button
            {
                Text = "Đăng ký",
                Location = new Point(268, 586),
                Size = new Size(220, 74),
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnDangKy.FlatAppearance.BorderSize = 0;

            btnDong = new Button
            {
                Text = "Đóng",
                Location = new Point(512, 586),
                Size = new Size(220, 74),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnDong.FlatAppearance.BorderSize = 0;

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 710);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FormDangKyChuyenNganh";
            Text = "Đăng ký chuyên ngành";
            Controls.AddRange(new Control[]
            {
                pnlHeader,
                lblChonSV, cboSinhVien,
                lblKhoa, cboKhoa,
                lblChuyenNganh, cboChuyenNganh,
                lblHienTaiTitle, lblHienTaiValue,
                btnDangKy, btnDong
            });
        }
    }
}
