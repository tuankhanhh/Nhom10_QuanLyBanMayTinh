using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmMayTinh : Form
    {
        FileXml Fxml = new FileXml();
        MayTinh mt = new MayTinh();
        NhaCungCap ncc = new NhaCungCap();

        public frmMayTinh()
        {
            InitializeComponent();
        }

        public void hienthiMayTinh()
        {
            DataTable dt = Fxml.HienThi("MayTinh.xml");
            dgvMayTinh.DataSource = dt;
        }

        private void frmMayTinh_Load(object sender, EventArgs e)
        {
            cbbMaNCC.DataSource = ncc.LoadMaNCC();
            cbbMaNCC.DisplayMember = "TenNCC";
            cbbMaNCC.ValueMember = "MaNCC";
            hienthiMayTinh();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMay.Text) ||
                string.IsNullOrWhiteSpace(txtTenMay.Text) ||
                string.IsNullOrWhiteSpace(txtCauHinh.Text) ||
                string.IsNullOrWhiteSpace(txtHangSX.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                cbbMaNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi thêm!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mt.kiemtraMaMay(txtMaMay.Text.Trim()))
            {
                MessageBox.Show("Mã máy đã tồn tại!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaMay.Focus();
                return;
            }

            mt.themMT(
                txtMaMay.Text.Trim(),
                txtTenMay.Text.Trim(),
                txtCauHinh.Text.Trim(),
                txtHangSX.Text.Trim(),
                txtDonGia.Text.Trim(),
                txtSoLuong.Text.Trim(),
                cbbMaNCC.SelectedValue.ToString()
            );

            MessageBox.Show("Thêm máy tính thành công!", "Thông báo");
            hienthiMayTinh();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMay.Text))
            {
                MessageBox.Show("Vui lòng chọn máy cần sửa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenMay.Text) ||
                string.IsNullOrWhiteSpace(txtCauHinh.Text) ||
                string.IsNullOrWhiteSpace(txtHangSX.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                cbbMaNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi sửa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn cập nhật thông tin máy này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            mt.suaMT(
                txtMaMay.Text.Trim(),
                txtTenMay.Text.Trim(),
                txtCauHinh.Text.Trim(),
                txtHangSX.Text.Trim(),
                txtDonGia.Text.Trim(),
                txtSoLuong.Text.Trim(),
                cbbMaNCC.SelectedValue.ToString()
            );

            MessageBox.Show("Sửa thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            hienthiMayTinh();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMay.Text))
            {
                MessageBox.Show("Vui lòng chọn máy tính cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa máy tính này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                mt.xoaMT(txtMaMay.Text);
                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienthiMayTinh();
            }
        }


        private void btnHienThi_Click(object sender, EventArgs e)
        {
            hienthiMayTinh();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            XmlTextReader reader = new XmlTextReader("MayTinh.xml");
            DataSet ds = new DataSet();
            ds.ReadXml(reader);
            DataView dv = new DataView(ds.Tables[0]);
            dv.Sort = "MaMay";
            reader.Close();

            int index = dv.Find(txtTimKiem.Text);
            if (index == -1)
            {
                MessageBox.Show("Không tìm thấy máy tính có mã này!", "Thông báo");
                txtTimKiem.Clear();
                txtTimKiem.Focus();
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Mã máy");
            dt.Columns.Add("Tên máy");
            dt.Columns.Add("Cấu hình");
            dt.Columns.Add("Hãng sản xuất");
            dt.Columns.Add("Đơn giá");
            dt.Columns.Add("Số lượng");
            dt.Columns.Add("Mã NCC");

            object[] row = {
                dv[index]["MaMay"],
                dv[index]["TenMay"],
                dv[index]["CauHinh"],
                dv[index]["HangSX"],
                dv[index]["DonGia"],
                dv[index]["SoLuong"],
                dv[index]["MaNCC"]
            };

            dt.Rows.Add(row);
            dgvMayTinh.DataSource = dt;
            txtTimKiem.Clear();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\MayTinh.xml";
            try
            {
                System.Diagnostics.Process.Start("Explorer.exe", path);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Chưa có file cần mở trong bin/debug", "thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvMayTinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMayTinh.Rows[e.RowIndex];

            txtMaMay.Text = row.Cells[0].Value?.ToString();
            txtTenMay.Text = row.Cells[1].Value?.ToString();
            txtCauHinh.Text = row.Cells[2].Value?.ToString();
            txtHangSX.Text = row.Cells[3].Value?.ToString();
            txtDonGia.Text = row.Cells[4].Value?.ToString();
            txtSoLuong.Text = row.Cells[5].Value?.ToString();

            if (row.Cells[6].Value != null)
            {
                cbbMaNCC.SelectedValue = row.Cells[6].Value.ToString();
            }
        }
    }
}
