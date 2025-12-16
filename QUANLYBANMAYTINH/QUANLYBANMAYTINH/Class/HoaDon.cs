using System.Data;
using System.Xml;

namespace QUANLYBANMAYTINH.Class
{
    class HoaDon
    {
        FileXml Fxml = new FileXml();

        // Kiểm tra số hóa đơn có tồn tại không
        public bool kiemtraSoHoaDon(string SoHoaDon)
        {
            XmlTextReader reader = new XmlTextReader("HoaDon.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);

            XmlNode node = doc.SelectSingleNode(
                "NewDataSet/HoaDon[SoHoaDon='" + SoHoaDon + "']"
            );

            reader.Close();

            if (node != null)
                return true;
            else
                return false;
        }

        // Thêm hóa đơn mới
        public void themHD(string SoHoaDon, string MaMay, string MaNhanVien,
                           string NgayLap, string SoLuong, string TongTien)
        {
            string noiDung =
                "<HoaDon>" +
                    "<SoHoaDon>" + SoHoaDon + "</SoHoaDon>" +
                    "<MaMay>" + MaMay + "</MaMay>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<NgayLap>" + NgayLap + "</NgayLap>" +
                    "<SoLuong>" + SoLuong + "</SoLuong>" +
                    "<TongTien>" + TongTien + "</TongTien>" +
                "</HoaDon>";

            Fxml.Them("HoaDon.xml", noiDung);
        }

        // Sửa thông tin hóa đơn
        public void suaHD(string SoHoaDon, string MaMay, string MaNhanVien,
                          string NgayLap, string SoLuong, string TongTien)
        {
            string noiDung =
                    "<SoHoaDon>" + SoHoaDon + "</SoHoaDon>" +
                    "<MaMay>" + MaMay + "</MaMay>" +
                    "<MaNhanVien>" + MaNhanVien + "</MaNhanVien>" +
                    "<NgayLap>" + NgayLap + "</NgayLap>" +
                    "<SoLuong>" + SoLuong + "</SoLuong>" +
                    "<TongTien>" + TongTien + "</TongTien>";

            Fxml.Sua("HoaDon.xml", "HoaDon", "SoHoaDon", SoHoaDon, noiDung);
        }

        // Xóa hóa đơn theo số hóa đơn
        public void xoaHD(string SoHoaDon)
        {
            Fxml.Xoa("HoaDon.xml", "HoaDon", "SoHoaDon", SoHoaDon);
        }

        public string TaoSoHoaDonMoi()
        {
            // Nếu chưa có file thì trả về 1
            if (!System.IO.File.Exists("HoaDon.xml"))
            {
                return "1";
            }

            XmlTextReader reader = new XmlTextReader("HoaDon.xml");
            DataSet ds = new DataSet();
            ds.ReadXml(reader);
            reader.Close();

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return "1";

            int max = 0;
            foreach (System.Data.DataRow row in ds.Tables[0].Rows)
            {
                int so;
                if (int.TryParse(row["SoHoaDon"].ToString(), out so))
                {
                    if (so > max) max = so;
                }
            }

            return (max + 1).ToString();
        }
    }
}
