using System;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Xml;

namespace QUANLYBANMAYTINH.Class
{
    class FileXml
    {
        string Conn = @"Data Source=localhost;Initial Catalog=dbQuanLyBanMayTinh;Integrated Security=True";

        public void Them(string duongDan, string noiDung)
        {
            XmlTextReader reader = new XmlTextReader(duongDan);
            XmlDocument doc = new XmlDocument();
            doc.Load(reader);
            reader.Close();
            XmlNode currNode;
            XmlDocumentFragment docFrag = doc.CreateDocumentFragment();
            docFrag.InnerXml = noiDung;
            currNode = doc.DocumentElement;
            currNode.InsertAfter(docFrag, currNode.LastChild);
            doc.Save(duongDan);
        }

        public void Xoa(string duongDan, string tenFileXML, string xoaTheoTruong, string giaTriTruong)
        {
            string fileName = Application.StartupPath + "\\" + duongDan;
            XmlDocument doc = new XmlDocument();
            doc.Load(fileName);
            XmlNode nodeCu = doc.SelectSingleNode("NewDataSet/" + tenFileXML + "[./" + xoaTheoTruong + "/text()='" + giaTriTruong + "']");
            doc.DocumentElement.RemoveChild(nodeCu);
            doc.Save(fileName);
        }

        public void Sua(string duongDan, string tenFile, string suaTheoTruong, string giaTriTruong, string noiDung)
        {
            string fileName = Application.StartupPath + "\\" + duongDan;

            XmlDocument doc = new XmlDocument();
            doc.Load(fileName);

            // Tìm node cần sửa
            XmlNode nodeCu = doc.SelectSingleNode("NewDataSet/" + tenFile + "[" + suaTheoTruong + "='" + giaTriTruong + "']");
            if (nodeCu == null)
            {
                MessageBox.Show("Không tìm thấy bản ghi có " + suaTheoTruong + " = " + giaTriTruong);
                return;
            }

            // Tạo node mới với nội dung mới
            XmlElement newNode = doc.CreateElement(tenFile);
            newNode.InnerXml = noiDung;

            // Thay thế node cũ bằng node mới
            XmlNode root = doc.DocumentElement;
            root.ReplaceChild(newNode, nodeCu);

            // Lưu lại
            doc.Save(fileName);
        }

        public string LayGiaTri(string duongDan, string truongA, string giaTriA, string truongB)
        {
            string giatriB = "";
            DataTable dt = new DataTable();
            dt = HienThi(duongDan);
            int soDongNhanVien = dt.Rows.Count;
            for (int i = 0; i < soDongNhanVien; i++)
            {
                if (dt.Rows[i][truongA].ToString().Trim().Equals(giaTriA))
                {
                    giatriB = dt.Rows[i][truongB].ToString();
                    return giatriB;
                }
            }
            return giatriB;
        }
        public void DoiMatKhau(string nguoiDung, string matKhau)
        {
            XmlDocument doc1 = new XmlDocument();
            doc1.Load(Application.StartupPath + "\\TaiKhoan.xml");
            XmlNode node1 = doc1.SelectSingleNode("NewDataSet/TaiKhoan[MaNhanVien = '" + nguoiDung + "']");
            if (node1 != null)
            {
                node1.ChildNodes[1].InnerText = matKhau;
                doc1.Save(Application.StartupPath + "\\TaiKhoan.xml");
            }
        }
        public void TimKiemXSLT(string data, string tenFileXML, string tenfileXSLT)
        {

            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load("\\" + tenfileXSLT + ".xslt");

            XsltArgumentList argList = new XsltArgumentList();

            argList.AddParam("Data", "", data);

            XmlWriter writer = XmlWriter.Create("\\" + tenFileXML + ".html");

            xslt.Transform(new XPathDocument("\\" + tenFileXML + ".xml"), argList, writer);
            writer.Close();
            System.Diagnostics.Process.Start("\\" + tenFileXML + ".html");
        }


        // Tạo file XML từ bảng trong SQL
        public void LuuXMLTuSQL(string tenBang)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Conn))
                {
                    string sql = $"SELECT * FROM {tenBang}";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataSet ds = new DataSet();
                    da.Fill(ds, tenBang);

                    string path = $"{tenBang}.xml";
                    ds.WriteXml(path, XmlWriteMode.WriteSchema);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu XML từ SQL ({tenBang}): {ex.Message}");
            }
        }

        // Đọc file XML và trả về DataTable
        public DataTable HienThi(string duongDan)
        {
            try
            {
                DataSet ds = new DataSet();
                ds.ReadXml(duongDan);

                // Kiểm tra xem có bảng nào không
                if (ds.Tables.Count == 0)
                {
                    MessageBox.Show("File XML không chứa bảng dữ liệu hợp lệ!", "Lỗi đọc XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                // Trả về bảng đầu tiên
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc XML: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Tạo file XML rỗng nếu chưa có
        public void TaoXML(string tenBang)
        {
            try
            {
                string path = $"{tenBang}.xml";
                if (!File.Exists(path))
                {
                    using (SqlConnection conn = new SqlConnection(Conn))
                    {
                        string sql = $"SELECT * FROM {tenBang}";
                        SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                        DataSet ds = new DataSet();
                        da.Fill(ds, tenBang);
                        ds.WriteXml(path, XmlWriteMode.WriteSchema);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo XML ({tenBang}): {ex.Message}");
            }
        }

        // Chạy câu lệnh SQL Insert/Update/Delete
        public void InsertOrUpDateSQL(string sql)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Conn))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thực thi SQL:\n{sql}\n\nChi tiết: {ex.Message}");
            }
        }

    }
}

