using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace QLLinhKienPC.Core
{
    /// <summary>
    /// Module 1: Lớp xử lý trung tâm SQL Server <-> XML, XSD, XmlDocument CRUD, XPath và XSLT
    /// Thiết kế bám sát chuẩn lớp TaoXML trong Mẫu Báo Cáo Đồ Án Công Nghệ XML (ĐH SPKT - ĐH Đà Nẵng)
    /// </summary>
    public class TaoXML
    {
        public static string ChuoiKetNoi { get; set; } =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QLLinhKienPC;Integrated Security=True;TrustServerCertificate=True";

        public static readonly string[] DanhSach10Bang = new[]
        {
            "LoaiLinhKien",
            "NhaCungCap",
            "NhanVien",
            "KhachHang",
            "LinhKien",
            "TaiKhoan",
            "PhieuNhap",
            "CTPhieuNhap",
            "HoaDon",
            "CTHoaDon"
        };

        private static string _thuMucGocProject;

        public static string ThuMucGoc
        {
            get
            {
                if (!string.IsNullOrEmpty(_thuMucGocProject)) return _thuMucGocProject;
                string startup = Application.StartupPath;
                DirectoryInfo dir = new DirectoryInfo(startup);
                for (int i = 0; i < 4 && dir != null; i++)
                {
                    if (Directory.Exists(Path.Combine(dir.FullName, "DataXML")) &&
                        Directory.Exists(Path.Combine(dir.FullName, "XSLT")))
                    {
                        _thuMucGocProject = dir.FullName;
                        return _thuMucGocProject;
                    }
                    dir = dir.Parent;
                }
                _thuMucGocProject = startup;
                return _thuMucGocProject;
            }
        }

        public static string LayDuongDanXML(string tenFileXML)
        {
            string clean = tenFileXML.TrimStart('\\', '/');
            if (!clean.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                clean += ".xml";
            string dir = Path.Combine(ThuMucGoc, "DataXML");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, clean);
        }

        public static string LayDuongDanXSD(string tenFileXSD)
        {
            string clean = tenFileXSD.TrimStart('\\', '/');
            if (!clean.EndsWith(".xsd", StringComparison.OrdinalIgnoreCase))
                clean += ".xsd";
            return Path.Combine(ThuMucGoc, "DataXML", clean);
        }

        public static string LayDuongDanXSLT(string tenFileXSLT)
        {
            string clean = tenFileXSLT.TrimStart('\\', '/');
            if (!clean.EndsWith(".xslt", StringComparison.OrdinalIgnoreCase))
                clean += ".xslt";
            return Path.Combine(ThuMucGoc, "XSLT", clean);
        }

        public static string LayDuongDanSQLScript()
        {
            return Path.Combine(ThuMucGoc, "Database", "QLLinhKienPC.sql");
        }

        // =========================================================================
        // 1. KẾT NỐI SQL SERVER & KẾT XUẤT SQL -> XML + XSD (taoXML)
        // =========================================================================

        public bool ThuDoTimServerSQL(out string serverTimThay)
        {
            string[] ungVien = new[]
            {
                @".\SQLEXPRESS",
                @"(localdb)\MSSQLLocalDB",
                @".",
                @"localhost"
            };

            foreach (string sv in ungVien)
            {
                string csMaster = $"Data Source={sv};Initial Catalog=master;Integrated Security=True;Connect Timeout=2";
                try
                {
                    using (SqlConnection con = new SqlConnection(csMaster))
                    {
                        con.Open();
                        serverTimThay = sv;
                        ChuoiKetNoi = $"Data Source={sv};Initial Catalog=QLLinhKienPC;Integrated Security=True";
                        return true;
                    }
                }
                catch
                {
                    // Thử ứng viên tiếp theo
                }
            }

            serverTimThay = "";
            return false;
        }

        public bool KiemTraKetNoiSQL(out string thongBao)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ChuoiKetNoi))
                {
                    con.Open();
                    thongBao = "Kết nối CSDL SQL Server QLLinhKienPC thành công!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Chưa kết nối được CSDL QLLinhKienPC: " + ex.Message;
                return false;
            }
        }

        public bool KhoiTaoCSDLTuFileSQL(out string thongBao)
        {
            try
            {
                string fileSql = LayDuongDanSQLScript();
                if (!File.Exists(fileSql))
                {
                    thongBao = "Không tìm thấy file kịch bản QLLinhKienPC.sql tại: " + fileSql;
                    return false;
                }

                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ChuoiKetNoi)
                {
                    InitialCatalog = "master"
                };

                string noiDungSql = File.ReadAllText(fileSql, Encoding.UTF8);
                string[] cacLenh = Regex.Split(noiDungSql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                using (SqlConnection con = new SqlConnection(builder.ConnectionString))
                {
                    con.Open();
                    foreach (string lenh in cacLenh)
                    {
                        if (!string.IsNullOrWhiteSpace(lenh))
                        {
                            using (SqlCommand cmd = new SqlCommand(lenh, con))
                            {
                                cmd.CommandTimeout = 30;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                thongBao = "Đã khởi tạo CSDL QLLinhKienPC (10 bảng + khóa ngoại + dữ liệu mẫu) trên SQL Server thành công!";
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi khởi tạo CSDL SQL Server: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Kết xuất 1 bảng từ SQL Server ra file XML chuẩn NewDataSet kèm lược đồ XSD (XmlWriteMode.WriteSchema)
        /// </summary>
        public void taoXML(string sql, string bang, string _FileXML)
        {
            using (SqlConnection con = new SqlConnection(ChuoiKetNoi))
            {
                con.Open();
                using (SqlDataAdapter ad = new SqlDataAdapter(sql, con))
                {
                    DataTable dt = new DataTable(bang);
                    ad.Fill(dt);

                    // Chuẩn hóa cột ngày giờ thành chuỗi định dạng chuẩn để hiển thị đồng nhất trên XML & XSLT
                    if (dt.Columns.Contains("NgayLap") && dt.Columns["NgayLap"].DataType == typeof(DateTime))
                        dt = ChuyenCotNgaySangChuoi(dt, "NgayLap");
                    if (dt.Columns.Contains("NgayNhap") && dt.Columns["NgayNhap"].DataType == typeof(DateTime))
                        dt = ChuyenCotNgaySangChuoi(dt, "NgayNhap");

                    string xmlPath = LayDuongDanXML(_FileXML);
                    string xsdPath = LayDuongDanXSD(bang + ".xsd");
                    dt.WriteXml(xmlPath, XmlWriteMode.WriteSchema);
                    dt.WriteXmlSchema(xsdPath);
                }
            }
        }

        private DataTable ChuyenCotNgaySangChuoi(DataTable goc, string tenCotNgay)
        {
            DataTable banSao = new DataTable(goc.TableName);
            foreach (DataColumn col in goc.Columns)
            {
                if (col.ColumnName == tenCotNgay)
                    banSao.Columns.Add(col.ColumnName, typeof(string));
                else
                    banSao.Columns.Add(col.ColumnName, col.DataType);
            }

            foreach (DataRow r in goc.Rows)
            {
                DataRow nr = banSao.NewRow();
                foreach (DataColumn col in goc.Columns)
                {
                    if (col.ColumnName == tenCotNgay && r[col] != DBNull.Value)
                        nr[col.ColumnName] = Convert.ToDateTime(r[col]).ToString("yyyy-MM-dd HH:mm:ss");
                    else
                        nr[col.ColumnName] = r[col];
                }
                banSao.Rows.Add(nr);
            }
            return banSao;
        }

        public bool KetXuatTatCaTuSQL(out string thongBao)
        {
            try
            {
                foreach (string bang in DanhSach10Bang)
                {
                    taoXML("SELECT * FROM " + bang, bang, bang + ".xml");
                }
                thongBao = "Đã kết xuất thành công toàn bộ 10 bảng SQL Server sang 10 tệp XML và 10 lược đồ XSD!";
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết xuất SQL -> XML: " + ex.Message;
                return false;
            }
        }

        // =========================================================================
        // 2. ĐỌC FILE XML LÊN DATATABLE / DATAGRIDVIEW (loadDataGridView)
        // =========================================================================

        public DataTable loadDataGridView(string _FileXML)
        {
            DataTable dt = new DataTable();
            string filePath = LayDuongDanXML(_FileXML);
            if (File.Exists(filePath))
            {
                using (FileStream fsReadXML = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    dt.ReadXml(fsReadXML);
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy tệp dữ liệu XML: " + filePath, "Cảnh báo XML",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return dt;
        }

        // =========================================================================
        // 3. THÊM / SỬA / XÓA TRỰC TIẾP TRÊN CÂY XML DOM (XmlDocument)
        // =========================================================================

        public void Them(string _FileXML, string xmlInner)
        {
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlDocumentFragment docFrag = doc.CreateDocumentFragment();
            docFrag.InnerXml = xmlInner;
            XmlNode root = doc.DocumentElement;
            root.AppendChild(docFrag);
            doc.Save(filePath);
        }

        public void ThemBanGhi(string _FileXML, string tenBang, Dictionary<string, string> truongDuLieu)
        {
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlElement phanTuMoi = doc.CreateElement(tenBang);
            foreach (KeyValuePair<string, string> kv in truongDuLieu)
            {
                XmlElement nutCon = doc.CreateElement(kv.Key);
                nutCon.InnerText = kv.Value ?? "";
                phanTuMoi.AppendChild(nutCon);
            }

            doc.DocumentElement.AppendChild(phanTuMoi);
            doc.Save(filePath);
        }

        public void Sua(string _FileXML, string bieuThucXPath, string xmlInner, string tenBang)
        {
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlElement root = doc.DocumentElement;
            XmlNode oldValue = root.SelectSingleNode(bieuThucXPath);
            if (oldValue != null)
            {
                XmlElement newValue = doc.CreateElement(tenBang);
                newValue.InnerXml = xmlInner;
                root.ReplaceChild(newValue, oldValue);
                doc.Save(filePath);
            }
        }

        public bool SuaBanGhi(string _FileXML, string bieuThucXPath, string tenBang, Dictionary<string, string> truongDuLieu)
        {
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlElement root = doc.DocumentElement;
            XmlNode nutCu = root.SelectSingleNode(bieuThucXPath);
            if (nutCu == null) return false;

            XmlElement nutMoi = doc.CreateElement(tenBang);
            foreach (KeyValuePair<string, string> kv in truongDuLieu)
            {
                XmlElement nutCon = doc.CreateElement(kv.Key);
                nutCon.InnerText = kv.Value ?? "";
                nutMoi.AppendChild(nutCon);
            }

            root.ReplaceChild(nutMoi, nutCu);
            doc.Save(filePath);
            return true;
        }

        public bool Xoa(string _FileXML, string bieuThucXPath)
        {
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode nodeCu = doc.DocumentElement.SelectSingleNode(bieuThucXPath);
            if (nodeCu == null) return false;
            doc.DocumentElement.RemoveChild(nodeCu);
            doc.Save(filePath);
            return true;
        }

        // =========================================================================
        // 4. TRUY VẤN XPATH, KIỂM TRA KHÓA CHÍNH, TỰ SINH MÃ & KIỂM ĐỊNH XSD
        // =========================================================================

        public DataTable TimKiemXPath(string _FileXML, string bieuThucXPath)
        {
            DataTable ketQua = loadDataGridView(_FileXML).Clone();
            string filePath = LayDuongDanXML(_FileXML);
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(filePath);

            XmlNodeList danhSachNut = xDoc.SelectNodes(bieuThucXPath);
            if (danhSachNut == null) return ketQua;

            foreach (XmlNode nut in danhSachNut)
            {
                if (nut.NodeType != XmlNodeType.Element) continue;
                DataRow dong = ketQua.NewRow();
                bool hopLe = false;
                foreach (DataColumn cot in ketQua.Columns)
                {
                    XmlNode con = nut.SelectSingleNode(cot.ColumnName);
                    if (con != null)
                    {
                        hopLe = true;
                        GanGiaTriCotAnToan(dong, cot, con.InnerText);
                    }
                }
                if (hopLe) ketQua.Rows.Add(dong);
            }
            return ketQua;
        }

        private void GanGiaTriCotAnToan(DataRow dong, DataColumn cot, string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                if (cot.DataType == typeof(string)) dong[cot.ColumnName] = "";
                else dong[cot.ColumnName] = DBNull.Value;
                return;
            }

            if (cot.DataType == typeof(int))
            {
                dong[cot.ColumnName] = int.TryParse(giaTri, out int v) ? v : 0;
            }
            else if (cot.DataType == typeof(decimal))
            {
                dong[cot.ColumnName] = decimal.TryParse(giaTri, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d) ? d : 0m;
            }
            else
            {
                dong[cot.ColumnName] = giaTri;
            }
        }

        public string LayGiaTri(string _FileXML, string truongA, string giaTriA, string truongB)
        {
            DataTable dt = loadDataGridView(_FileXML);
            if (!dt.Columns.Contains(truongA) || !dt.Columns.Contains(truongB)) return "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (string.Equals(dt.Rows[i][truongA]?.ToString().Trim(), giaTriA?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return dt.Rows[i][truongB]?.ToString() ?? "";
                }
            }
            return "";
        }

        public bool KiemTra(string _FileXML, string truongKiemTra, string giaTriKiemTra)
        {
            DataTable dt = loadDataGridView(_FileXML);
            if (!dt.Columns.Contains(truongKiemTra)) return false;
            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(r[truongKiemTra]?.ToString().Trim(), giaTriKiemTra?.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public string TaoMaTuDong(string tienTo, string _FileXML, string tenCot)
        {
            DataTable dt = loadDataGridView(_FileXML);
            int maxSo = 0;
            if (dt.Columns.Contains(tenCot))
            {
                foreach (DataRow r in dt.Rows)
                {
                    string ma = r[tenCot]?.ToString().Trim() ?? "";
                    if (ma.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
                    {
                        string phanSo = ma.Substring(tienTo.Length);
                        if (int.TryParse(phanSo, out int so) && so > maxSo)
                            maxSo = so;
                    }
                }
            }
            return tienTo + (maxSo + 1).ToString("D3");
        }

        public bool KiemTraHopLeXSD(string duongDanXMLTuyetDoi, string duongDanXSDTuyetDoi, out string thongBao)
        {
            List<string> dsLoi = new List<string>();
            try
            {
                // Nạp XML vào bộ nhớ; nếu là tệp NewDataSet có nhúng sẵn <xs:schema> inline thì tách phần dữ liệu để đối chiếu chuẩn với tệp .xsd độc lập
                XmlDocument doc = new XmlDocument();
                doc.Load(duongDanXMLTuyetDoi);
                if (doc.DocumentElement != null)
                {
                    List<XmlNode> nutSchemaInline = new List<XmlNode>();
                    foreach (XmlNode child in doc.DocumentElement.ChildNodes)
                    {
                        if (child.LocalName == "schema" && child.NamespaceURI == XmlSchema.Namespace)
                            nutSchemaInline.Add(child);
                    }
                    foreach (XmlNode sNode in nutSchemaInline)
                        doc.DocumentElement.RemoveChild(sNode);
                }

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.Schemas.Add(null, duongDanXSDTuyetDoi);
                settings.ValidationType = ValidationType.Schema;
                settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
                settings.ValidationEventHandler += (s, e) =>
                {
                    dsLoi.Add($"[{e.Severity}] {e.Message}");
                };

                using (StringReader sr = new StringReader(doc.OuterXml))
                using (XmlReader reader = XmlReader.Create(sr, settings))
                {
                    while (reader.Read()) { }
                }

                if (dsLoi.Count == 0)
                {
                    thongBao = "Tài liệu XML hợp lệ 100% theo lược đồ XSD!";
                    return true;
                }

                thongBao = "Phát hiện lỗi cấu trúc XSD:\n" + string.Join("\n", dsLoi);
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi đọc kiểm định XSD: " + ex.Message;
                return false;
            }
        }

        // =========================================================================
        // 5. CẬP NHẬT & ĐỒNG BỘ DỮ LIỆU TỪ 10 FILE XML VỀ SQL SERVER
        // =========================================================================

        public bool DongBoTatCaXMLVeSQL(out string thongBao)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ChuoiKetNoi))
                {
                    con.Open();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        try
                        {
                            // Xóa theo thứ tự bảng con -> bảng cha để đảm bảo toàn vẹn khóa ngoại FK
                            for (int i = DanhSach10Bang.Length - 1; i >= 0; i--)
                            {
                                using (SqlCommand cmdXoa = new SqlCommand("DELETE FROM " + DanhSach10Bang[i], con, tran))
                                {
                                    cmdXoa.ExecuteNonQuery();
                                }
                            }

                            // Chèn lại toàn bộ dữ liệu từ 10 file XML theo thứ tự bảng cha -> bảng con
                            for (int i = 0; i < DanhSach10Bang.Length; i++)
                            {
                                string tenBang = DanhSach10Bang[i];
                                DataTable dt = loadDataGridView(tenBang + ".xml");
                                ChenBangVaoSQL(con, tran, tenBang, dt);
                            }

                            tran.Commit();
                            thongBao = "Đã đồng bộ thành công toàn bộ 10 tệp XML về CSDL SQL Server QLLinhKienPC!";
                            return true;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi đồng bộ XML -> SQL Server: " + ex.Message;
                return false;
            }
        }

        private void ChenBangVaoSQL(SqlConnection con, SqlTransaction tran, string tenBang, DataTable dt)
        {
            if (dt.Columns.Count == 0 || dt.Rows.Count == 0) return;

            List<string> dsTenCot = new List<string>();
            List<string> dsThamSo = new List<string>();
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                dsTenCot.Add(dt.Columns[c].ColumnName);
                dsThamSo.Add("@p" + c);
            }

            string cauSql = $"INSERT INTO {tenBang} ({string.Join(", ", dsTenCot)}) VALUES ({string.Join(", ", dsThamSo)})";

            foreach (DataRow row in dt.Rows)
            {
                using (SqlCommand cmd = new SqlCommand(cauSql, con, tran))
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        string tenCot = dt.Columns[c].ColumnName;
                        object val = row[c];
                        string strVal = val == null || val == DBNull.Value ? "" : val.ToString().Trim();

                        // Các cột khóa ngoại cho phép NULL khi để trống trong XML (MaNV, MaKH, Email, GhiChu, SerialBaoHanh)
                        bool choPhepNull = tenCot == "MaNV" || tenCot == "MaKH" || tenCot == "Email" ||
                                           tenCot == "GhiChu" || tenCot == "MoTa" || tenCot == "SerialBaoHanh";

                        if (string.IsNullOrEmpty(strVal) && choPhepNull)
                        {
                            cmd.Parameters.AddWithValue("@p" + c, DBNull.Value);
                        }
                        else if ((tenCot == "NgayLap" || tenCot == "NgayNhap") && DateTime.TryParse(strVal, out DateTime d))
                        {
                            cmd.Parameters.AddWithValue("@p" + c, d);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@p" + c, val ?? "");
                        }
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Cố gắng tự đồng bộ ngầm về SQL Server nếu máy đang mở SQL Server (không làm gián đoạn nếu chạy chế độ XML độc lập)
        /// </summary>
        public void ThuDongBoNgamVeSQL()
        {
            try
            {
                DongBoTatCaXMLVeSQL(out _);
            }
            catch
            {
                // Chế độ XML độc lập vẫn hoạt động bình thường
            }
        }

        // =========================================================================
        // 6. BIẾN ĐỔI XSLT HIỂN THỊ TRÊN TRÌNH DUYỆT WEB (TimKiemXSLT & Xuất Chứng Từ)
        // =========================================================================

        public void TimKiemXSLT(string tuKhoa, string tenFileXML, string tenFileXSLT)
        {
            string xmlPath = LayDuongDanXML(tenFileXML);
            string xsltPath = LayDuongDanXSLT(tenFileXSLT);

            string outDir = Path.Combine(ThuMucGoc, "BaoCaoHTML");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            string tenHtml = Path.GetFileNameWithoutExtension(tenFileXML) + "_BaoCaoXSLT.html";
            string htmlPath = Path.Combine(outDir, tenHtml);

            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            XsltArgumentList argList = new XsltArgumentList();
            argList.AddParam("Data", "", tuKhoa ?? "");

            XmlWriterSettings writerSettings = new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true,
                OmitXmlDeclaration = true
            };

            using (StreamWriter sw = new StreamWriter(htmlPath, false, new UTF8Encoding(false)))
            {
                xslt.Transform(new XPathDocument(xmlPath), argList, sw);
            }

            Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
        }

        public void XuatHoaDonChiTietXSLT(string maHD)
        {
            DataTable dtHD = loadDataGridView("HoaDon.xml");
            DataTable dtCT = loadDataGridView("CTHoaDon.xml");
            DataRow hdRow = null;
            foreach (DataRow r in dtHD.Rows)
            {
                if (string.Equals(r["MaHD"].ToString().Trim(), maHD.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    hdRow = r;
                    break;
                }
            }
            if (hdRow == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn " + maHD, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = hdRow["MaKH"].ToString().Trim();
            string maNV = hdRow["MaNV"].ToString().Trim();
            string tenKH = LayGiaTri("KhachHang.xml", "MaKH", maKH, "HoTen");
            string sdtKH = LayGiaTri("KhachHang.xml", "MaKH", maKH, "SDT");
            string diaChiKH = LayGiaTri("KhachHang.xml", "MaKH", maKH, "DiaChi");
            string tenNV = string.IsNullOrEmpty(maNV)
                ? "Chờ nhân viên xác nhận"
                : $"{LayGiaTri("NhanVien.xml", "MaNV", maNV, "HoTen")} ({maNV})";

            XmlDocument doc = new XmlDocument();
            XmlElement root = doc.CreateElement("ChungTu");
            doc.AppendChild(root);

            ThemNutCon(doc, root, "TieuDe", "HÓA ĐƠN BÁN HÀNG & PHIẾU BẢO HÀNH LINH KIỆN PC");
            ThemNutCon(doc, root, "MaPhieu", maHD);
            ThemNutCon(doc, root, "NgayLap", hdRow["NgayLap"].ToString());
            ThemNutCon(doc, root, "TrangThai", hdRow["TrangThai"].ToString());
            ThemNutCon(doc, root, "DoiTac", $"{tenKH} ({maKH})");
            ThemNutCon(doc, root, "SDTDoiTac", sdtKH);
            ThemNutCon(doc, root, "DiaChiDoiTac", diaChiKH);
            ThemNutCon(doc, root, "NhanVienLap", tenNV);
            ThemNutCon(doc, root, "GhiChu", hdRow["GhiChu"].ToString());
            ThemNutCon(doc, root, "TongTien", hdRow["TongTien"].ToString());

            XmlElement chiTiet = doc.CreateElement("ChiTiet");
            root.AppendChild(chiTiet);

            foreach (DataRow ct in dtCT.Rows)
            {
                if (!string.Equals(ct["MaHD"].ToString().Trim(), maHD.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                string maLK = ct["MaLK"].ToString().Trim();
                string tenLK = LayGiaTri("LinhKien.xml", "MaLK", maLK, "TenLK");
                string thangBH = LayGiaTri("LinhKien.xml", "MaLK", maLK, "BaoHanh");
                string serial = ct["SerialBaoHanh"]?.ToString().Trim() ?? "";
                string hienThiBH = string.IsNullOrEmpty(serial)
                    ? $"BH {thangBH} tháng (Chờ cấp Serial)"
                    : $"{serial} (BH {thangBH} tháng)";

                XmlElement dong = doc.CreateElement("Dong");
                ThemNutCon(doc, dong, "MaLK", maLK);
                ThemNutCon(doc, dong, "TenLK", tenLK);
                ThemNutCon(doc, dong, "SoLuong", ct["SLMua"].ToString());
                ThemNutCon(doc, dong, "DonGia", ct["DonGia"].ToString());
                ThemNutCon(doc, dong, "ThanhTien", ct["ThanhTien"].ToString());
                ThemNutCon(doc, dong, "BaoHanh", hienThiBH);
                chiTiet.AppendChild(dong);
            }

            BienDoiChungTuMoTrinhDuyet(doc, "HoaDon_" + maHD + ".html");
        }

        public void XuatPhieuNhapChiTietXSLT(string maPN)
        {
            DataTable dtPN = loadDataGridView("PhieuNhap.xml");
            DataTable dtCT = loadDataGridView("CTPhieuNhap.xml");
            DataRow pnRow = null;
            foreach (DataRow r in dtPN.Rows)
            {
                if (string.Equals(r["MaPN"].ToString().Trim(), maPN.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    pnRow = r;
                    break;
                }
            }
            if (pnRow == null) return;

            string maNCC = pnRow["MaNCC"].ToString().Trim();
            string maNV = pnRow["MaNV"].ToString().Trim();
            string tenNCC = LayGiaTri("NhaCungCap.xml", "MaNCC", maNCC, "TenNCC");
            string sdtNCC = LayGiaTri("NhaCungCap.xml", "MaNCC", maNCC, "SDT");
            string dcNCC = LayGiaTri("NhaCungCap.xml", "MaNCC", maNCC, "DiaChi");
            string tenNV = $"{LayGiaTri("NhanVien.xml", "MaNV", maNV, "HoTen")} ({maNV})";

            XmlDocument doc = new XmlDocument();
            XmlElement root = doc.CreateElement("ChungTu");
            doc.AppendChild(root);

            ThemNutCon(doc, root, "TieuDe", "PHIẾU NHẬP KHO LINH KIỆN TỪ NHÀ CUNG CẤP");
            ThemNutCon(doc, root, "MaPhieu", maPN);
            ThemNutCon(doc, root, "NgayLap", pnRow["NgayNhap"].ToString());
            ThemNutCon(doc, root, "TrangThai", "Đã nhập kho & cộng tồn kho");
            ThemNutCon(doc, root, "DoiTac", $"{tenNCC} ({maNCC})");
            ThemNutCon(doc, root, "SDTDoiTac", sdtNCC);
            ThemNutCon(doc, root, "DiaChiDoiTac", dcNCC);
            ThemNutCon(doc, root, "NhanVienLap", tenNV);
            ThemNutCon(doc, root, "GhiChu", pnRow["GhiChu"].ToString());
            ThemNutCon(doc, root, "TongTien", pnRow["TongTienNhap"].ToString());

            XmlElement chiTiet = doc.CreateElement("ChiTiet");
            root.AppendChild(chiTiet);

            foreach (DataRow ct in dtCT.Rows)
            {
                if (!string.Equals(ct["MaPN"].ToString().Trim(), maPN.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                string maLK = ct["MaLK"].ToString().Trim();
                string tenLK = LayGiaTri("LinhKien.xml", "MaLK", maLK, "TenLK");
                string thangBH = LayGiaTri("LinhKien.xml", "MaLK", maLK, "BaoHanh");

                XmlElement dong = doc.CreateElement("Dong");
                ThemNutCon(doc, dong, "MaLK", maLK);
                ThemNutCon(doc, dong, "TenLK", tenLK);
                ThemNutCon(doc, dong, "SoLuong", ct["SLNhap"].ToString());
                ThemNutCon(doc, dong, "DonGia", ct["DonGiaNhap"].ToString());
                ThemNutCon(doc, dong, "ThanhTien", ct["ThanhTien"].ToString());
                ThemNutCon(doc, dong, "BaoHanh", $"BH hãng {thangBH} tháng");
                chiTiet.AppendChild(dong);
            }

            BienDoiChungTuMoTrinhDuyet(doc, "PhieuNhap_" + maPN + ".html");
        }

        private void BienDoiChungTuMoTrinhDuyet(XmlDocument doc, string tenFileHTML)
        {
            string xsltPath = LayDuongDanXSLT("XSLTInChungTu.xslt");
            string outDir = Path.Combine(ThuMucGoc, "BaoCaoHTML");
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            string htmlPath = Path.Combine(outDir, tenFileHTML);

            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            using (XmlNodeReader nr = new XmlNodeReader(doc))
            using (StreamWriter sw = new StreamWriter(htmlPath, false, new UTF8Encoding(false)))
            {
                xslt.Transform(nr, null, sw);
            }

            Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
        }

        private void ThemNutCon(XmlDocument doc, XmlElement cha, string tenNut, string giaTri)
        {
            XmlElement e = doc.CreateElement(tenNut);
            e.InnerText = giaTri ?? "";
            cha.AppendChild(e);
        }
    }
}
