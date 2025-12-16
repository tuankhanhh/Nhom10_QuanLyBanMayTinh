using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ClosedXML.Excel;

namespace QUANLYBANMAYTINH.GUI
{
    public partial class frmThongKeDoanhThu : Form
    {
        public frmThongKeDoanhThu()
        {
            InitializeComponent();

            dgvDoanhThu.CellFormatting += dgvDoanhThu_CellFormatting;

            dgvDoanhThu.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dgvDoanhThu.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 11F);
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // Load năm theo dữ liệu XML
            DataSet ds = new DataSet();
            ds.ReadXml("HoaDon.xml");

            var years = ds.Tables[0].AsEnumerable()
                .Select(r => DateTime.Parse(r["NgayLap"].ToString()).Year)
                .Distinct()
                .OrderBy(y => y);

            foreach (int y in years)
                cbbNam.Items.Add(y);

            if (cbbNam.Items.Count > 0)
                cbbNam.SelectedIndex = 0;

            // Tạo chart area
            chartDoanhThu.ChartAreas.Add(new ChartArea());

            // Cấu hình cho ChartArea (làm lưới mờ đi)
            var ca = chartDoanhThu.ChartAreas[0];
            ca.BackColor = System.Drawing.Color.White;

            // Lưới trục X
            ca.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 230, 230);
            ca.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Solid;

            // Lưới trục Y
            ca.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(230, 230, 230);
            ca.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Solid;

            // Tùy chọn: làm đậm trục, mờ lưới
            ca.AxisX.LineColor = System.Drawing.Color.FromArgb(180, 180, 180);
            ca.AxisY.LineColor = System.Drawing.Color.FromArgb(180, 180, 180);

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cbbNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn năm!");
                return;
            }
            int nam = int.Parse(cbbNam.SelectedItem.ToString());
            ThongKeDoanhThuTheoNam(nam);
        }

        private void ThongKeDoanhThuTheoNam(int nam)
        {
            DataSet ds = new DataSet();
            ds.ReadXml("HoaDon.xml");

            // Tạo bảng doanh thu
            DataTable dt = new DataTable();
            dt.Columns.Add("Thang", typeof(string));
            dt.Columns.Add("DoanhThu", typeof(long));

            long[] doanhThuThang = new long[12];

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DateTime ngay = DateTime.Parse(row["NgayLap"].ToString());
                if (ngay.Year == nam)
                {
                    int thang = ngay.Month;
                    doanhThuThang[thang - 1] += Convert.ToInt64(row["TongTien"]);
                }
            }

            // Đổ dữ liệu vào DataTable
            for (int i = 0; i < 12; i++)
            {
                dt.Rows.Add($"Tháng {i + 1}", doanhThuThang[i]);
            }

            dgvDoanhThu.DataSource = dt;

            dgvDoanhThu.Columns["Thang"].HeaderText = "Tháng";
            dgvDoanhThu.Columns["DoanhThu"].HeaderText = "Doanh thu";

            // Vẽ biểu đồ
            chartDoanhThu.Series.Clear();

            Series series = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.DodgerBlue,
                IsValueShownAsLabel = true
            };

            for (int i = 0; i < 12; i++)
                series.Points.AddXY("T" + (i + 1), doanhThuThang[i]);

            chartDoanhThu.Series.Add(series);
        }

        private string DocBaSo(int number, bool docDayDu)
        {
            string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm",
                               "sáu", "bảy", "tám", "chín" };

            int tram = number / 100;
            int chuc = (number / 10) % 10;
            int donvi = number % 10;

            string result = "";

            if (tram > 0)
            {
                result += chuSo[tram] + " trăm";
                if (chuc == 0 && donvi > 0) result += " linh";
            }
            else if (docDayDu && (chuc > 0 || donvi > 0))
            {
                result += "không trăm";
                if (chuc == 0 && donvi > 0) result += " linh";
            }

            if (chuc > 1)
            {
                result += " " + chuSo[chuc] + " mươi";
                if (donvi == 1) result += " mốt";
                else if (donvi == 5) result += " lăm";
                else if (donvi > 0) result += " " + chuSo[donvi];
            }
            else if (chuc == 1)
            {
                result += " mười";
                if (donvi == 1) result += " một";
                else if (donvi == 5) result += " lăm";
                else if (donvi > 0) result += " " + chuSo[donvi];
            }
            else if (chuc == 0 && donvi > 0)
            {
                result += " " + chuSo[donvi];
            }

            return result.Trim();
        }

        private string DocSoTien(long soTien)
        {
            if (soTien == 0) return "không đồng";

            string[] hang = { "", "nghìn", "triệu", "tỷ" };
            string ketQua = "";
            int i = 0;

            while (soTien > 0)
            {
                int baSo = (int)(soTien % 1000);

                if (baSo != 0)
                {
                    string tien = DocBaSo(baSo, soTien > 1000);
                    ketQua = tien + " " + hang[i] + " " + ketQua;
                }

                soTien /= 1000;
                i++;
            }

            ketQua = ketQua.Trim();
            ketQua = char.ToUpper(ketQua[0]) + ketQua.Substring(1);

            return ketQua + " đồng";
        }

        private void dgvDoanhThu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDoanhThu.Columns[e.ColumnIndex].Name == "DoanhThu" &&
                e.Value != null && e.Value != DBNull.Value)
            {
                try
                {
                    long so = Convert.ToInt64(e.Value);
                    string chu = DocSoTien(so);

                    e.Value = $"{so:N0} đồng ({chu})";
                    e.FormattingApplied = true;
                }
                catch { }
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            save.FileName = "ThongKeDoanhThu.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("DoanhThu");
                        // Tạo tiêu đề
                        ws.Cell(1, 1).Value = "BÁO CÁO DOANH THU";
                        ws.Cell(1, 1).Style.Font.Bold = true;
                        ws.Cell(1, 1).Style.Font.FontSize = 16;
                        ws.Range(1, 1, 1, 2).Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        // Xuất tiêu đề cột
                        for (int i = 0; i < dgvDoanhThu.Columns.Count; i++)
                        {
                            ws.Cell(3, i + 1).Value = dgvDoanhThu.Columns[i].HeaderText;
                            ws.Cell(3, i + 1).Style.Font.Bold = true;
                            ws.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(52, 152, 219);
                            ws.Cell(3, i + 1).Style.Font.FontColor = XLColor.White;
                        }
                        // Xuất dữ liệu
                        for (int r = 0; r < dgvDoanhThu.Rows.Count; r++)
                        {
                            for (int c = 0; c < dgvDoanhThu.Columns.Count; c++)
                            {
                                ws.Cell(r + 4, c + 1).Value = dgvDoanhThu.Rows[r].Cells[c].Value?.ToString();
                            }
                        }
                        // Auto fit
                        ws.Columns().AdjustToContents();

                        wb.SaveAs(save.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message);
                }
            }
        }
    }
}
