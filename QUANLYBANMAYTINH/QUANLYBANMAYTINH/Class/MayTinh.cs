using System.Data;
using System.Xml;

namespace QUANLYBANMAYTINH.Class
{
    class MayTinh
    {
        FileXml Fxml = new FileXml();

        // Kiểm tra mã máy có tồn tại không
        public bool kiemtraMaMay(string MaMay)
        {
            XmlTextReader reader = new XmlTextReader("MayTinh.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            XmlNode node = doc.SelectSingleNode("NewDataSet/MayTinh[MaMay='" + MaMay + "']");
            reader.Close();

            if (node != null)
                return true;
            else
                return false;
        }

        // Thêm máy tính mới
        public void themMT(string MaMay, string TenMay, string CauHinh, string HangSX, string DonGia, string SoLuong, string MaNCC)
        {
            string noiDung = "<MayTinh>" +
                                "<MaMay>" + MaMay + "</MaMay>" +
                                "<TenMay>" + TenMay + "</TenMay>" +
                                "<CauHinh>" + CauHinh + "</CauHinh>" +
                                "<HangSX>" + HangSX + "</HangSX>" +
                                "<DonGia>" + DonGia + "</DonGia>" +
                                "<SoLuong>" + SoLuong + "</SoLuong>" +
                                "<MaNCC>" + MaNCC + "</MaNCC>" +
                             "</MayTinh>";

            Fxml.Them("MayTinh.xml", noiDung);
        }

        // Sửa thông tin máy tính
        public void suaMT(string MaMay, string TenMay, string CauHinh, string HangSX, string DonGia, string SoLuong, string MaNCC)
        {
            string noiDung =
                                "<MaMay>" + MaMay + "</MaMay>" +
                                "<TenMay>" + TenMay + "</TenMay>" +
                                "<CauHinh>" + CauHinh + "</CauHinh>" +
                                "<HangSX>" + HangSX + "</HangSX>" +
                                "<DonGia>" + DonGia + "</DonGia>" +
                                "<SoLuong>" + SoLuong + "</SoLuong>" +
                                "<MaNCC>" + MaNCC + "</MaNCC>";

            Fxml.Sua("MayTinh.xml", "MayTinh", "MaMay", MaMay, noiDung);
        }

        // Xóa máy tính theo mã
        public void xoaMT(string MaMay)
        {
            Fxml.Xoa("MayTinh.xml", "MayTinh", "MaMay", MaMay);
        }

        // Load danh sách mã máy và tên máy (để đưa vào ComboBox)
        public DataTable LoadMaMay()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaMay");
            dt.Columns.Add("TenMay");

            XmlTextReader reader = new XmlTextReader("MayTinh.xml");
            DataSet ds = new DataSet();

            ds.ReadXml(reader);
            reader.Close();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                dt.Rows.Add(row["MaMay"].ToString(), row["TenMay"].ToString());
            }

            return dt;
        }

        public string LayDonGia(string maMay)
        {
            XmlTextReader reader = new XmlTextReader("MayTinh.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            reader.Close();

            XmlNode node = doc.SelectSingleNode("NewDataSet/MayTinh[MaMay='" + maMay + "']");

            if (node != null && node["DonGia"] != null)
            {
                return node["DonGia"].InnerText;
            }

            return "0";
        }
    }
}
