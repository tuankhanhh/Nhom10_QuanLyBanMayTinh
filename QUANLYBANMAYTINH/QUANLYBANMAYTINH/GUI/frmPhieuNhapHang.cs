using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QUANLYBANMAYTINH.Class;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmPhieuNhapHang : Form
    {
        private PhieuNhap phieuNhap = new PhieuNhap();
        private string fileName = "PhieuNhap.xml";
        private NhanVien nv = new NhanVien();
        private MayTinh mt = new MayTinh();

        public frmPhieuNhapHang()
        {
            InitializeComponent();
        }

        private void frmPhieuNhapHang_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadMaMay();      
            LoadMaNhanVien();
            SetupGridViewStyle();
        }

        private void SetupGridViewStyle()
        {
            var dgv = dgvPhieuNhapHang;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;

            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(230, 230, 230);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.RowTemplate.Height = 32;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            dgv.ReadOnly = true;
        }

        private void LoadData()
        {
            DataSet ds = new DataSet();
            ds.ReadXml(fileName);

            if (ds.Tables.Count > 0)
                dgvPhieuNhapHang.DataSource = ds.Tables[0];
            else
                dgvPhieuNhapHang.DataSource = null;
        }

        private void LoadMaMay()
        {
            DataTable dt = mt.LoadMaMay();
            if (dt == null || dt.Rows.Count == 0)
            {
                cbbMaMay.DataSource = null;
                return;
            }

            cbbMaMay.DataSource = dt;
            cbbMaMay.DisplayMember = "TenMay";
            cbbMaMay.ValueMember = "MaMay";
            cbbMaMay.SelectedIndex = -1;
        }

        private void LoadMaNhanVien()
        {
            DataTable dt = nv.LoadMaNhanVien();
            if (dt == null || dt.Rows.Count == 0)
            {
                cbbMaNhanVien.DataSource = null;
                return;
            }

            cbbMaNhanVien.DataSource = dt;
            cbbMaNhanVien.DisplayMember = "MaNhanVien";
            cbbMaNhanVien.ValueMember = "MaNhanVien";
            cbbMaNhanVien.SelectedIndex = -1;
        }

        private void ClearText()
        {
            txtMaPhieu.Clear();
            txtSoLuong.Clear();
            dtpNgayLapPhieu.Value = DateTime.Now;

            if (cbbMaNhanVien.Items.Count > 0)
                cbbMaNhanVien.SelectedIndex = -1;

            if (cbbMaMay.Items.Count > 0)
                cbbMaMay.SelectedIndex = -1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text) ||
                cbbMaMay.SelectedIndex == -1 ||
                cbbMaNhanVien.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (phieuNhap.KiemTraMaPhieu(txtMaPhieu.Text.Trim()))
            {
                MessageBox.Show("Mã phiếu đã tồn tại!");
                return;
            }

            string maMay = cbbMaMay.SelectedValue.ToString();
            string maNV = cbbMaNhanVien.SelectedValue.ToString();

            phieuNhap.ThemPhieuNhap(
                txtMaPhieu.Text.Trim(),
                maMay,                               
                maNV,
                txtSoLuong.Text.Trim(),
                dtpNgayLapPhieu.Value.ToString("yyyy-MM-dd")
            );

            MessageBox.Show("Thêm phiếu nhập thành công!");
            LoadData();
            ClearText();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                cbbMaMay.SelectedValue == null ||
                cbbMaNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi sửa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbbMaMay.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn máy!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbbMaNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên > 0!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maPhieu = txtMaPhieu.Text.Trim();
            if (!phieuNhap.KiemTraMaPhieu(maPhieu))
            {
                MessageBox.Show("Không tìm thấy mã phiếu để sửa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn cập nhật phiếu nhập này không?",
                                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            string maMay = cbbMaMay.SelectedValue.ToString();
            string maNV = cbbMaNhanVien.SelectedValue.ToString();

            phieuNhap.SuaPhieuNhap(
                maPhieu,
                maMay,
                maNV,
                soLuong.ToString(),
                dtpNgayLapPhieu.Value.ToString("yyyy-MM-dd")
            );

            MessageBox.Show("Cập nhật phiếu nhập thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!phieuNhap.KiemTraMaPhieu(txtMaPhieu.Text.Trim()))
            {
                MessageBox.Show("Không tìm thấy mã phiếu để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phiếu này?", "Xác nhận",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            phieuNhap.XoaPhieuNhap(txtMaPhieu.Text.Trim());
            MessageBox.Show("Xóa phiếu nhập thành công!");
            LoadData();
            ClearText();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadMaMay();
            LoadMaNhanVien();
            MessageBox.Show("Dữ liệu đã được làm mới!");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPhieuNhapHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPhieuNhapHang.Rows[e.RowIndex];

            txtMaPhieu.Text = row.Cells["MaPhieu"].Value?.ToString();
            txtSoLuong.Text = row.Cells["SoLuongNhap"].Value?.ToString();
            dtpNgayLapPhieu.Text = row.Cells["NgayLapPhieu"].Value?.ToString();

            // set combobox Mã Máy
            var maMay = row.Cells["MaMay"].Value?.ToString();
            if (!string.IsNullOrEmpty(maMay))
                cbbMaMay.SelectedValue = maMay;
            else
                cbbMaMay.SelectedIndex = -1;

            // set combobox Mã Nhân Viên
            var maNV = row.Cells["MaNhanVien"].Value?.ToString();
            if (!string.IsNullOrEmpty(maNV))
                cbbMaNhanVien.SelectedValue = maNV;
            else
                cbbMaNhanVien.SelectedIndex = -1;
        }
    }
}
