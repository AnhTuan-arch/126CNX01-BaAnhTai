using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmTimKiemXSLT : Form
    {
        private readonly TaoXML _xml = new TaoXML();

        // Tab 1: Tra cứu tổng hợp & In báo cáo
        private TabControl tabBangTimKiem;
        private TextBox txtTuKhoa;
        private DataGridView dgvXemTruoc;

        private readonly (string TieuDeTab, string FileXML, string FileXSLT)[] _dsBang = new[]
        {
            ("Linh Kiện", "LinhKien.xml", "XSLTLinhKien.xslt"),
            ("Đơn Hàng", "HoaDon.xml", "XSLTHoaDon.xslt"),
            ("Chi Tiết Đơn", "CTHoaDon.xml", "XSLTCTHoaDon.xslt"),
            ("Phiếu Nhập", "PhieuNhap.xml", "XSLTPhieuNhap.xslt"),
            ("Chi Tiết Nhập", "CTPhieuNhap.xml", "XSLTCTPhieuNhap.xslt"),
            ("Nhà Cung Cấp", "NhaCungCap.xml", "XSLTNhaCungCap.xslt"),
            ("Khách Hàng", "KhachHang.xml", "XSLTKhachHang.xslt"),
            ("Nhân Viên", "NhanVien.xml", "XSLTNhanVien.xslt"),
            ("Tài Khoản", "TaiKhoan.xml", "XSLTTaiKhoan.xslt"),
            ("Nhóm Linh Kiện", "LoaiLinhKien.xml", "XSLTLoaiLinhKien.xslt")
        };

        // Tab 2: Thống kê Doanh thu - Nhập kho - Biểu đồ Cột & Tròn
        private ComboBox cboNam, cboThang;
        private TextBox txtTimTopSP;
        private Label lblTongBan, lblTongNhap, lblSoDonHoanTat;
        private Panel pnlBieuDoCot, pnlBieuDoTron;
        private DataGridView dgvTopBanChay;
        private List<(string Nhan, decimal GiaTri)> _duLieuCot = new List<(string, decimal)>();
        private List<(string Nhom, decimal DoanhThu)> _duLieuTron = new List<(string, decimal)>();

        public frmTimKiemXSLT()
        {
            InitializeComponent();
            NapXemTruocBangDangChon();
            TinhToanThongKe();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Tra Cứu Tổng Hợp & Thống Kê Doanh Thu");
            this.Size = new Size(1200, 750);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "TRA CỨU DỮ LIỆU TỨC THỜI & THỐNG KÊ DOANH THU CỬA HÀNG",
                "Tìm kiếm theo từng ký tự gõ, xuất bảng báo cáo lên trình duyệt và thống kê biểu đồ trực quan"));

            TabControl mainTabs = new TabControl
            {
                Location = new Point(14, 70),
                Size = new Size(1156, 630),
                Font = GiaoDienHelper.FontDam
            };

            TabPage tabXslt = new TabPage("1. Tra cứu & In báo cáo") { BackColor = GiaoDienHelper.MauNenForm };
            TabPage tabThongKe = new TabPage("2. Thống kê doanh thu & Sản phẩm bán chạy") { BackColor = GiaoDienHelper.MauNenForm };

            XayDungTabTimKiem(tabXslt);
            XayDungTabThongKe(tabThongKe);

            mainTabs.TabPages.Add(tabXslt);
            mainTabs.TabPages.Add(tabThongKe);
            this.Controls.Add(mainTabs);
        }

        private void XayDungTabTimKiem(TabPage tab)
        {
            tabBangTimKiem = new TabControl
            {
                Location = new Point(12, 10),
                Size = new Size(1122, 34),
                Font = GiaoDienHelper.FontDam
            };

            foreach (var b in _dsBang)
            {
                // Loại bỏ hẳn tab Nhân viên và Tài khoản khi đăng nhập bằng Nhân viên
                if (!PhienDangNhap.LaAdmin && (b.FileXML == "TaiKhoan.xml" || b.FileXML == "NhanVien.xml"))
                    continue;
                TabPage tp = new TabPage(b.TieuDeTab) { Tag = b };
                tabBangTimKiem.TabPages.Add(tp);
            }
            tabBangTimKiem.SelectedIndexChanged += (s, e) => NapXemTruocBangDangChon();

            Panel pnlSearch = new Panel
            {
                Location = new Point(12, 50),
                Size = new Size(1122, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlSearch.Controls.Add(new Label
            {
                Text = "Tìm kiếm tức thời (gõ mã, tên, hãng, số điện thoại...):",
                Location = new Point(14, 19),
                AutoSize = true,
                Font = GiaoDienHelper.FontDam
            });

            txtTuKhoa = new TextBox { Location = new Point(390, 15), Size = new Size(360, 28) };
            txtTuKhoa.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvXemTruoc, txtTuKhoa.Text);

            Button btnXoaTim = new Button
            {
                Text = "Xóa lọc",
                Location = new Point(762, 11),
                Size = new Size(105, 36)
            };
            GiaoDienHelper.TrangTriNut(btnXoaTim, GiaoDienHelper.MauXamDam);
            btnXoaTim.Click += (s, e) => txtTuKhoa.Text = "";

            Button btnMoTrinhDuyet = new Button
            {
                Text = "Mở bản in trên trình duyệt",
                Location = new Point(876, 11),
                Size = new Size(230, 36)
            };
            GiaoDienHelper.TrangTriNut(btnMoTrinhDuyet, GiaoDienHelper.MauCanhBao);
            btnMoTrinhDuyet.Click += BtnMoTrinhDuyet_Click;

            pnlSearch.Controls.AddRange(new Control[] { txtTuKhoa, btnXoaTim, btnMoTrinhDuyet });

            dgvXemTruoc = new DataGridView
            {
                Location = new Point(12, 120),
                Size = new Size(1122, 468)
            };
            GiaoDienHelper.TrangTriDataGridView(dgvXemTruoc);

            tab.Controls.AddRange(new Control[] { tabBangTimKiem, pnlSearch, dgvXemTruoc });
        }

        private (string TieuDeTab, string FileXML, string FileXSLT) LayBangDangChon()
        {
            if (tabBangTimKiem.SelectedTab?.Tag is ValueTuple<string, string, string> b)
                return b;
            return _dsBang[0];
        }

        private void NapXemTruocBangDangChon()
        {
            var b = LayBangDangChon();
            DataTable dt = _xml.loadDataGridView(b.FileXML);
            dgvXemTruoc.DataSource = dt;
            GiaoDienHelper.DinhDangCotTienTe(dgvXemTruoc, "DonGia", "TongTien", "ThanhTien", "DonGiaNhap", "TongTienNhap");
            if (txtTuKhoa != null)
                GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvXemTruoc, txtTuKhoa.Text);
        }

        private void BtnMoTrinhDuyet_Click(object sender, EventArgs e)
        {
            var b = LayBangDangChon();
            _xml.TimKiemXSLT(txtTuKhoa.Text.Trim(), b.FileXML, b.FileXSLT);
        }

        private void XayDungTabThongKe(TabPage tab)
        {
            Panel pnlFilter = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(1122, 54),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlFilter.Controls.Add(new Label { Text = "Năm:", Location = new Point(16, 16), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboNam = new ComboBox { Location = new Point(66, 12), Size = new Size(125, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboNam.Items.AddRange(new object[] { "Tất cả năm", "2026", "2025", "2024" });
            cboNam.SelectedIndex = 0;
            cboNam.SelectedIndexChanged += (s, e) => TinhToanThongKe();

            pnlFilter.Controls.Add(new Label { Text = "Tháng:", Location = new Point(210, 16), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboThang = new ComboBox { Location = new Point(268, 12), Size = new Size(145, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboThang.Items.Add("Tất cả tháng");
            for (int m = 1; m <= 12; m++) cboThang.Items.Add("Tháng " + m);
            cboThang.SelectedIndex = 0;
            cboThang.SelectedIndexChanged += (s, e) => TinhToanThongKe();

            lblTongBan = new Label { Text = "Doanh thu: 0 đ", Location = new Point(440, 16), AutoSize = true, ForeColor = GiaoDienHelper.MauThanhCong, Font = GiaoDienHelper.FontDam };
            lblTongNhap = new Label { Text = "Tiền nhập kho: 0 đ", Location = new Point(665, 16), AutoSize = true, ForeColor = Color.FromArgb(109, 40, 217), Font = GiaoDienHelper.FontDam };
            lblSoDonHoanTat = new Label { Text = "Số đơn: 0", Location = new Point(915, 16), AutoSize = true, ForeColor = GiaoDienHelper.MauChinh, Font = GiaoDienHelper.FontDam };

            pnlFilter.Controls.AddRange(new Control[] { cboNam, cboThang, lblTongBan, lblTongNhap, lblSoDonHoanTat });

            pnlBieuDoCot = new Panel
            {
                Location = new Point(12, 74),
                Size = new Size(635, 274),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlBieuDoCot.Paint += VeBieuDoCot;

            pnlBieuDoTron = new Panel
            {
                Location = new Point(659, 74),
                Size = new Size(475, 274),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlBieuDoTron.Paint += VeBieuDoTron;

            GroupBox grpTop = new GroupBox
            {
                Text = "Sản phẩm bán chạy trong kỳ",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 356),
                Size = new Size(1122, 232),
                BackColor = Color.White
            };

            grpTop.Controls.Add(new Label { Text = "Tìm sản phẩm:", Location = new Point(765, 22), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimTopSP = new TextBox { Location = new Point(875, 18), Size = new Size(232, 26) };
            txtTimTopSP.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvTopBanChay, txtTimTopSP.Text);

            dgvTopBanChay = new DataGridView { Location = new Point(12, 50), Size = new Size(1096, 170) };
            GiaoDienHelper.TrangTriDataGridView(dgvTopBanChay);
            grpTop.Controls.Add(txtTimTopSP);
            grpTop.Controls.Add(dgvTopBanChay);

            tab.Controls.AddRange(new Control[] { pnlFilter, pnlBieuDoCot, pnlBieuDoTron, grpTop });
        }

        private void TinhToanThongKe()
        {
            DataTable dtHD = _xml.loadDataGridView("HoaDon.xml");
            DataTable dtCT = _xml.loadDataGridView("CTHoaDon.xml");
            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            DataTable dtPN = _xml.loadDataGridView("PhieuNhap.xml");

            int namLoc = cboNam.SelectedIndex <= 0 ? 0 : int.Parse(cboNam.Text);
            int thangLoc = cboThang.SelectedIndex;

            HashSet<string> dsMaHDHopLe = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> doanhThuTheoMoc = new Dictionary<string, decimal>();
            decimal tongDoanhThu = 0;

            foreach (DataRow r in dtHD.Rows)
            {
                string tt = r["TrangThai"]?.ToString().Trim() ?? "";
                if (tt == "Đã hủy" || tt == "Chờ xác nhận") continue;

                DateTime ngay = DateTime.TryParse(r["NgayLap"]?.ToString(), out DateTime d) ? d : DateTime.Now;
                if (namLoc > 0 && ngay.Year != namLoc) continue;
                if (thangLoc > 0 && ngay.Month != thangLoc) continue;

                decimal tien = decimal.TryParse(r["TongTien"]?.ToString(), out decimal t) ? t : 0;
                tongDoanhThu += tien;
                dsMaHDHopLe.Add(r["MaHD"].ToString().Trim());

                string moc = thangLoc > 0 ? ngay.ToString("dd/MM") : ngay.ToString("MM/yyyy");
                if (!doanhThuTheoMoc.ContainsKey(moc)) doanhThuTheoMoc[moc] = 0;
                doanhThuTheoMoc[moc] += tien;
            }

            decimal tongVonNhap = 0;
            foreach (DataRow r in dtPN.Rows)
            {
                DateTime ngay = DateTime.TryParse(r["NgayNhap"]?.ToString(), out DateTime d) ? d : DateTime.Now;
                if (namLoc > 0 && ngay.Year != namLoc) continue;
                if (thangLoc > 0 && ngay.Month != thangLoc) continue;
                if (decimal.TryParse(r["TongTienNhap"]?.ToString(), out decimal tn))
                    tongVonNhap += tn;
            }

            lblTongBan.Text = $"Doanh thu: {tongDoanhThu:N0} đ";
            lblTongNhap.Text = $"Tiền nhập kho: {tongVonNhap:N0} đ";
            lblSoDonHoanTat.Text = $"Đơn thành công: {dsMaHDHopLe.Count}";

            _duLieuCot = doanhThuTheoMoc.OrderBy(k => k.Key).Select(k => (k.Key, k.Value)).ToList();

            Dictionary<string, (string TenLK, string Loai, int TongSL, decimal TongTien)> thongKeSP =
                new Dictionary<string, (string, string, int, decimal)>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, decimal> theoLoai = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow ct in dtCT.Rows)
            {
                string mhd = ct["MaHD"]?.ToString().Trim() ?? "";
                if (!dsMaHDHopLe.Contains(mhd)) continue;

                string mlk = ct["MaLK"]?.ToString().Trim() ?? "";
                int sl = int.TryParse(ct["SLMua"]?.ToString(), out int s) ? s : 0;
                decimal tt = decimal.TryParse(ct["ThanhTien"]?.ToString(), out decimal t) ? t : 0;

                string tenLK = mlk, loai = "KHAC";
                foreach (DataRow lk in dtLK.Rows)
                {
                    if (string.Equals(lk["MaLK"].ToString().Trim(), mlk, StringComparison.OrdinalIgnoreCase))
                    {
                        tenLK = lk["TenLK"].ToString();
                        loai = lk["MaLoai"].ToString();
                        break;
                    }
                }

                if (!theoLoai.ContainsKey(loai)) theoLoai[loai] = 0;
                theoLoai[loai] += tt;

                if (!thongKeSP.ContainsKey(mlk))
                    thongKeSP[mlk] = (tenLK, loai, sl, tt);
                else
                {
                    var cu = thongKeSP[mlk];
                    thongKeSP[mlk] = (cu.TenLK, cu.Loai, cu.TongSL + sl, cu.TongTien + tt);
                }
            }

            _duLieuTron = theoLoai.OrderByDescending(x => x.Value).Select(x => (x.Key, x.Value)).ToList();

            DataTable dtTop = new DataTable();
            dtTop.Columns.Add("Hạng", typeof(int));
            dtTop.Columns.Add("Mã LK");
            dtTop.Columns.Add("Tên Linh Kiện Bán Chạy");
            dtTop.Columns.Add("Nhóm");
            dtTop.Columns.Add("Số Lượng Đã Bán", typeof(int));
            dtTop.Columns.Add("Doanh Thu (VNĐ)", typeof(decimal));

            int hang = 1;
            foreach (var item in thongKeSP.OrderByDescending(x => x.Value.TongSL).ThenByDescending(x => x.Value.TongTien))
            {
                dtTop.Rows.Add(hang++, item.Key, item.Value.TenLK, item.Value.Loai, item.Value.TongSL, item.Value.TongTien);
            }

            dgvTopBanChay.DataSource = dtTop;
            GiaoDienHelper.DinhDangCotTienTe(dgvTopBanChay, "Doanh Thu (VNĐ)");
            if (txtTimTopSP != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvTopBanChay, txtTimTopSP.Text);

            pnlBieuDoCot.Invalidate();
            pnlBieuDoTron.Invalidate();
        }

        private void VeBieuDoCot(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.DrawString("BIỂU ĐỒ CỘT DOANH THU BÁN HÀNG", GiaoDienHelper.FontDam,
                new SolidBrush(GiaoDienHelper.MauHeader), 14, 12);

            if (_duLieuCot.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu đơn đã duyệt trong thời gian này.", GiaoDienHelper.FontThuong, Brushes.Gray, 20, 120);
                return;
            }

            int left = 65, top = 46, right = pnlBieuDoCot.Width - 24, bottom = pnlBieuDoCot.Height - 36;
            int chartW = right - left, chartH = bottom - top;

            using (Pen axisPen = new Pen(Color.FromArgb(203, 213, 225), 1))
            {
                g.DrawLine(axisPen, left, top, left, bottom);
                g.DrawLine(axisPen, left, bottom, right, bottom);
            }

            decimal maxVal = _duLieuCot.Max(x => x.GiaTri);
            if (maxVal <= 0) maxVal = 1;

            int count = _duLieuCot.Count;
            float slotW = (float)chartW / count;
            float barW = Math.Min(56f, slotW * 0.58f);

            using (Brush barBrush = new SolidBrush(GiaoDienHelper.MauChinh))
            using (Font smallFont = new Font("Segoe UI", 8.25F, FontStyle.Bold))
            {
                for (int i = 0; i < count; i++)
                {
                    float ratio = (float)(_duLieuCot[i].GiaTri / maxVal);
                    float barH = Math.Max(4f, ratio * (chartH - 22));
                    float x = left + i * slotW + (slotW - barW) / 2f;
                    float y = bottom - barH;

                    g.FillRectangle(barBrush, x, y, barW, barH);
                    string tr = (_duLieuCot[i].GiaTri / 1000000m).ToString("0.0", CultureInfo.InvariantCulture) + "Tr";
                    g.DrawString(tr, smallFont, Brushes.DarkSlateGray, x - 2, y - 17);
                    g.DrawString(_duLieuCot[i].Nhan, smallFont, Brushes.DimGray, x - 2, bottom + 6);
                }
            }
        }

        private void VeBieuDoTron(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.DrawString("TỶ TRỌNG DOANH THU THEO NHÓM LINH KIỆN", GiaoDienHelper.FontDam,
                new SolidBrush(GiaoDienHelper.MauHeader), 14, 12);

            if (_duLieuTron.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu nhóm linh kiện.", GiaoDienHelper.FontThuong, Brushes.Gray, 20, 120);
                return;
            }

            Color[] bangMau = new[]
            {
                Color.FromArgb(2, 132, 199),
                Color.FromArgb(5, 150, 105),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(124, 58, 237),
                Color.FromArgb(220, 38, 38),
                Color.FromArgb(13, 148, 136),
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(71, 85, 105)
            };

            decimal tong = _duLieuTron.Sum(x => x.DoanhThu);
            if (tong <= 0) tong = 1;

            Rectangle pieRect = new Rectangle(22, 52, 190, 190);
            float startAngle = -90f;

            using (Font legFont = new Font("Segoe UI", 8.75F, FontStyle.Bold))
            {
                for (int i = 0; i < _duLieuTron.Count; i++)
                {
                    float pct = (float)(_duLieuTron[i].DoanhThu / tong);
                    float sweep = pct * 360f;
                    Color c = bangMau[i % bangMau.Length];

                    using (Brush b = new SolidBrush(c))
                    {
                        g.FillPie(b, pieRect, startAngle, sweep);
                        int ly = 56 + i * 26;
                        if (ly < pnlBieuDoTron.Height - 24)
                        {
                            g.FillRectangle(b, 235, ly + 2, 14, 14);
                            g.DrawString($"{_duLieuTron[i].Nhom}: {(pct * 100):0.0}% ({_duLieuTron[i].DoanhThu / 1000000m:0.0}Tr)",
                                legFont, Brushes.DarkSlateGray, 255, ly);
                        }
                    }
                    startAngle += sweep;
                }
            }

            g.FillEllipse(Brushes.White, new Rectangle(72, 102, 90, 90));
        }
    }
}
