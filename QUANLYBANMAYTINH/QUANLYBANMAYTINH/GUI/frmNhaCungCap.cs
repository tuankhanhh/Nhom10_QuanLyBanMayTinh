using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmNhaCungCap : Form
    {
        FileXml Fxml = new FileXml();
        NhaCungCap ncc = new NhaCungCap();
        public frmNhaCungCap()
        {
            InitializeComponent();
        }
        public void hienthiNCC()
        {
            DataTable dt = new DataTable();
            dt = Fxml.HienThi("NhaCungCap.xml");
            dgvNhaCungCap.DataSource = dt;
        }
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            hienthiNCC();
        }
        private void Clear()
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtSDT.Clear();
            txtMoTa.Clear();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text) ||
                string.IsNullOrWhiteSpace(txtTenNCC.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (ncc.kiemtraMaNCC(txtMaNCC.Text.Trim()))
            {
                MessageBox.Show("Nhà cung cấp này đã tồn tại!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                return;
            }

            ncc.themNCC(
                txtMaNCC.Text.Trim(),
                txtTenNCC.Text.Trim(),
                txtDiaChi.Text.Trim(),
                txtSDT.Text.Trim(),
                txtEmail.Text.Trim(),
                txtMoTa.Text.Trim()
            );

            MessageBox.Show("Thêm nhà cung cấp thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            hienthiNCC();
            Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNCC.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn cập nhật thông tin nhà cung cấp này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            ncc.suaNCC(
                txtMaNCC.Text.Trim(),
                txtTenNCC.Text.Trim(),
                txtDiaChi.Text.Trim(),
                txtSDT.Text.Trim(),
                txtEmail.Text.Trim(),
                txtMoTa.Text.Trim()
            );

            MessageBox.Show("Sửa thông tin nhà cung cấp thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            hienthiNCC();
            Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn mã NCC chưa
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhà cung cấp có mã: {txtMaNCC.Text} ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ncc.xoaNCC(txtMaNCC.Text);
                MessageBox.Show("Xóa nhà cung cấp thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                hienthiNCC();

                Clear() ;
            }
        }


        private void btnHienThi_Click(object sender, EventArgs e)
        {
            hienthiNCC();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            XmlTextReader reader = new XmlTextReader("NhaCungCap.xml");
            DataSet ds = new DataSet();
            ds.ReadXml(reader);
            DataView dv = new DataView(ds.Tables[0]);
            dv.Sort = "MaNCC";
            reader.Close();
            int index = dv.Find(txtTimKiem.Text);
            if (index == -1)
            {
                MessageBox.Show("Không tìm thấy");
                txtTimKiem.Text = "";
                txtTimKiem.Focus();

            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("Mã NCC");
                dt.Columns.Add("Tên NCC");
                dt.Columns.Add("Địa chỉ");
                dt.Columns.Add("SDT");
                dt.Columns.Add("Email");
                dt.Columns.Add("Mô tả");


                object[] list = { dv[index]["MaNCC"], dv[index]["TenNCC"], dv[index]["DiaChi"], dv[index]["SDT"], dv[index]["Email"], dv[index]["MoTa"] };
                dt.Rows.Add(list);
                dgvNhaCungCap.DataSource = dt;
                txtTimKiem.Text = "";
            }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int d = dgvNhaCungCap.CurrentRow.Index;
            txtMaNCC.Text = dgvNhaCungCap.Rows[d].Cells[0].Value.ToString();
            txtTenNCC.Text = dgvNhaCungCap.Rows[d].Cells[1].Value.ToString();
            txtDiaChi.Text = dgvNhaCungCap.Rows[d].Cells[2].Value.ToString();
            txtSDT.Text = dgvNhaCungCap.Rows[d].Cells[3].Value.ToString();
            txtEmail.Text = dgvNhaCungCap.Rows[d].Cells[4].Value.ToString();
            txtMoTa.Text = dgvNhaCungCap.Rows[d].Cells[5].Value.ToString();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\NhaCungCap.xml";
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
