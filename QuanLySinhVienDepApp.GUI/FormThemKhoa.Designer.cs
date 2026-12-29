namespace QuanLySinhVienDepApp.GUI
{
    partial class FormThemKhoa
    {
        private System.ComponentModel.IContainer? components = null;
        private Label lblTenKhoa = null!;
        private TextBox txtTenKhoa = null!;
        private Button btnLuu = null!;
        private Button btnHuy = null!;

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
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();

            lblTenKhoa.Font = new Font("Segoe UI", 9.5F);
            lblTenKhoa.Location = new Point(37, 43);
            lblTenKhoa.Margin = new Padding(6, 0, 6, 0);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(186, 47);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa:";

            txtTenKhoa.Font = new Font("Segoe UI", 9.5F);
            txtTenKhoa.Location = new Point(37, 96);
            txtTenKhoa.Margin = new Padding(6);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(572, 41);
            txtTenKhoa.TabIndex = 1;

            btnLuu.BackColor = Color.FromArgb(25, 135, 84);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(223, 183);
            btnLuu.Margin = new Padding(6);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(186, 68);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;

            btnHuy.BackColor = Color.FromArgb(108, 117, 125);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(427, 183);
            btnHuy.Margin = new Padding(6);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(186, 68);
            btnHuy.TabIndex = 3;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;

            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 288);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtTenKhoa);
            Controls.Add(lblTenKhoa);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Khoa Mới";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
