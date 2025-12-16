using System;
using System.Data;
using System.Windows.Forms;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmTaiKhoanNhanVien : Form
    {
        FileXml Fxml = new FileXml();
        NhanVien nv = new NhanVien();
        DangNhap dn = new DangNhap();
        public frmTaiKhoanNhanVien()
        {
            InitializeComponent();
        }
        private void Clear()
        {
            txtMaNhanVien.Clear();
            txtMatKhau.Clear();
            txtQuyen.Clear();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaNhanVien.Text == "" || txtMatKhau.Text == "" || txtQuyen.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!");
            }
            else
            {
                if (dn.kiemtraTTTK(txtMaNhanVien.Text) == true)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại");
                    txtMaNhanVien.Text = "";
                    txtMatKhau.Text = "";
                    txtQuyen.Text = "";
                    txtTenNhanVien.Text = "";
                    txtMaNhanVien.Focus();
                }
                else
                {
                    dn.dangkiTaiKhoan(txtMaNhanVien.Text, txtMatKhau.Text, int.Parse(txtQuyen.Text));
                    MessageBox.Show("Thêm tài khoản thành công!");
                    hienthiTTTK();
                    Clear();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản của nhân viên: {txtMaNhanVien.Text} ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                dn.xoaTK(txtMaNhanVien.Text);
                MessageBox.Show("Đã xóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienthiTTTK();
                Clear();
                
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbnTen_Click(object sender, EventArgs e)
        {
            txtTenNhanVien.Text = Fxml.LayGiaTri("NhanVien.xml", "MaNhanVien", txtMaNhanVien.Text.Trim(), "TenNhanVien");
        }

        private void frmTaiKhoanNV_Load(object sender, EventArgs e)
        {
            hienthiTTTK();
        }
        public void hienthiTTTK()
        {
            DataTable dt = new DataTable();
            dt = Fxml.HienThi("TaiKhoan.xml");
            dgvTaiKhoanNhanVien.DataSource = dt;
        }

        private void dgvTaiKhoanNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTaiKhoanNhanVien.Rows[e.RowIndex];

            txtMaNhanVien.Text = row.Cells["MaNhanVien"].Value?.ToString();
            txtMatKhau.Text = row.Cells["MatKhau"].Value?.ToString();
            txtQuyen.Text = row.Cells["Quyen"].Value?.ToString();
        }
    }
}
