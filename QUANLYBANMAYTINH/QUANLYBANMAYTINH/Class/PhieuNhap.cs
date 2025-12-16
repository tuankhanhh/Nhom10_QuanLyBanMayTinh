using System.Xml;

namespace QUANLYBANMAYTINH.Class
{
    class PhieuNhap
    {
        FileXml Fxml = new FileXml();

        // Kiểm tra mã phiếu nhập có tồn tại hay chưa
        public bool KiemTraMaPhieu(string maPhieu)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("PhieuNhap.xml");

            XmlNode node = doc.SelectSingleNode("NewDataSet/PhieuNhap[MaPhieu='" + maPhieu + "']");
            return node != null; // true nếu tồn tại, false nếu không
        }

        // Thêm phiếu nhập mới
        public void ThemPhieuNhap(string maPhieu, string maMay, string maNhanVien, string soLuongNhap, string ngayLapPhieu)
        {
            string noiDung =
                "<PhieuNhap>" +
                    "<MaPhieu>" + maPhieu + "</MaPhieu>" +
                    "<MaMay>" + maMay + "</MaMay>" +
                    "<MaNhanVien>" + maNhanVien + "</MaNhanVien>" +
                    "<SoLuongNhap>" + soLuongNhap + "</SoLuongNhap>" +
                    "<NgayLapPhieu>" + ngayLapPhieu + "</NgayLapPhieu>" +
                "</PhieuNhap>";

            Fxml.Them("PhieuNhap.xml", noiDung);
        }

        // Sửa phiếu nhập
        public void SuaPhieuNhap(string maPhieu, string maMay, string maNhanVien, string soLuongNhap, string ngayLapPhieu)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("PhieuNhap.xml");

            XmlNode node = doc.SelectSingleNode("NewDataSet/PhieuNhap[MaPhieu='" + maPhieu + "']");
            if (node != null)
            {
                node["MaMay"].InnerText = maMay;
                node["MaNhanVien"].InnerText = maNhanVien;
                node["SoLuongNhap"].InnerText = soLuongNhap;
                node["NgayLapPhieu"].InnerText = ngayLapPhieu;
                doc.Save("PhieuNhap.xml");
            }
        }

        // Xóa phiếu nhập
        public void XoaPhieuNhap(string maPhieu)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("PhieuNhap.xml");

            XmlNode node = doc.SelectSingleNode("NewDataSet/PhieuNhap[MaPhieu='" + maPhieu + "']");
            if (node != null)
            {
                node.ParentNode.RemoveChild(node);
                doc.Save("PhieuNhap.xml");
            }
        }
    }
}
