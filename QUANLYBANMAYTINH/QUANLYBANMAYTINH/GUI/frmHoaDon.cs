using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmHoaDon : Form
    {
        FileXml Fxml = new FileXml();
        HoaDon hd = new HoaDon();
        MayTinh mt = new MayTinh();
        NhanVien nv = new NhanVien();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        public void hienthiHoaDon()
        {
            DataTable dt = Fxml.HienThi("HoaDon.xml");
            dgvHoaDon.DataSource = dt;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            // Load combobox mã máy
            cbbMaMay.DataSource = mt.LoadMaMay();
            cbbMaMay.DisplayMember = "TenMay";
            cbbMaMay.ValueMember = "MaMay";

            // Load combobox mã nhân viên
            cbbMaNhanVien.DataSource = nv.LoadMaNhanVien();
            cbbMaNhanVien.DisplayMember = "TenNhanVien";
            cbbMaNhanVien.ValueMember = "MaNhanVien";

            // Gán đơn giá ban đầu theo máy đầu tiên (nếu có)
            if (cbbMaMay.SelectedValue != null)
            {
                txtDonGia.Text = mt.LayDonGia(cbbMaMay.SelectedValue.ToString());
            }

            hienthiHoaDon();
        }

        private void cbbMaMay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbMaMay.SelectedValue != null)
            {
                txtDonGia.Text = mt.LayDonGia(cbbMaMay.SelectedValue.ToString());
                TinhTongTien(); // đổi máy thì tính lại luôn
            }
        }

        private void TinhTongTien()
        {
            int donGia, soLuong;

            if (int.TryParse(txtDonGia.Text, out donGia) &&
                int.TryParse(txtSoLuong.Text, out soLuong))
            {
                int tong = donGia * soLuong;
                txtTongTien.Text = tong.ToString();
            }
            else
            {
                txtTongTien.Text = "";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbbMaMay.SelectedValue == null || cbbMaMay.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn máy tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbbMaNhanVien.SelectedValue == null || cbbMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên > 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTongTien.Text))
            {
                MessageBox.Show("Vui lòng nhập/tính tổng tiền!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soHoaDon = hd.TaoSoHoaDonMoi();

            string maMay = cbbMaMay.SelectedValue.ToString();
            string maNhanVien = cbbMaNhanVien.SelectedValue.ToString();
            string ngayLap = dtpNgayLap.Value.ToString("yyyy-MM-dd");

            hd.themHD(soHoaDon, maMay, maNhanVien, ngayLap, soLuong.ToString(), txtTongTien.Text.Trim());

            MessageBox.Show("Thêm hóa đơn thành công!\nSố hóa đơn: " + soHoaDon, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            hienthiHoaDon();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvHoaDon.CurrentRow.Cells["SoHoaDon"].Value == null)
            {
                MessageBox.Show("Không lấy được số hóa đơn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soHoaDon = dgvHoaDon.CurrentRow.Cells["SoHoaDon"].Value.ToString().Trim();
            if (string.IsNullOrWhiteSpace(soHoaDon))
            {
                MessageBox.Show("Số hóa đơn không hợp lệ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbbMaMay.SelectedValue == null || cbbMaMay.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn máy!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbbMaNhanVien.SelectedValue == null || cbbMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên > 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTongTien.Text))
            {
                MessageBox.Show("Vui lòng nhập/tính tổng tiền!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn cập nhật hóa đơn này không?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.No)
                return;

            string maMay = cbbMaMay.SelectedValue.ToString();
            string maNhanVien = cbbMaNhanVien.SelectedValue.ToString();
            string ngayLap = dtpNgayLap.Value.ToString("yyyy-MM-dd");
            string tongTien = txtTongTien.Text.Trim();

            hd.suaHD(soHoaDon, maMay, maNhanVien, ngayLap, soLuong.ToString(), tongTien);

            MessageBox.Show("Sửa hóa đơn thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            hienthiHoaDon();
        }

        //  Xóa hóa đơn (lấy số hóa đơn từ dòng đang chọn)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có chọn dòng không
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy số hóa đơn
            var cellValue = dgvHoaDon.CurrentRow.Cells["SoHoaDon"].Value;

            if (cellValue == null)
            {
                MessageBox.Show("Không lấy được số hóa đơn!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soHoaDon = cellValue.ToString();

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn số: {soHoaDon} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            hd.xoaHD(soHoaDon);

            MessageBox.Show("Xóa hóa đơn thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            hienthiHoaDon();

            txtSoLuong.Clear();
            txtTongTien.Clear();
            cbbMaMay.SelectedIndex = -1;
            cbbMaNhanVien.SelectedIndex = -1;
        }


        //  Hiển thị toàn bộ danh sách
        private void btnHienThi_Click(object sender, EventArgs e)
        {
            hienthiHoaDon();
        }

        //  Tìm kiếm theo số hóa đơn
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                MessageBox.Show("Vui lòng nhập số hóa đơn cần tìm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XmlTextReader reader = new XmlTextReader("HoaDon.xml");
            DataSet ds = new DataSet();
            ds.ReadXml(reader);
            DataView dv = new DataView(ds.Tables[0]);
            dv.Sort = "SoHoaDon";
            reader.Close();

            int index = dv.Find(txtTimKiem.Text);
            if (index == -1)
            {
                MessageBox.Show("Không tìm thấy hóa đơn có số này!", "Thông báo");
                txtTimKiem.Clear();
                txtTimKiem.Focus();
                return;
            }

            // Clone cấu trúc và import đúng 1 dòng
            DataTable dt = ds.Tables[0].Clone();
            dt.ImportRow(dv[index].Row);

            dgvHoaDon.DataSource = dt;
            txtTimKiem.Clear();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua nếu click vào header hoặc ngoài phạm vi
            if (e.RowIndex < 0 || e.RowIndex >= dgvHoaDon.Rows.Count)
                return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

            if (dgvHoaDon.Columns["NgayLap"] != null && row.Cells["NgayLap"].Value != null)
            {
                DateTime ngay;
                if (DateTime.TryParse(row.Cells["NgayLap"].Value.ToString(), out ngay))
                {
                    dtpNgayLap.Value = ngay;
                }
            }

            if (dgvHoaDon.Columns["MaMay"] != null && row.Cells["MaMay"].Value != null)
            {
                string maMay = row.Cells["MaMay"].Value.ToString();
                if (!string.IsNullOrWhiteSpace(maMay))
                {
                    cbbMaMay.SelectedValue = maMay;
                }
            }

            if (dgvHoaDon.Columns["MaNhanVien"] != null && row.Cells["MaNhanVien"].Value != null)
            {
                string maNV = row.Cells["MaNhanVien"].Value.ToString();
                if (!string.IsNullOrWhiteSpace(maNV))
                {
                    cbbMaNhanVien.SelectedValue = maNV;

                }
            }

            if (dgvHoaDon.Columns["SoLuong"] != null)
            {
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
            }

            if (dgvHoaDon.Columns["TongTien"] != null)
            {
                txtTongTien.Text = row.Cells["TongTien"].Value?.ToString();
            }
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\HoaDon.xml";
            try
            {
                System.Diagnostics.Process.Start("Explorer.exe", path);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Chưa có file cần mở trong bin/debug", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
