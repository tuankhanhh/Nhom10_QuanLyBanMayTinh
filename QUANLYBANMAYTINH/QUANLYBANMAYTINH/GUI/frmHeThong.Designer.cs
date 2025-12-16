namespace QUANLYBANMAYTINH.GUI
{
    partial class frmHeThong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangNhap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhanSu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLTaiKhoanNV = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKinhDoanh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhapHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQLNhaCungCap = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýHóaĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChamCong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXacNhanDiLam = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKeNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHuongDan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongTin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChuyenDoiDuLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTuSQLSangXML = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTuXMLSangSQL = new System.Windows.Forms.ToolStripMenuItem();
            this.panelThongTin = new System.Windows.Forms.Panel();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.lblTenPhanMem = new System.Windows.Forms.Label();
            this.lblQuyen = new System.Windows.Forms.Label();
            this.labelQuyen = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.pnlStatusLeft = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.panelThongTin.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuQLNhanSu,
            this.mnuKinhDoanh,
            this.mnuChamCong,
            this.mnuBaoCaoThongKe,
            this.mnuTroGiup,
            this.mnuChuyenDoiDuLieu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 8, 0, 8);
            this.menuStrip1.Size = new System.Drawing.Size(1400, 43);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangNhap,
            this.mnuDoiMatKhau,
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuHeThong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuHeThong.Size = new System.Drawing.Size(142, 27);
            this.mnuHeThong.Text = "⚙ Hệ thống";
            // 
            // mnuDangNhap
            // 
            this.mnuDangNhap.Name = "mnuDangNhap";
            this.mnuDangNhap.Size = new System.Drawing.Size(232, 28);
            this.mnuDangNhap.Text = "🔐 Đăng nhập";
            this.mnuDangNhap.Click += new System.EventHandler(this.mnuDangNhap_Click);
            // 
            // mnuDoiMatKhau
            // 
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(232, 28);
            this.mnuDoiMatKhau.Text = "🔑 Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(232, 28);
            this.mnuDangXuat.Text = "🚪 Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(232, 28);
            this.mnuThoat.Text = "❌ Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuQLNhanSu
            // 
            this.mnuQLNhanSu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLNhanVien,
            this.mnuQLTaiKhoanNV});
            this.mnuQLNhanSu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuQLNhanSu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuQLNhanSu.Name = "mnuQLNhanSu";
            this.mnuQLNhanSu.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuQLNhanSu.Size = new System.Drawing.Size(195, 27);
            this.mnuQLNhanSu.Text = "👥 Quản lý nhân sự";
            // 
            // mnuQLNhanVien
            // 
            this.mnuQLNhanVien.Name = "mnuQLNhanVien";
            this.mnuQLNhanVien.Size = new System.Drawing.Size(346, 28);
            this.mnuQLNhanVien.Text = "👤 Quản lý nhân viên";
            this.mnuQLNhanVien.Click += new System.EventHandler(this.mnuQLNhanVien_Click);
            // 
            // mnuQLTaiKhoanNV
            // 
            this.mnuQLTaiKhoanNV.Name = "mnuQLTaiKhoanNV";
            this.mnuQLTaiKhoanNV.Size = new System.Drawing.Size(346, 28);
            this.mnuQLTaiKhoanNV.Text = "🔒 Quản lý tài khoản nhân viên";
            this.mnuQLTaiKhoanNV.Click += new System.EventHandler(this.mnuQLTaiKhoanNV_Click);
            // 
            // mnuKinhDoanh
            // 
            this.mnuKinhDoanh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQLSanPham,
            this.mnuQLNhapHang,
            this.mnuQLNhaCungCap,
            this.quảnLýHóaĐơnToolStripMenuItem});
            this.mnuKinhDoanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuKinhDoanh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuKinhDoanh.Name = "mnuKinhDoanh";
            this.mnuKinhDoanh.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuKinhDoanh.Size = new System.Drawing.Size(158, 27);
            this.mnuKinhDoanh.Text = "💼 Kinh doanh";
            // 
            // mnuQLSanPham
            // 
            this.mnuQLSanPham.Name = "mnuQLSanPham";
            this.mnuQLSanPham.Size = new System.Drawing.Size(295, 28);
            this.mnuQLSanPham.Text = "📦 Quản lý sản phẩm";
            this.mnuQLSanPham.Click += new System.EventHandler(this.mnuQLSanPham_Click);
            // 
            // mnuQLNhapHang
            // 
            this.mnuQLNhapHang.Name = "mnuQLNhapHang";
            this.mnuQLNhapHang.Size = new System.Drawing.Size(295, 28);
            this.mnuQLNhapHang.Text = "📥 Quản lý nhập hàng";
            this.mnuQLNhapHang.Click += new System.EventHandler(this.mnuQLNhapHang_Click);
            // 
            // mnuQLNhaCungCap
            // 
            this.mnuQLNhaCungCap.Name = "mnuQLNhaCungCap";
            this.mnuQLNhaCungCap.Size = new System.Drawing.Size(295, 28);
            this.mnuQLNhaCungCap.Text = "🏢 Quản lý nhà cung cấp";
            this.mnuQLNhaCungCap.Click += new System.EventHandler(this.mnuQLNhaCungCap_Click);
            // 
            // quảnLýHóaĐơnToolStripMenuItem
            // 
            this.quảnLýHóaĐơnToolStripMenuItem.Name = "quảnLýHóaĐơnToolStripMenuItem";
            this.quảnLýHóaĐơnToolStripMenuItem.Size = new System.Drawing.Size(295, 28);
            this.quảnLýHóaĐơnToolStripMenuItem.Text = "🚪Quản lý hóa đơn";
            this.quảnLýHóaĐơnToolStripMenuItem.Click += new System.EventHandler(this.quảnLýHóaĐơnToolStripMenuItem_Click);
            // 
            // mnuChamCong
            // 
            this.mnuChamCong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuXacNhanDiLam});
            this.mnuChamCong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuChamCong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuChamCong.Name = "mnuChamCong";
            this.mnuChamCong.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuChamCong.Size = new System.Drawing.Size(157, 27);
            this.mnuChamCong.Text = "⏰ Chấm công";
            // 
            // mnuXacNhanDiLam
            // 
            this.mnuXacNhanDiLam.Name = "mnuXacNhanDiLam";
            this.mnuXacNhanDiLam.Size = new System.Drawing.Size(241, 28);
            this.mnuXacNhanDiLam.Text = "✓ Xác nhận đi làm";
            this.mnuXacNhanDiLam.Click += new System.EventHandler(this.mnuXacNhanDiLam_Click_1);
            // 
            // mnuBaoCaoThongKe
            // 
            this.mnuBaoCaoThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoanhThu,
            this.mnuThongKeNhanVien});
            this.mnuBaoCaoThongKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuBaoCaoThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            this.mnuBaoCaoThongKe.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuBaoCaoThongKe.Size = new System.Drawing.Size(221, 27);
            this.mnuBaoCaoThongKe.Text = "📊 Báo cáo - Thống kê";
            // 
            // mnuDoanhThu
            // 
            this.mnuDoanhThu.Name = "mnuDoanhThu";
            this.mnuDoanhThu.Size = new System.Drawing.Size(280, 28);
            this.mnuDoanhThu.Text = "💰 Doanh thu";
            this.mnuDoanhThu.Click += new System.EventHandler(this.mnuDoanhThu_Click);
            // 
            // mnuThongKeNhanVien
            // 
            this.mnuThongKeNhanVien.Name = "mnuThongKeNhanVien";
            this.mnuThongKeNhanVien.Size = new System.Drawing.Size(280, 28);
            this.mnuThongKeNhanVien.Text = "📈 Thống kê nhân viên";
            this.mnuThongKeNhanVien.Visible = false;
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHuongDan,
            this.mnuThongTin});
            this.mnuTroGiup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuTroGiup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuTroGiup.Size = new System.Drawing.Size(136, 27);
            this.mnuTroGiup.Text = "❓ Trợ giúp";
            // 
            // mnuHuongDan
            // 
            this.mnuHuongDan.Name = "mnuHuongDan";
            this.mnuHuongDan.Size = new System.Drawing.Size(224, 28);
            this.mnuHuongDan.Text = "📖 Hướng dẫn";
            this.mnuHuongDan.Click += new System.EventHandler(this.mnuHuongDan_Click);
            // 
            // mnuThongTin
            // 
            this.mnuThongTin.Name = "mnuThongTin";
            this.mnuThongTin.Size = new System.Drawing.Size(224, 28);
            this.mnuThongTin.Text = "ℹ Thông tin";
            this.mnuThongTin.Click += new System.EventHandler(this.mnuThongTin_Click);
            // 
            // mnuChuyenDoiDuLieu
            // 
            this.mnuChuyenDoiDuLieu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTuSQLSangXML,
            this.mnuTuXMLSangSQL});
            this.mnuChuyenDoiDuLieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuChuyenDoiDuLieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.mnuChuyenDoiDuLieu.Name = "mnuChuyenDoiDuLieu";
            this.mnuChuyenDoiDuLieu.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.mnuChuyenDoiDuLieu.Size = new System.Drawing.Size(218, 27);
            this.mnuChuyenDoiDuLieu.Text = "🔄 Chuyển đổi dữ liệu";
            // 
            // mnuTuSQLSangXML
            // 
            this.mnuTuSQLSangXML.Name = "mnuTuSQLSangXML";
            this.mnuTuSQLSangXML.Size = new System.Drawing.Size(255, 28);
            this.mnuTuSQLSangXML.Text = "→ Từ SQL sang XML";
            this.mnuTuSQLSangXML.Click += new System.EventHandler(this.mnuTuSQLSangXML_Click_1);
            // 
            // mnuTuXMLSangSQL
            // 
            this.mnuTuXMLSangSQL.Name = "mnuTuXMLSangSQL";
            this.mnuTuXMLSangSQL.Size = new System.Drawing.Size(255, 28);
            this.mnuTuXMLSangSQL.Text = "← Từ XML sang SQL";
            this.mnuTuXMLSangSQL.Click += new System.EventHandler(this.mnuTuXMLSangSQL_Click_1);
            // 
            // panelThongTin
            // 
            this.panelThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelThongTin.Controls.Add(this.statusPanel);
            this.panelThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelThongTin.Location = new System.Drawing.Point(0, 750);
            this.panelThongTin.Margin = new System.Windows.Forms.Padding(4);
            this.panelThongTin.Name = "panelThongTin";
            this.panelThongTin.Size = new System.Drawing.Size(1400, 50);
            this.panelThongTin.TabIndex = 1;
            this.panelThongTin.Paint += new System.Windows.Forms.PaintEventHandler(this.panelThongTin_Paint);
            // 
            // statusPanel
            // 
            this.statusPanel.BackColor = System.Drawing.Color.Transparent;
            this.statusPanel.Controls.Add(this.lblTenPhanMem);
            this.statusPanel.Controls.Add(this.lblQuyen);
            this.statusPanel.Controls.Add(this.labelQuyen);
            this.statusPanel.Controls.Add(this.lblHoTen);
            this.statusPanel.Controls.Add(this.labelHoTen);
            this.statusPanel.Controls.Add(this.pnlStatusLeft);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Location = new System.Drawing.Point(0, 0);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(4);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.statusPanel.Size = new System.Drawing.Size(1400, 50);
            this.statusPanel.TabIndex = 0;
            // 
            // lblTenPhanMem
            // 
            this.lblTenPhanMem.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTenPhanMem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenPhanMem.ForeColor = System.Drawing.Color.White;
            this.lblTenPhanMem.Location = new System.Drawing.Point(900, 0);
            this.lblTenPhanMem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenPhanMem.Name = "lblTenPhanMem";
            this.lblTenPhanMem.Size = new System.Drawing.Size(485, 50);
            this.lblTenPhanMem.TabIndex = 5;
            this.lblTenPhanMem.Text = "HỆ THỐNG QUẢN LÝ BÁN MÁY TÍNH";
            this.lblTenPhanMem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblQuyen
            // 
            this.lblQuyen.AutoSize = true;
            this.lblQuyen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuyen.ForeColor = System.Drawing.Color.White;
            this.lblQuyen.Location = new System.Drawing.Point(428, 14);
            this.lblQuyen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuyen.Name = "lblQuyen";
            this.lblQuyen.Size = new System.Drawing.Size(27, 23);
            this.lblQuyen.TabIndex = 4;
            this.lblQuyen.Text = "—";
            // 
            // labelQuyen
            // 
            this.labelQuyen.AutoSize = true;
            this.labelQuyen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.labelQuyen.Location = new System.Drawing.Point(350, 14);
            this.labelQuyen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelQuyen.Name = "labelQuyen";
            this.labelQuyen.Size = new System.Drawing.Size(64, 23);
            this.labelQuyen.TabIndex = 3;
            this.labelQuyen.Text = "Quyền:";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoTen.ForeColor = System.Drawing.Color.White;
            this.lblHoTen.Location = new System.Drawing.Point(90, 14);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(142, 23);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Chưa đăng nhập";
            // 
            // labelHoTen
            // 
            this.labelHoTen.AutoSize = true;
            this.labelHoTen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHoTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.labelHoTen.Location = new System.Drawing.Point(15, 14);
            this.labelHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Size = new System.Drawing.Size(66, 23);
            this.labelHoTen.TabIndex = 1;
            this.labelHoTen.Text = "Họ tên:";
            // 
            // pnlStatusLeft
            // 
            this.pnlStatusLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(30)))));
            this.pnlStatusLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlStatusLeft.Location = new System.Drawing.Point(15, 0);
            this.pnlStatusLeft.Margin = new System.Windows.Forms.Padding(4);
            this.pnlStatusLeft.Name = "pnlStatusLeft";
            this.pnlStatusLeft.Size = new System.Drawing.Size(4, 50);
            this.pnlStatusLeft.TabIndex = 0;
            // 
            // frmHeThong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.panelThongTin);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmHeThong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý bán máy tính";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHeThong_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelThongTin.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void panelThongTin_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            // Tạo gradient cho status bar
            System.Drawing.Drawing2D.LinearGradientBrush gradientBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(
                    panelThongTin.ClientRectangle,
                    System.Drawing.Color.FromArgb(41, 128, 185),
                    System.Drawing.Color.FromArgb(52, 152, 219),
                    System.Drawing.Drawing2D.LinearGradientMode.Horizontal);

            e.Graphics.FillRectangle(gradientBrush, panelThongTin.ClientRectangle);
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDangNhap;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhanSu;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuQLTaiKhoanNV;
        private System.Windows.Forms.ToolStripMenuItem mnuKinhDoanh;
        private System.Windows.Forms.ToolStripMenuItem mnuQLSanPham;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhapHang;
        private System.Windows.Forms.ToolStripMenuItem mnuQLNhaCungCap;
        private System.Windows.Forms.ToolStripMenuItem mnuChamCong;
        private System.Windows.Forms.ToolStripMenuItem mnuXacNhanDiLam;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCaoThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuDoanhThu;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuHuongDan;
        private System.Windows.Forms.ToolStripMenuItem mnuThongTin;
        private System.Windows.Forms.ToolStripMenuItem mnuChuyenDoiDuLieu;
        private System.Windows.Forms.ToolStripMenuItem mnuTuSQLSangXML;
        private System.Windows.Forms.ToolStripMenuItem mnuTuXMLSangSQL;
        private System.Windows.Forms.Panel panelThongTin;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Panel pnlStatusLeft;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblQuyen;
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Label labelQuyen;
        private System.Windows.Forms.Label lblTenPhanMem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýHóaĐơnToolStripMenuItem;
    }
}