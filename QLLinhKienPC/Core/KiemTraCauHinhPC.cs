using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace QLLinhKienPC.Core
{
    /// <summary>
    /// Kiểm tra tương thích phần cứng Build PC theo thời gian thực (Socket, RAM DDR4/DDR5, Kích thước Main/Case, Công suất Nguồn)
    /// Cho phép lọc ẩn ngay các linh kiện không tương thích khi người dùng vừa chọn bất kỳ thành phần nào.
    /// </summary>
    public static class KiemTraCauHinhPC
    {
        public static List<string> TrichXuatDanhSachSocket(string thongSo)
        {
            List<string> ds = new List<string>();
            if (string.IsNullOrEmpty(thongSo)) return ds;
            string upper = thongSo.ToUpperInvariant();
            if (upper.Contains("LGA1851")) ds.Add("LGA1851");
            if (upper.Contains("LGA1700")) ds.Add("LGA1700");
            if (upper.Contains("AM5")) ds.Add("AM5");
            if (upper.Contains("AM4")) ds.Add("AM4");
            return ds;
        }

        public static List<string> TrichXuatDanhSachRAM(string thongSo)
        {
            List<string> ds = new List<string>();
            if (string.IsNullOrEmpty(thongSo)) return ds;
            string upper = thongSo.ToUpperInvariant();
            if (upper.Contains("DDR4")) ds.Add("DDR4");
            if (upper.Contains("DDR5")) ds.Add("DDR5");
            return ds;
        }

        public static List<string> TrichXuatKichThuocForm(string thongSo)
        {
            List<string> ds = new List<string>();
            if (string.IsNullOrEmpty(thongSo)) return ds;
            string upper = thongSo.ToUpperInvariant();
            if (upper.Contains("MATX")) ds.Add("MATX");
            // Kiểm tra ATX độc lập (không trùng chữ MATX)
            if (Regex.IsMatch(upper, @"(^|[^M])ATX(\b|[^0-9])")) ds.Add("ATX");
            if (upper.Contains("ITX")) ds.Add("ITX");
            return ds;
        }

        public static int TrichXuatCongSuatNguonPSU(string thongSo)
        {
            if (string.IsNullOrEmpty(thongSo)) return 0;
            Match mPsu = Regex.Match(thongSo, @"Công suất\s*(\d+)\s*W", RegexOptions.IgnoreCase);
            if (mPsu.Success && int.TryParse(mPsu.Groups[1].Value, out int w)) return w;
            return 0;
        }

        public static int TrichXuatNguonDeXuatVGA(string thongSo)
        {
            if (string.IsNullOrEmpty(thongSo)) return 0;
            Match mDeXuat = Regex.Match(thongSo, @"Nguồn đề xuất\s*(\d+)\s*W", RegexOptions.IgnoreCase);
            if (mDeXuat.Success && int.TryParse(mDeXuat.Groups[1].Value, out int w)) return w;
            return 0;
        }

        private static bool CoGiaoNhau(List<string> a, List<string> b)
        {
            if (a.Count == 0 || b.Count == 0) return true;
            foreach (string x in a)
            {
                if (b.Contains(x)) return true;
            }
            return false;
        }

        /// <summary>
        /// Kiểm tra 1 dòng linh kiện ứng viên (thuộc nhóm maLoaiUngVien) có tương thích với các linh kiện đang được chọn ở các ô khác hay không.
        /// Dùng để chỉ hiển thị linh kiện phù hợp và loại bỏ linh kiện không tương thích khỏi danh sách chọn.
        /// </summary>
        public static bool KiemTraUngVienTuongThich(string maLoaiUngVien, DataRow ungVien, Dictionary<string, DataRow> dangChon)
        {
            string tsUngVien = ungVien["ThongSo"]?.ToString() ?? "";
            List<string> skUV = TrichXuatDanhSachSocket(tsUngVien);
            List<string> ramUV = TrichXuatDanhSachRAM(tsUngVien);
            List<string> formUV = TrichXuatKichThuocForm(tsUngVien);

            DataRow cpu = dangChon.ContainsKey("CPU") ? dangChon["CPU"] : null;
            DataRow main = dangChon.ContainsKey("MAIN") ? dangChon["MAIN"] : null;
            DataRow ram = dangChon.ContainsKey("RAM") ? dangChon["RAM"] : null;
            DataRow vga = dangChon.ContainsKey("VGA") ? dangChon["VGA"] : null;
            DataRow psu = dangChon.ContainsKey("PSU") ? dangChon["PSU"] : null;
            DataRow voCase = dangChon.ContainsKey("CASE") ? dangChon["CASE"] : null;
            DataRow cooler = dangChon.ContainsKey("COOLER") ? dangChon["COOLER"] : null;

            if (maLoaiUngVien == "CPU")
            {
                if (main != null)
                {
                    string tsMain = main["ThongSo"].ToString();
                    if (!CoGiaoNhau(skUV, TrichXuatDanhSachSocket(tsMain))) return false;
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(tsMain))) return false;
                }
                if (ram != null)
                {
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(ram["ThongSo"].ToString()))) return false;
                }
                if (cooler != null)
                {
                    if (!CoGiaoNhau(skUV, TrichXuatDanhSachSocket(cooler["ThongSo"].ToString()))) return false;
                }
            }
            else if (maLoaiUngVien == "MAIN")
            {
                if (cpu != null)
                {
                    string tsCpu = cpu["ThongSo"].ToString();
                    if (!CoGiaoNhau(skUV, TrichXuatDanhSachSocket(tsCpu))) return false;
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(tsCpu))) return false;
                }
                if (ram != null)
                {
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(ram["ThongSo"].ToString()))) return false;
                }
                if (voCase != null)
                {
                    if (!CoGiaoNhau(formUV, TrichXuatKichThuocForm(voCase["ThongSo"].ToString()))) return false;
                }
                if (cooler != null)
                {
                    if (!CoGiaoNhau(skUV, TrichXuatDanhSachSocket(cooler["ThongSo"].ToString()))) return false;
                }
            }
            else if (maLoaiUngVien == "RAM")
            {
                if (main != null)
                {
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(main["ThongSo"].ToString()))) return false;
                }
                if (cpu != null)
                {
                    if (!CoGiaoNhau(ramUV, TrichXuatDanhSachRAM(cpu["ThongSo"].ToString()))) return false;
                }
            }
            else if (maLoaiUngVien == "COOLER")
            {
                if (cpu != null && !CoGiaoNhau(skUV, TrichXuatDanhSachSocket(cpu["ThongSo"].ToString()))) return false;
                if (main != null && !CoGiaoNhau(skUV, TrichXuatDanhSachSocket(main["ThongSo"].ToString()))) return false;
            }
            else if (maLoaiUngVien == "CASE")
            {
                if (main != null && !CoGiaoNhau(formUV, TrichXuatKichThuocForm(main["ThongSo"].ToString()))) return false;
            }
            else if (maLoaiUngVien == "VGA")
            {
                if (psu != null)
                {
                    int wattNguon = TrichXuatCongSuatNguonPSU(psu["ThongSo"].ToString());
                    int wattYeuCau = TrichXuatNguonDeXuatVGA(tsUngVien);
                    if (wattNguon > 0 && wattYeuCau > 0 && wattNguon < wattYeuCau) return false;
                }
            }
            else if (maLoaiUngVien == "PSU")
            {
                int wattNguon = TrichXuatCongSuatNguonPSU(tsUngVien);
                if (vga != null && wattNguon > 0)
                {
                    int wattYeuCau = TrichXuatNguonDeXuatVGA(vga["ThongSo"].ToString());
                    if (wattYeuCau > 0 && wattNguon < wattYeuCau) return false;
                }
            }

            return true;
        }

        public static List<string> DanhGiaTuongThich(Dictionary<string, DataRow> cauHinhChon, out bool hopLeHoanToan)
        {
            List<string> ketQua = new List<string>();
            hopLeHoanToan = true;

            DataRow cpu = cauHinhChon.ContainsKey("CPU") ? cauHinhChon["CPU"] : null;
            DataRow main = cauHinhChon.ContainsKey("MAIN") ? cauHinhChon["MAIN"] : null;
            DataRow ram = cauHinhChon.ContainsKey("RAM") ? cauHinhChon["RAM"] : null;
            DataRow vga = cauHinhChon.ContainsKey("VGA") ? cauHinhChon["VGA"] : null;
            DataRow psu = cauHinhChon.ContainsKey("PSU") ? cauHinhChon["PSU"] : null;

            if (cpu != null)
            {
                var sk = TrichXuatDanhSachSocket(cpu["ThongSo"].ToString());
                var rm = TrichXuatDanhSachRAM(cpu["ThongSo"].ToString());
                ketQua.Add($"✔ Đã lọc linh kiện khớp CPU ({string.Join("/", sk)} · {string.Join("/", rm)})");
            }

            if (cpu != null && main != null)
            {
                var sk = TrichXuatDanhSachSocket(main["ThongSo"].ToString());
                ketQua.Add($"✔ Vi xử lý & Bo mạch chủ đồng bộ chân cắm {string.Join("/", sk)}");
            }

            if (main != null && ram != null)
            {
                var rm = TrichXuatDanhSachRAM(ram["ThongSo"].ToString());
                ketQua.Add($"✔ Bo mạch chủ & RAM đồng bộ chuẩn {string.Join("/", rm)}");
            }

            if (vga != null && psu != null)
            {
                int wPsu = TrichXuatCongSuatNguonPSU(psu["ThongSo"].ToString());
                int wVga = TrichXuatNguonDeXuatVGA(vga["ThongSo"].ToString());
                ketQua.Add($"✔ Nguồn {wPsu}W đáp ứng tốt mức yêu cầu {wVga}W của Card đồ họa");
            }
            else if (vga != null)
            {
                int wVga = TrichXuatNguonDeXuatVGA(vga["ThongSo"].ToString());
                if (wVga > 0) ketQua.Add($"ℹ Hệ thống đã tự lọc Nguồn từ {wVga}W trở lên cho Card đồ họa này");
            }

            if (ketQua.Count == 0)
            {
                ketQua.Add("ℹ Chọn bất kỳ linh kiện nào để hệ thống tự lọc các món tương thích.");
            }

            return ketQua;
        }

        public static void XuatCauHinhRaXML(string duongDanFile, string nguoiTao, Dictionary<string, DataRow> cauHinhChon)
        {
            XmlDocument doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));

            XmlElement root = doc.CreateElement("CauHinhPC");
            doc.AppendChild(root);

            decimal tongTien = 0;
            foreach (var kv in cauHinhChon)
            {
                if (kv.Value != null)
                    tongTien += Convert.ToDecimal(kv.Value["DonGia"]);
            }

            ThemNut(doc, root, "TenCauHinh", "Cấu hình PC cá nhân - Cửa hàng Ba Anh Tài");
            ThemNut(doc, root, "NguoiTao", string.IsNullOrEmpty(nguoiTao) ? "Khách hàng" : nguoiTao);
            ThemNut(doc, root, "NgayTao", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            ThemNut(doc, root, "TongTienDuKien", tongTien.ToString("0"));

            XmlElement ds = doc.CreateElement("DanhSachLinhKien");
            root.AppendChild(ds);

            foreach (var kv in cauHinhChon)
            {
                if (kv.Value == null) continue;
                XmlElement muc = doc.CreateElement("MucLinhKien");
                ThemNut(doc, muc, "MaLoai", kv.Key);
                ThemNut(doc, muc, "MaLK", kv.Value["MaLK"].ToString());
                ThemNut(doc, muc, "TenLK", kv.Value["TenLK"].ToString());
                ThemNut(doc, muc, "SoLuong", "1");
                ThemNut(doc, muc, "DonGia", Convert.ToDecimal(kv.Value["DonGia"]).ToString("0"));
                ds.AppendChild(muc);
            }

            doc.Save(duongDanFile);
        }

        public static bool NhapCauHinhTuXML(TaoXML xuly, string duongDanFile, out Dictionary<string, string> dsMaLKTheoLoai, out string thongBao)
        {
            dsMaLKTheoLoai = new Dictionary<string, string>();
            string xsdPath = TaoXML.LayDuongDanXSD("CauHinhPC.xsd");
            if (!xuly.KiemTraHopLeXSD(duongDanFile, xsdPath, out _))
            {
                thongBao = "Tệp cấu hình không đúng định dạng của cửa hàng!";
                return false;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(duongDanFile);
            XmlNodeList nodes = doc.SelectNodes("/CauHinhPC/DanhSachLinhKien/MucLinhKien");
            StringBuilder canhBao = new StringBuilder();

            if (nodes != null)
            {
                foreach (XmlNode n in nodes)
                {
                    string loai = n.SelectSingleNode("MaLoai")?.InnerText?.Trim() ?? "";
                    string maLK = n.SelectSingleNode("MaLK")?.InnerText?.Trim() ?? "";
                    if (!string.IsNullOrEmpty(loai) && !string.IsNullOrEmpty(maLK))
                    {
                        string ton = xuly.LayGiaTri("LinhKien.xml", "MaLK", maLK, "SoLuongTon");
                        if (string.IsNullOrEmpty(ton))
                            canhBao.AppendLine($"- Mã {maLK} hiện không còn kinh doanh.");
                        else if (int.TryParse(ton, out int slTon) && slTon <= 0)
                            canhBao.AppendLine($"- Linh kiện {maLK} hiện vừa tạm hết hàng.");
                        else
                            dsMaLKTheoLoai[loai] = maLK;
                    }
                }
            }

            thongBao = "Đã tải cấu hình máy tính thành công theo giá mới nhất!\n" + canhBao.ToString();
            return true;
        }

        private static void ThemNut(XmlDocument doc, XmlElement cha, string ten, string giaTri)
        {
            XmlElement el = doc.CreateElement(ten);
            el.InnerText = giaTri ?? "";
            cha.AppendChild(el);
        }
    }
}
