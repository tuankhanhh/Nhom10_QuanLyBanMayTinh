using System.Data;

namespace QUANLYBANMAYTINH.Class
{
    public class HeThong
    {
        FileXml Fxml = new FileXml();

        // Tạo tất cả file XML (nếu chưa có)
        public void TaoTatCaXML()
        {
            string[] bang = { "ChamCong", "MayTinh", "HoaDon", "NhanVien", "NhaCungCap", "PhieuNhap", "TaiKhoan" };
            foreach (string tenBang in bang)
                Fxml.TaoXML(tenBang);
        }

        // Cập nhật dữ liệu từng bảng từ XML sang SQL
        private void CapNhatTungBang(string tenBang)
        {
            string duongDan = tenBang + ".xml";
            DataTable table = Fxml.HienThi(duongDan);
            foreach (DataRow row in table.Rows)
            {
                string sql = $"INSERT INTO {tenBang} VALUES(";
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    sql += $"N'{row[i].ToString().Trim().Replace("'", "''")}'";
                    if (i < table.Columns.Count - 1) sql += ",";
                }
                sql += ")";
                Fxml.InsertOrUpDateSQL(sql);
            }
        }

        // Cập nhật toàn bộ SQL từ XML
        public void CapNhatSQLTuXML()
        {
            // Thứ tự chuẩn để tránh lỗi khóa ngoại
            string[] bang = {"NhaCungCap", "NhanVien", "MayTinh", "HoaDon", "PhieuNhap", "TaiKhoan", "ChamCong"};

            // Xóa dữ liệu cũ theo thứ tự ngược lại (để tránh conflict)
            for (int i = bang.Length - 1; i >= 0; i--)
                Fxml.InsertOrUpDateSQL($"DELETE FROM {bang[i]}");

            // Thêm dữ liệu mới theo thứ tự đúng
            foreach (string tenBang in bang)
                CapNhatTungBang(tenBang);
        }

        // Xuất toàn bộ SQL → XML
        public void CapNhatXMLTuSQL()
        {
            string[] bang = { "ChamCong", "MayTinh", "HoaDon", "NhanVien", "NhaCungCap", "PhieuNhap", "TaiKhoan" };
            foreach (string tenBang in bang)
                Fxml.LuuXMLTuSQL(tenBang);
        }
    }
}
