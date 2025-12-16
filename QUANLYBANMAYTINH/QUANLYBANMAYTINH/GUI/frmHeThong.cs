using System;
using System.Windows.Forms;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmHeThong : Form
    {
        NhanVien nv = new NhanVien();
        HeThong HT = new HeThong();
        public frmHeThong()
        {
            InitializeComponent();
        }
        public static string tenDNMain = "";
        public static string maNVMain = "";

        private void frmHeThong_Load(object sender, EventArgs e)
        {
            QuyenDangNhap(false);
            if (!CheckForm("frmDangNhap"))
            {
                Form frm = new frmDangNhap();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                ActivateForm("frmDangNhap");
            }
        }
        private bool CheckForm(string nameForm)
        {
            bool check = false;
            foreach (Form frm in this.MdiChildren)
                if (frm.Name == nameForm)
                {
                    check = true;
                    break;
                }
            return check;
        }
        private void ActivateForm(string nameForm)
        {
            foreach (Form frm in this.MdiChildren)
                if (frm.Name == nameForm)
                {
                    frm.Activate();
                    break;
                }
        }
        public void QuyenDangNhap(bool e)
        {
            mnuHeThong.Enabled = true;
            mnuKinhDoanh.Enabled = e;
            mnuQLNhanSu.Enabled = e;
            mnuDangXuat.Enabled = e;
            mnuDoiMatKhau.Enabled = e;
            mnuChamCong.Enabled = e;
            lblQuyen.Visible = e;
            lblHoTen.Visible = e;
            mnuBaoCaoThongKe.Enabled = e;
            mnuDangNhap.Visible = true;
            mnuChuyenDoiDuLieu.Enabled = e;

            if (tenDNMain.Equals("admin"))
            {
                mnuQLNhanSu.Enabled = e;
                lblQuyen.Visible = e;
                lblHoTen.Visible = e;
                mnuBaoCaoThongKe.Enabled = e;
                mnuDoiMatKhau.Enabled = e;
                lblQuyen.Text = "Administrutor";
            }
            else
            {
                mnuChuyenDoiDuLieu.Enabled = false;
                mnuQLNhanSu.Enabled = false;
                mnuBaoCaoThongKe.Enabled = false;
                lblQuyen.Text = "Nhân Viên";
            }
            if (e) ThongTinDangNhap();
        }
        void ThongTinDangNhap()
        {
            lblHoTen.Text = nv.HoTen(tenDNMain);
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            if (!CheckForm("frmDangNhap"))
            {
                Form frm = new frmDangNhap();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                ActivateForm("frmDangNhap");
            }
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau();
            frm.ShowDialog();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                lblHoTen.Text = "Chưa đăng nhập";
                lblQuyen.Text = "—";
                MessageBox.Show("Đăng xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                QuyenDangNhap(false);
            }
        }


        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void mnuQLSanPham_Click(object sender, EventArgs e)
        {
            frmMayTinh frm = new frmMayTinh();
            frm.ShowDialog();
        }

        private void mnuQLNhapHang_Click(object sender, EventArgs e)
        {
            frmPhieuNhapHang frm = new frmPhieuNhapHang();
            frm.ShowDialog();
        }

        private void mnuQLNhaCungCap_Click(object sender, EventArgs e)
        {
            frmNhaCungCap frm = new frmNhaCungCap();
            frm.ShowDialog();
        }

        private void mnuXacNhanDiLam_Click_1(object sender, EventArgs e)
        {
            frmXacNhanDiLam frm = new frmXacNhanDiLam();
            frm.ShowDialog();
        }

        private void mnuQLNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien frm = new frmNhanVien();
            frm.ShowDialog();
        }

        private void mnuQLTaiKhoanNV_Click(object sender, EventArgs e)
        {
            frmTaiKhoanNhanVien frm = new frmTaiKhoanNhanVien();
            frm.ShowDialog();
        }

        private void mnuTuSQLSangXML_Click_1(object sender, EventArgs e)
        {
            try
            {
                HT.CapNhatXMLTuSQL();
                MessageBox.Show("Chuyển đổi SQL sang XML thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        private void mnuTuXMLSangSQL_Click_1(object sender, EventArgs e)
        {
            try
            {
                HT.CapNhatSQLTuXML();
                MessageBox.Show("Cập nhập SQL Server từ XML thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        private void mnuDoanhThu_Click(object sender, EventArgs e)
        {
            frmThongKeDoanhThu frm = new frmThongKeDoanhThu();
            frm.ShowDialog();
        }

        private void quảnLýHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHoaDon frm = new frmHoaDon();
            frm.ShowDialog();
        }

        private void mnuHuongDan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Trợ giúp: Liên hệ admin để biết thêm chi tiết!");
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Trợ giúp: Liên hệ admin để biết thêm chi tiết!");
        }
    }
}
