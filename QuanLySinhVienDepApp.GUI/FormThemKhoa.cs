namespace QuanLySinhVienDepApp.GUI
{
    public partial class FormThemKhoa : Form
    {
        public string? TenKhoaMoi { get; private set; }

        public FormThemKhoa()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            TenKhoaMoi = txtTenKhoa.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
