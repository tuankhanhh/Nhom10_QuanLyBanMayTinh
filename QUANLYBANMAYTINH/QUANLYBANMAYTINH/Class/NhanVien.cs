using System.Xml;
using System.Data;

namespace QUANLYBANMAYTINH.Class
{
    class NhanVien
    {
        FileXml Fxml = new FileXml();
        public bool kiemtra(string MaNhanVien)
        {
            XmlTextReader reader = new XmlTextReader("NhanVien.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            XmlNode node = doc.SelectSingleNode("NewDataSet/NhanVien[MaNhanVien='" + MaNhanVien + "']");
            reader.Close();
            bool kq = true;
            if (node != null)
            {
                return kq = true;
            }
            else
            {
                return kq = false;

            }
        }

        public void ThemNV(string MaNhanVien, string TenNhanVien, string NgaySinh, string DiaChi, string SDT, string Email)
        {
            // Tạo nội dung XML hợp lệ
            string noiDung =
                "<NhanVien>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<TenNhanVien>" + TenNhanVien + "</TenNhanVien>" +
                    "<NgaySinh>" + NgaySinh + "</NgaySinh>" +
                    "<DiaChi>" + DiaChi + "</DiaChi>" +
                    "<SDT>" + SDT + "</SDT>" +
                    "<Email>" + Email + "</Email>" +
                "</NhanVien>";

            // Gọi hàm thêm nút mới vào file XML
            Fxml.Them("NhanVien.xml",noiDung);
        }

        public void SuaNV(string MaNhanVien, string TenNhanVien, string NgaySinh, string DiaChi, string SDT, string Email)
        {
            // Chuẩn bị nội dung thay thế
            string noiDung =
                "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                "<TenNhanVien>" + TenNhanVien + "</TenNhanVien>" +
                "<NgaySinh>" + NgaySinh + "</NgaySinh>" +
                "<DiaChi>" + DiaChi + "</DiaChi>" +
                "<SDT>" + SDT + "</SDT>" +
                "<Email>" + Email + "</Email>";

            // Gọi hàm sửa theo khóa MaNhanVien
            Fxml.Sua("NhanVien.xml", "NhanVien", "MaNhanVien", MaNhanVien, noiDung);
        }
        public void xoaNV(string MaNhanVien)
        {
            Fxml.Xoa("NhanVien.xml", "NhanVien", "MaNhanVien", MaNhanVien);
        }

        public void XacNhanDiLam(string MaNhanVien, int Ngay, int Thang, int Nam)
        {
            XmlTextReader textread = new XmlTextReader("ChamCong.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(textread);
            textread.Close();
            XmlNode currNode;
            XmlDocumentFragment docFrag = doc.CreateDocumentFragment();
            docFrag.InnerXml = "<ChamCong>" +
            "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
            "<Ngay>" + Ngay + "</Ngay>" +
            "<Thang>" + Thang + "</Thang>" +
            "<Nam>" + Nam + "</Nam>" +
            "</ChamCong>";
            currNode = doc.DocumentElement;
            currNode.InsertAfter(docFrag, currNode.LastChild);
            doc.Save("ChamCong.xml");
        }

        public bool kiemtraNgayThang(string MaNhanVien, int Ngay, int Thang, int Nam)
        {
            DataTable dt = new DataTable();
            dt = Fxml.HienThi("ChamCong.xml");
            dt.DefaultView.RowFilter = "MaNhanVien ='" + MaNhanVien + "' AND Ngay='" + Ngay + "' AND Thang='" + Thang + "' AND Nam='" + Nam + "'";
            if (dt.DefaultView.Count > 0)

                return true;

            return false;
        }

        public DataTable LoadMaNhanVien()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaNhanVien");
            dt.Columns.Add("TenNhanVien");

            XmlTextReader reader = new XmlTextReader("NhanVien.xml");
            DataSet ds = new DataSet();

            ds.ReadXml(reader);
            reader.Close();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                dt.Rows.Add(row["MaNhanVien"].ToString(), row["TenNhanVien"].ToString());
            }
            return dt;
        }

        public string HoTen(string MaNhanVien)
        {
            return Fxml.LayGiaTri("NhanVien.xml", "MaNhanVien", MaNhanVien, "TenNhanVien"); ;
        }
    }
}
