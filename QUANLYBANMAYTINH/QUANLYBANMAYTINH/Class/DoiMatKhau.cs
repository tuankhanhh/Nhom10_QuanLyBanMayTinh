using System;
using System.Windows.Forms;
using System.Xml;

namespace QUANLYBANMAYTINH.Class
{
    public class DoiMatKhau
    {
        private string filePath = Application.StartupPath + "\\TaiKhoan.xml";

        // Kiểm tra mật khẩu cũ có đúng hay không
        public bool KiemTraMatKhauCu(string maNhanVien, string matKhauCu)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filePath);

                string xpath1 = $"NewDataSet/TaiKhoan[MaNhanVien='{maNhanVien}']";
                XmlNode node = doc.SelectSingleNode(xpath1);

                if (node == null) return false;

                // tìm nút MatKhau một cách an toàn
                XmlNode nodeMatKhau = node.SelectSingleNode("MatKhau");
                if (nodeMatKhau == null) return false;

                string matKhauHienTai = nodeMatKhau.InnerText.Trim();
                return string.Equals(matKhauHienTai, matKhauCu, StringComparison.Ordinal);
            }
            catch
            {
                return false;
            }
        }

        // Đổi mật khẩu mới cho tài khoản đang đăng nhập
        public bool DoiMatKhauMoi(string maNhanVien, string matKhauMoi)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filePath);

                // Thử tìm theo node <TaiKhoan>
                string xpath1 = $"NewDataSet/TaiKhoan[MaNhanVien='{maNhanVien}']";
                XmlNode node = doc.SelectSingleNode(xpath1);

                // Không tìm thấy thì trả về false
                if (node == null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản để đổi mật khẩu!");
                    return false;
                }

                // Kiểm tra tồn tại thẻ <MatKhau>
                XmlNode nodeMatKhau = node.SelectSingleNode("MatKhau");
                if (nodeMatKhau == null)
                {
                    MessageBox.Show("Không tìm thấy thẻ MatKhau trong file XML!");
                    return false;
                }

                // Cập nhật và lưu
                nodeMatKhau.InnerText = matKhauMoi;
                doc.Save(filePath);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đổi mật khẩu: " + ex.Message);
                return false;
            }
        }

    }
}
