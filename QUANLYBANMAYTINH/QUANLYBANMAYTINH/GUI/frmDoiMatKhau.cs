using System;
using System.Windows.Forms;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmDoiMatKhau : Form
    {
        DoiMatKhau doiMK = new DoiMatKhau();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {

            string maNV = Session.MaNhanVienDangNhap;
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string nhapLai = txtNhapLai.Text.Trim();

            // Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(nhapLai))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!doiMK.KiemTraMatKhauCu(maNV, mkCu))
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                return;
            }

            if (mkMoi != nhapLai)
            {
                MessageBox.Show("Mật khẩu mới nhập lại không trùng khớp!");
                return;
            }

            // Tiến hành đổi mật khẩu
            if (doiMK.DoiMatKhauMoi(maNV, mkMoi))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtNhapLai.Clear();
            txtMatKhauCu.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
