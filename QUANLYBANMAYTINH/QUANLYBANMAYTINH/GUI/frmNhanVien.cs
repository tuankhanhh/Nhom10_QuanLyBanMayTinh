using System;
using System.Data;
using System.Windows.Forms;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmNhanVien : Form
    {
        NhanVien nv = new NhanVien();
        FileXml Fxml = new FileXml();
        string MaNhanVien, TenNhanVien, NgaySinh, DiaChi, SDT, Email;
        public frmNhanVien()
        {
            InitializeComponent();
        }
        public void hienthiNhanVien()
        {
            DataTable dt = new DataTable();
            dt = Fxml.HienThi("NhanVien.xml");
            dgvNhanVien.DataSource = dt;

        }
        public void LoadDuLieu()
        {
            MaNhanVien = txtMaNhanVien.Text;
            TenNhanVien = txtTenNhanVien.Text;

            DiaChi = txtDiaChi.Text;
            SDT = txtSDT.Text;
            Email = txtEmail.Text;


        }
        private void NhanVien_Load(object sender, EventArgs e)
        {
            hienthiNhanVien();
        }
        private void Clear()
        {
            txtMaNhanVien.Clear();
            txtTenNhanVien.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtSDT.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nếu click vào header thì bỏ qua
            if (e.RowIndex < 0) return;

            int d = e.RowIndex;

            txtMaNhanVien.Text = dgvNhanVien.Rows[d].Cells[0].Value?.ToString();
            txtTenNhanVien.Text = dgvNhanVien.Rows[d].Cells[1].Value?.ToString();

            if (dgvNhanVien.Rows[d].Cells[2].Value != null)
            {
                DateTime ngaySinh;
                if (DateTime.TryParse(dgvNhanVien.Rows[d].Cells[2].Value.ToString(), out ngaySinh))
                {
                    dtpNgaySinh.Value = ngaySinh;
                }
            }

            txtDiaChi.Text = dgvNhanVien.Rows[d].Cells[3].Value?.ToString();
            txtSDT.Text = dgvNhanVien.Rows[d].Cells[4].Value?.ToString();
            txtEmail.Text = dgvNhanVien.Rows[d].Cells[5].Value?.ToString();

            LoadDuLieu();
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text) ||
                string.IsNullOrWhiteSpace(txtTenNhanVien.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            LoadDuLieu();

            if (nv.kiemtra(MaNhanVien))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                txtMaNhanVien.Focus();
                return;
            }

            DateTime dt = dtpNgaySinh.Value;
            string ngaySinh = dt.ToString("yyyy-MM-dd");

            nv.ThemNV(MaNhanVien, TenNhanVien, ngaySinh, DiaChi, SDT, Email);

            MessageBox.Show("Thêm nhân viên thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            hienthiNhanVien();
            Clear();
            txtMaNhanVien.Focus();
        }


        private void tbnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNhanVien.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            LoadDuLieu();

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn cập nhật nhân viên này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            DateTime dt = dtpNgaySinh.Value;
            string ngaySinh = dt.ToString("yyyy-MM-dd");

            nv.SuaNV(MaNhanVien, TenNhanVien, ngaySinh, DiaChi, SDT, Email);

            MessageBox.Show("Cập nhật nhân viên thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            hienthiNhanVien();
            Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNhanVien.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên có mã: " + txtMaNhanVien.Text + " ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                nv.xoaNV(txtMaNhanVien.Text);
                MessageBox.Show("Xóa nhân viên thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienthiNhanVien();
                Clear();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds.ReadXml("NhanVien.xml");

            if (ds.Tables.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong file XML!");
                return;
            }

            DataTable dtAll = ds.Tables["NhanVien"];
            string maTim = txtTimKiem.Text.Trim();

            // Tìm dòng có MaNhanVien khớp (sau khi Trim)
            DataRow foundRow = null;
            foreach (DataRow row in dtAll.Rows)
            {
                string ma = row["MaNhanVien"].ToString().Trim();
                if (ma.Equals(maTim, StringComparison.OrdinalIgnoreCase))
                {
                    foundRow = row;
                    break;
                }
            }

            if (foundRow == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên có mã: " + maTim);
                txtTimKiem.Clear();
                txtTimKiem.Focus();
                return;
            }

            // Nếu tìm thấy thì tạo DataTable hiển thị kết quả
            DataTable dtResult = new DataTable();
            dtResult.Columns.Add("Mã nhân viên");
            dtResult.Columns.Add("Họ và tên");
            dtResult.Columns.Add("Ngày sinh");
            dtResult.Columns.Add("Địa chỉ");
            dtResult.Columns.Add("Số điện thoại");
            dtResult.Columns.Add("Email");

            dtResult.Rows.Add(
                foundRow["MaNhanVien"].ToString().Trim(),
                foundRow["TenNhanVien"].ToString().Trim(),
                Convert.ToDateTime(foundRow["NgaySinh"]).ToString("yyyy-MM-dd"),
                foundRow["DiaChi"].ToString().Trim(),
                foundRow["SDT"].ToString().Trim(),
                foundRow["Email"].ToString().Trim()
            );

            dgvNhanVien.DataSource = dtResult;
        }

        private void tbnHienThi_Click(object sender, EventArgs e)
        {
            hienthiNhanVien();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\NhanVien.xml";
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
