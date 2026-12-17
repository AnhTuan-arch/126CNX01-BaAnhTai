using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyHoaDon : Form
    {
        private readonly TaoXML _xml = new TaoXML();

        // Tab 1: Duyệt đơn khách đặt & Quản lý hóa đơn
        private ComboBox cboLocTrangThai;
        private TextBox txtTimHoaDon;
        private DataGridView dgvHoaDon, dgvChiTietHD;
        private Label lblThongTinDonChon;

        // Tab 2: Lập hóa đơn bán trực tiếp tại quầy
        private TextBox txtMaHDMoi, txtGhiChuQuay;
        private ComboBox cboKhachHangQuay, cboLinhKienQuay;
        private NumericUpDown nudSLMuaQuay;
        private DataGridView dgvGioQuay;
        private Label lblTongTienQuay;
        private DataTable _dtGioQuay;

        public frmQuanLyHoaDon()
        {
            InitializeComponent();
            KhoiTaoGioQuay();
            NapDanhMucQuay();
            TaiDanhSachHoaDon();
            LamMoiHoaDonQuay();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Đơn Hàng & Hóa Đơn");
            this.Size = new Size(1200, 750);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ ĐƠN ĐẶT HÀNG & BÁN HÀNG TẠI QUẦY",
                "Kiểm tra tồn kho, xác nhận đơn khách đặt, cấp mã bảo hành 36 tháng và in hóa đơn bán hàng"));

            TabControl tabs = new TabControl
            {
                Location = new Point(14, 70),
                Size = new Size(1156, 630),
                Font = GiaoDienHelper.FontDam
            };

            TabPage tabDuyet = new TabPage("1. Danh sách đơn hàng & Xác nhận đơn") { BackColor = GiaoDienHelper.MauNenForm };
            TabPage tabBanQuay = new TabPage("2. Bán hàng trực tiếp tại quầy") { BackColor = GiaoDienHelper.MauNenForm };

            XayDungTabDuyetDon(tabDuyet);
            XayDungTabBanTaiQuay(tabBanQuay);

            tabs.TabPages.Add(tabDuyet);
            tabs.TabPages.Add(tabBanQuay);
            this.Controls.Add(tabs);
        }

        private void XayDungTabDuyetDon(TabPage tab)
        {
            Panel pnlLoc = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(1122, 54),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlLoc.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(12, 16), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboLocTrangThai = new ComboBox { Location = new Point(95, 12), Size = new Size(150, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả đơn", "Chờ xác nhận", "Đã xác nhận", "Hoàn thành", "Đã hủy" });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachHoaDon();

            pnlLoc.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(258, 16), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimHoaDon = new TextBox { Location = new Point(342, 12), Size = new Size(205, 27) };
            txtTimHoaDon.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvHoaDon, txtTimHoaDon.Text);

            Button btnXacNhanDon = new Button { Text = "Xác nhận đơn", Location = new Point(562, 9), Size = new Size(140, 35) };
            GiaoDienHelper.TrangTriNut(btnXacNhanDon, GiaoDienHelper.MauThanhCong);
            btnXacNhanDon.Click += BtnXacNhanDon_Click;

            Button btnHoanThanh = new Button { Text = "Hoàn thành", Location = new Point(710, 9), Size = new Size(125, 35) };
            GiaoDienHelper.TrangTriNut(btnHoanThanh, GiaoDienHelper.MauChinh);
            btnHoanThanh.Click += BtnHoanThanh_Click;

            Button btnHuyDon = new Button { Text = "Hủy đơn", Location = new Point(843, 9), Size = new Size(105, 35) };
            GiaoDienHelper.TrangTriNut(btnHuyDon, GiaoDienHelper.MauNguyHiem);
            btnHuyDon.Click += BtnHuyDon_Click;

            Button btnInHoaDon = new Button { Text = "In hóa đơn", Location = new Point(956, 9), Size = new Size(152, 35) };
            GiaoDienHelper.TrangTriNut(btnInHoaDon, GiaoDienHelper.MauCanhBao);
            btnInHoaDon.Click += (s, e) =>
            {
                string maHD = LayMaHDDangChon();
                if (!string.IsNullOrEmpty(maHD)) _xml.XuatHoaDonChiTietXSLT(maHD);
            };

            pnlLoc.Controls.AddRange(new Control[] { cboLocTrangThai, txtTimHoaDon, btnXacNhanDon, btnHoanThanh, btnHuyDon, btnInHoaDon });

            GroupBox grpDS = new GroupBox
            {
                Text = "Danh sách đơn đặt hàng & hóa đơn",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 72),
                Size = new Size(1122, 260),
                BackColor = Color.White
            };

            dgvHoaDon = new DataGridView { Location = new Point(12, 26), Size = new Size(1096, 222) };
            GiaoDienHelper.TrangTriDataGridView(dgvHoaDon);
            dgvHoaDon.SelectionChanged += DgvHoaDon_SelectionChanged;
            dgvHoaDon.RowPrePaint += DgvHoaDon_RowPrePaint;
            grpDS.Controls.Add(dgvHoaDon);

            GroupBox grpCT = new GroupBox
            {
                Text = "Chi tiết linh kiện trong đơn đang chọn",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 340),
                Size = new Size(1122, 246),
                BackColor = Color.White
            };

            lblThongTinDonChon = new Label
            {
                Text = "Chọn một đơn hàng ở bảng trên để xem chi tiết linh kiện và tồn kho...",
                Location = new Point(14, 24),
                AutoSize = true,
                ForeColor = GiaoDienHelper.MauChinh,
                Font = GiaoDienHelper.FontDam
            };

            Button btnXemDS = new Button { Text = "In danh sách đơn", Location = new Point(948, 18), Size = new Size(160, 32) };
            GiaoDienHelper.TrangTriNut(btnXemDS, Color.FromArgb(15, 23, 42));
            btnXemDS.Click += (s, e) => _xml.TimKiemXSLT(txtTimHoaDon.Text.Trim(), "HoaDon.xml", "XSLTHoaDon.xslt");

            dgvChiTietHD = new DataGridView { Location = new Point(12, 56), Size = new Size(1096, 178) };
            GiaoDienHelper.TrangTriDataGridView(dgvChiTietHD);

            grpCT.Controls.AddRange(new Control[] { lblThongTinDonChon, btnXemDS, dgvChiTietHD });

            tab.Controls.AddRange(new Control[] { pnlLoc, grpDS, grpCT });
        }

        private void XayDungTabBanTaiQuay(TabPage tab)
        {
            GroupBox grpQuay = new GroupBox
            {
                Text = "Lập hóa đơn bán trực tiếp tại cửa hàng",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(14, 14),
                Size = new Size(1118, 565),
                BackColor = Color.White
            };

            grpQuay.Controls.Add(new Label { Text = "Mã đơn:", Location = new Point(20, 36), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaHDMoi = new TextBox { Location = new Point(110, 32), Size = new Size(120, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grpQuay.Controls.Add(new Label { Text = "Khách hàng:", Location = new Point(255, 36), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboKhachHangQuay = new ComboBox { Location = new Point(358, 32), Size = new Size(355, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grpQuay.Controls.Add(new Label { Text = "Ghi chú:", Location = new Point(735, 36), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtGhiChuQuay = new TextBox { Location = new Point(808, 32), Size = new Size(285, 27), Text = "Mua trực tiếp tại cửa hàng" };

            grpQuay.Controls.Add(new Label { Text = "Linh kiện:", Location = new Point(20, 82), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboLinhKienQuay = new ComboBox { Location = new Point(110, 78), Size = new Size(603, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grpQuay.Controls.Add(new Label { Text = "Số lượng:", Location = new Point(735, 82), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudSLMuaQuay = new NumericUpDown { Location = new Point(820, 78), Size = new Size(95, 27), Minimum = 1, Maximum = 100, Value = 1 };

            Button btnThemMon = new Button { Text = "+ Thêm món", Location = new Point(935, 74), Size = new Size(158, 35) };
            GiaoDienHelper.TrangTriNut(btnThemMon, GiaoDienHelper.MauChinh);
            btnThemMon.Click += BtnThemMonQuay_Click;

            dgvGioQuay = new DataGridView { Location = new Point(20, 126), Size = new Size(1073, 355) };
            GiaoDienHelper.TrangTriDataGridView(dgvGioQuay);

            lblTongTienQuay = new Label
            {
                Text = "Tổng thanh toán: 0 đ",
                Location = new Point(20, 504),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = GiaoDienHelper.MauThanhCong
            };

            Button btnXoaMon = new Button { Text = "Xóa dòng", Location = new Point(620, 498), Size = new Size(130, 42) };
            GiaoDienHelper.TrangTriNut(btnXoaMon, GiaoDienHelper.MauXamDam);
            btnXoaMon.Click += (s, e) =>
            {
                if (dgvGioQuay.CurrentRow != null && dgvGioQuay.CurrentRow.Index >= 0)
                {
                    _dtGioQuay.Rows.RemoveAt(dgvGioQuay.CurrentRow.Index);
                    CapNhatTongQuay();
                }
            };

            Button btnResetQuay = new Button { Text = "Làm mới", Location = new Point(760, 498), Size = new Size(120, 42) };
            GiaoDienHelper.TrangTriNut(btnResetQuay, Color.FromArgb(15, 23, 42));
            btnResetQuay.Click += (s, e) => LamMoiHoaDonQuay();

            Button btnLuuHDQuay = new Button { Text = "Tạo hóa đơn", Location = new Point(890, 498), Size = new Size(203, 42) };
            GiaoDienHelper.TrangTriNut(btnLuuHDQuay, GiaoDienHelper.MauThanhCong);
            btnLuuHDQuay.Click += BtnLuuHDQuay_Click;

            grpQuay.Controls.AddRange(new Control[]
            {
                txtMaHDMoi, cboKhachHangQuay, txtGhiChuQuay, cboLinhKienQuay, nudSLMuaQuay,
                btnThemMon, dgvGioQuay, lblTongTienQuay, btnXoaMon, btnResetQuay, btnLuuHDQuay
            });

            tab.Controls.Add(grpQuay);
        }

        private void TaiDanhSachHoaDon()
        {
            DataTable dtHD = _xml.loadDataGridView("HoaDon.xml");
            string loc = cboLocTrangThai.SelectedIndex <= 0 ? "" : cboLocTrangThai.Text;

            DataTable bang = new DataTable();
            bang.Columns.Add("MaHD");
            bang.Columns.Add("MaKH");
            bang.Columns.Add("TenKhachHang");
            bang.Columns.Add("SDTKhach");
            bang.Columns.Add("NhanVienDuyet");
            bang.Columns.Add("NgayLap");
            bang.Columns.Add("TrangThai");
            bang.Columns.Add("TongTien", typeof(decimal));
            bang.Columns.Add("GhiChu");

            for (int i = dtHD.Rows.Count - 1; i >= 0; i--)
            {
                DataRow r = dtHD.Rows[i];
                string tt = r["TrangThai"]?.ToString().Trim() ?? "";
                if (!string.IsNullOrEmpty(loc) && tt != loc) continue;

                string mkh = r["MaKH"]?.ToString().Trim() ?? "";
                string mnv = r["MaNV"]?.ToString().Trim() ?? "";
                string tenKH = _xml.LayGiaTri("KhachHang.xml", "MaKH", mkh, "HoTen");
                string sdtKH = _xml.LayGiaTri("KhachHang.xml", "MaKH", mkh, "SDT");
                string nvHienThi = string.IsNullOrEmpty(mnv)
                    ? "Chờ xác nhận"
                    : $"{_xml.LayGiaTri("NhanVien.xml", "MaNV", mnv, "HoTen")} ({mnv})";
                decimal tien = decimal.TryParse(r["TongTien"]?.ToString(), out decimal t) ? t : 0;

                bang.Rows.Add(r["MaHD"], mkh, tenKH, sdtKH, nvHienThi, r["NgayLap"], tt, tien, r["GhiChu"]);
            }

            dgvHoaDon.DataSource = bang;
            if (dgvHoaDon.Columns.Contains("MaHD")) { dgvHoaDon.Columns["MaHD"].HeaderText = "Mã Đơn"; dgvHoaDon.Columns["MaHD"].FillWeight = 62; }
            if (dgvHoaDon.Columns.Contains("MaKH")) { dgvHoaDon.Columns["MaKH"].HeaderText = "Mã KH"; dgvHoaDon.Columns["MaKH"].FillWeight = 60; }
            if (dgvHoaDon.Columns.Contains("TenKhachHang")) { dgvHoaDon.Columns["TenKhachHang"].HeaderText = "Khách Hàng"; dgvHoaDon.Columns["TenKhachHang"].FillWeight = 130; }
            if (dgvHoaDon.Columns.Contains("SDTKhach")) { dgvHoaDon.Columns["SDTKhach"].HeaderText = "Điện Thoại"; dgvHoaDon.Columns["SDTKhach"].FillWeight = 92; }
            if (dgvHoaDon.Columns.Contains("NhanVienDuyet")) { dgvHoaDon.Columns["NhanVienDuyet"].HeaderText = "Nhân Viên Xử Lý"; dgvHoaDon.Columns["NhanVienDuyet"].FillWeight = 140; }
            if (dgvHoaDon.Columns.Contains("NgayLap")) { dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày Lập"; dgvHoaDon.Columns["NgayLap"].FillWeight = 115; }
            if (dgvHoaDon.Columns.Contains("TrangThai")) { dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng Thái"; dgvHoaDon.Columns["TrangThai"].FillWeight = 95; }
            if (dgvHoaDon.Columns.Contains("TongTien")) { dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng Tiền"; dgvHoaDon.Columns["TongTien"].FillWeight = 100; }
            if (dgvHoaDon.Columns.Contains("GhiChu")) { dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi Chú"; dgvHoaDon.Columns["GhiChu"].FillWeight = 150; }
            GiaoDienHelper.DinhDangCotTienTe(dgvHoaDon, "TongTien");

            if (txtTimHoaDon != null && !string.IsNullOrEmpty(txtTimHoaDon.Text))
                GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvHoaDon, txtTimHoaDon.Text);
        }

        private void DgvHoaDon_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHoaDon.Rows.Count) return;
            string tt = dgvHoaDon.Rows[e.RowIndex].Cells["TrangThai"]?.Value?.ToString() ?? "";
            if (tt == "Chờ xác nhận")
                dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(180, 83, 9);
            else if (tt == "Đã hủy")
                dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
        }

        private string LayMaHDDangChon()
        {
            if (dgvHoaDon.CurrentRow == null) return "";
            return dgvHoaDon.CurrentRow.Cells["MaHD"]?.Value?.ToString() ?? "";
        }

        private void DgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            string maHD = LayMaHDDangChon();
            if (string.IsNullOrEmpty(maHD))
            {
                dgvChiTietHD.DataSource = null;
                return;
            }

            string tt = dgvHoaDon.CurrentRow.Cells["TrangThai"]?.Value?.ToString() ?? "";
            string tenKH = dgvHoaDon.CurrentRow.Cells["TenKhachHang"]?.Value?.ToString() ?? "";
            lblThongTinDonChon.Text = $"Đang xem đơn {maHD} của khách {tenKH} — Trạng thái: {tt}";

            DataTable dtCT = _xml.TimKiemXPath("CTHoaDon.xml", $"/NewDataSet/CTHoaDon[MaHD='{maHD}']");
            DataTable hienThi = new DataTable();
            hienThi.Columns.Add("Mã LK");
            hienThi.Columns.Add("Tên Linh Kiện");
            hienThi.Columns.Add("SL Mua", typeof(int));
            hienThi.Columns.Add("Tồn Kho", typeof(int));
            hienThi.Columns.Add("Đơn Giá", typeof(decimal));
            hienThi.Columns.Add("Thành Tiền", typeof(decimal));
            hienThi.Columns.Add("Mã Bảo Hành");

            foreach (DataRow r in dtCT.Rows)
            {
                string mlk = r["MaLK"].ToString().Trim();
                string tenLK = _xml.LayGiaTri("LinhKien.xml", "MaLK", mlk, "TenLK");
                int ton = int.TryParse(_xml.LayGiaTri("LinhKien.xml", "MaLK", mlk, "SoLuongTon"), out int t) ? t : 0;
                int sl = int.TryParse(r["SLMua"]?.ToString(), out int s2) ? s2 : 1;
                decimal dg = decimal.TryParse(r["DonGia"]?.ToString(), out decimal d1) ? d1 : 0;
                decimal thanhtien = decimal.TryParse(r["ThanhTien"]?.ToString(), out decimal d2) ? d2 : 0;
                string sn = string.IsNullOrWhiteSpace(r["SerialBaoHanh"]?.ToString())
                    ? "Chờ xác nhận đơn"
                    : r["SerialBaoHanh"].ToString();
                hienThi.Rows.Add(mlk, tenLK, sl, ton, dg, thanhtien, sn);
            }

            dgvChiTietHD.DataSource = hienThi;
            GiaoDienHelper.DinhDangCotTienTe(dgvChiTietHD, "Đơn Giá", "Thành Tiền");
        }

        private void BtnXacNhanDon_Click(object sender, EventArgs e)
        {
            string maHD = LayMaHDDangChon();
            if (string.IsNullOrEmpty(maHD)) return;

            string trangThai = _xml.LayGiaTri("HoaDon.xml", "MaHD", maHD, "TrangThai");
            if (trangThai != "Chờ xác nhận")
            {
                MessageBox.Show($"Đơn {maHD} đang ở trạng thái '{trangThai}', không cần xác nhận lại!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtCT = _xml.TimKiemXPath("CTHoaDon.xml", $"/NewDataSet/CTHoaDon[MaHD='{maHD}']");
            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");

            foreach (DataRow ct in dtCT.Rows)
            {
                string maLK = ct["MaLK"].ToString().Trim();
                int slMua = Convert.ToInt32(ct["SLMua"]);
                int ton = int.TryParse(_xml.LayGiaTri("LinhKien.xml", "MaLK", maLK, "SoLuongTon"), out int v) ? v : 0;
                if (slMua > ton)
                {
                    string tenLK = _xml.LayGiaTri("LinhKien.xml", "MaLK", maLK, "TenLK");
                    MessageBox.Show($"Không đủ tồn kho cho [{maLK}] {tenLK}!\nKhách đặt: {slMua} — Kho còn: {ton}.\nVui lòng nhập thêm hàng trước khi xác nhận đơn!",
                        "Thiếu hàng trong kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            int demSerial = 1;
            foreach (DataRow ct in dtCT.Rows)
            {
                string maLK = ct["MaLK"].ToString().Trim();
                int slMua = Convert.ToInt32(ct["SLMua"]);

                foreach (DataRow lk in dtLK.Rows)
                {
                    if (lk["MaLK"].ToString().Trim() == maLK)
                    {
                        int tonMoi = Convert.ToInt32(lk["SoLuongTon"]) - slMua;
                        lk["SoLuongTon"] = tonMoi;
                        _xml.SuaBanGhi("LinhKien.xml", $"LinhKien[MaLK='{maLK}']", "LinhKien", new Dictionary<string, string>
                        {
                            ["MaLK"] = maLK,
                            ["TenLK"] = lk["TenLK"].ToString(),
                            ["MaLoai"] = lk["MaLoai"].ToString(),
                            ["HangSX"] = lk["HangSX"].ToString(),
                            ["ThongSo"] = lk["ThongSo"].ToString(),
                            ["BaoHanh"] = lk["BaoHanh"].ToString(),
                            ["SoLuongTon"] = tonMoi.ToString(),
                            ["DonGia"] = Convert.ToDecimal(lk["DonGia"]).ToString("0")
                        });
                        break;
                    }
                }

                string serial = $"SN-{maLK}-{DateTime.Now:yyMMdd}{demSerial:D2}";
                demSerial++;
                _xml.SuaBanGhi("CTHoaDon.xml", $"CTHoaDon[MaHD='{maHD}' and MaLK='{maLK}']", "CTHoaDon", new Dictionary<string, string>
                {
                    ["MaHD"] = maHD,
                    ["MaLK"] = maLK,
                    ["SLMua"] = slMua.ToString(),
                    ["DonGia"] = Convert.ToDecimal(ct["DonGia"]).ToString("0"),
                    ["ThanhTien"] = Convert.ToDecimal(ct["ThanhTien"]).ToString("0"),
                    ["SerialBaoHanh"] = serial
                });
            }

            string maNVDuyet = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;
            CapNhatTrangThaiHoaDon(maHD, "Đã xác nhận", maNVDuyet);

            _xml.ThuDongBoNgamVeSQL();
            NapDanhMucQuay();
            TaiDanhSachHoaDon();

            MessageBox.Show($"Đã xác nhận thành công đơn hàng {maHD}!\n" +
                            $"- Nhân viên xử lý: {PhienDangNhap.HoTen}\n" +
                            "- Đã cập nhật trừ tồn kho và cấp mã bảo hành chính hãng.",
                            "Xác nhận thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHoanThanh_Click(object sender, EventArgs e)
        {
            string maHD = LayMaHDDangChon();
            if (string.IsNullOrEmpty(maHD)) return;

            string tt = _xml.LayGiaTri("HoaDon.xml", "MaHD", maHD, "TrangThai");
            if (tt != "Đã xác nhận")
            {
                MessageBox.Show("Vui lòng bấm 'Xác nhận đơn' trước khi đánh dấu Hoàn thành!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = _xml.LayGiaTri("HoaDon.xml", "MaHD", maHD, "MaNV");
            if (string.IsNullOrEmpty(maNV)) maNV = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;

            CapNhatTrangThaiHoaDon(maHD, "Hoàn thành", maNV);
            _xml.ThuDongBoNgamVeSQL();
            TaiDanhSachHoaDon();
            MessageBox.Show($"Đơn hàng {maHD} đã hoàn thành!");
        }

        private void BtnHuyDon_Click(object sender, EventArgs e)
        {
            string maHD = LayMaHDDangChon();
            if (string.IsNullOrEmpty(maHD)) return;

            string ttCu = _xml.LayGiaTri("HoaDon.xml", "MaHD", maHD, "TrangThai");
            if (ttCu == "Đã hủy") return;

            if (MessageBox.Show($"Bạn có chắc chắn muốn hủy đơn {maHD} không?", "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (ttCu == "Đã xác nhận" || ttCu == "Hoàn thành")
            {
                DataTable dtCT = _xml.TimKiemXPath("CTHoaDon.xml", $"/NewDataSet/CTHoaDon[MaHD='{maHD}']");
                DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
                foreach (DataRow ct in dtCT.Rows)
                {
                    string maLK = ct["MaLK"].ToString().Trim();
                    int slMua = Convert.ToInt32(ct["SLMua"]);
                    foreach (DataRow lk in dtLK.Rows)
                    {
                        if (lk["MaLK"].ToString().Trim() == maLK)
                        {
                            int tonHoan = Convert.ToInt32(lk["SoLuongTon"]) + slMua;
                            _xml.SuaBanGhi("LinhKien.xml", $"LinhKien[MaLK='{maLK}']", "LinhKien", new Dictionary<string, string>
                            {
                                ["MaLK"] = maLK,
                                ["TenLK"] = lk["TenLK"].ToString(),
                                ["MaLoai"] = lk["MaLoai"].ToString(),
                                ["HangSX"] = lk["HangSX"].ToString(),
                                ["ThongSo"] = lk["ThongSo"].ToString(),
                                ["BaoHanh"] = lk["BaoHanh"].ToString(),
                                ["SoLuongTon"] = tonHoan.ToString(),
                                ["DonGia"] = Convert.ToDecimal(lk["DonGia"]).ToString("0")
                            });
                            break;
                        }
                    }
                }
            }

            string maNV = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;
            CapNhatTrangThaiHoaDon(maHD, "Đã hủy", maNV);
            _xml.ThuDongBoNgamVeSQL();
            NapDanhMucQuay();
            TaiDanhSachHoaDon();
            MessageBox.Show($"Đã hủy đơn {maHD} và cập nhật lại kho hàng!");
        }

        private void CapNhatTrangThaiHoaDon(string maHD, string trangThaiMoi, string maNV)
        {
            DataTable dtHD = _xml.loadDataGridView("HoaDon.xml");
            foreach (DataRow r in dtHD.Rows)
            {
                if (r["MaHD"].ToString().Trim() == maHD)
                {
                    _xml.SuaBanGhi("HoaDon.xml", $"HoaDon[MaHD='{maHD}']", "HoaDon", new Dictionary<string, string>
                    {
                        ["MaHD"] = maHD,
                        ["MaKH"] = r["MaKH"].ToString(),
                        ["MaNV"] = maNV,
                        ["NgayLap"] = r["NgayLap"].ToString(),
                        ["TongTien"] = Convert.ToDecimal(r["TongTien"]).ToString("0"),
                        ["TrangThai"] = trangThaiMoi,
                        ["GhiChu"] = r["GhiChu"].ToString()
                    });
                    break;
                }
            }
        }

        private void KhoiTaoGioQuay()
        {
            _dtGioQuay = new DataTable();
            _dtGioQuay.Columns.Add("MaLK");
            _dtGioQuay.Columns.Add("TenLK");
            _dtGioQuay.Columns.Add("SLMua", typeof(int));
            _dtGioQuay.Columns.Add("DonGia", typeof(decimal));
            _dtGioQuay.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioQuay.DataSource = _dtGioQuay;
            dgvGioQuay.Columns["MaLK"].HeaderText = "Mã LK";
            dgvGioQuay.Columns["MaLK"].FillWeight = 60;
            dgvGioQuay.Columns["TenLK"].HeaderText = "Tên Linh Kiện";
            dgvGioQuay.Columns["TenLK"].FillWeight = 220;
            dgvGioQuay.Columns["SLMua"].HeaderText = "SL";
            dgvGioQuay.Columns["SLMua"].FillWeight = 50;
            dgvGioQuay.Columns["DonGia"].HeaderText = "Đơn Giá";
            dgvGioQuay.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            GiaoDienHelper.DinhDangCotTienTe(dgvGioQuay, "DonGia", "ThanhTien");
        }

        private void NapDanhMucQuay()
        {
            DataTable dtKH = _xml.loadDataGridView("KhachHang.xml");
            dtKH.Columns.Add("HienThi", typeof(string));
            foreach (DataRow r in dtKH.Rows)
                r["HienThi"] = $"{r["HoTen"]} - {r["SDT"]} ({r["MaKH"]})";
            cboKhachHangQuay.DataSource = dtKH;
            cboKhachHangQuay.DisplayMember = "HienThi";
            cboKhachHangQuay.ValueMember = "MaKH";

            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            dtLK.Columns.Add("HienThi", typeof(string));
            foreach (DataRow r in dtLK.Rows)
                r["HienThi"] = $"[{r["MaLK"]}] {r["TenLK"]} — {Convert.ToDecimal(r["DonGia"]):N0}đ (Còn: {r["SoLuongTon"]})";
            cboLinhKienQuay.DataSource = dtLK;
            cboLinhKienQuay.DisplayMember = "HienThi";
            cboLinhKienQuay.ValueMember = "MaLK";
        }

        private void LamMoiHoaDonQuay()
        {
            txtMaHDMoi.Text = _xml.TaoMaTuDong("HD", "HoaDon.xml", "MaHD");
            _dtGioQuay.Clear();
            CapNhatTongQuay();
        }

        private void BtnThemMonQuay_Click(object sender, EventArgs e)
        {
            if (!(cboLinhKienQuay.SelectedItem is DataRowView drv)) return;
            string maLK = drv["MaLK"].ToString();
            string tenLK = drv["TenLK"].ToString();
            int ton = Convert.ToInt32(drv["SoLuongTon"]);
            decimal donGia = Convert.ToDecimal(drv["DonGia"]);
            int sl = (int)nudSLMuaQuay.Value;

            if (ton <= 0 || sl > ton)
            {
                MessageBox.Show($"Linh kiện {tenLK} chỉ còn {ton} sản phẩm trong kho!", "Vượt tồn kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataRow r in _dtGioQuay.Rows)
            {
                if (r["MaLK"].ToString() == maLK)
                {
                    int slMoi = Convert.ToInt32(r["SLMua"]) + sl;
                    if (slMoi > ton)
                    {
                        MessageBox.Show("Tổng số lượng chọn vượt quá tồn kho!");
                        return;
                    }
                    r["SLMua"] = slMoi;
                    r["ThanhTien"] = slMoi * donGia;
                    CapNhatTongQuay();
                    return;
                }
            }

            _dtGioQuay.Rows.Add(maLK, tenLK, sl, donGia, sl * donGia);
            CapNhatTongQuay();
        }

        private decimal CapNhatTongQuay()
        {
            decimal tong = 0;
            foreach (DataRow r in _dtGioQuay.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);
            lblTongTienQuay.Text = $"Tổng thanh toán: {tong:N0} đ";
            return tong;
        }

        private void BtnLuuHDQuay_Click(object sender, EventArgs e)
        {
            if (_dtGioQuay.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 linh kiện để tạo hóa đơn!");
                return;
            }

            string maHD = _xml.TaoMaTuDong("HD", "HoaDon.xml", "MaHD");
            string maKH = cboKhachHangQuay.SelectedValue?.ToString() ?? "KH001";
            string maNV = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;
            decimal tongTien = CapNhatTongQuay();

            _xml.ThemBanGhi("HoaDon.xml", "HoaDon", new Dictionary<string, string>
            {
                ["MaHD"] = maHD,
                ["MaKH"] = maKH,
                ["MaNV"] = maNV,
                ["NgayLap"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["TongTien"] = tongTien.ToString("0"),
                ["TrangThai"] = "Hoàn thành",
                ["GhiChu"] = txtGhiChuQuay.Text.Trim()
            });

            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            int idx = 1;
            foreach (DataRow item in _dtGioQuay.Rows)
            {
                string maLK = item["MaLK"].ToString();
                int sl = Convert.ToInt32(item["SLMua"]);
                string serial = $"SN-{maLK}-{DateTime.Now:yyMMdd}{idx:D2}";
                idx++;

                _xml.ThemBanGhi("CTHoaDon.xml", "CTHoaDon", new Dictionary<string, string>
                {
                    ["MaHD"] = maHD,
                    ["MaLK"] = maLK,
                    ["SLMua"] = sl.ToString(),
                    ["DonGia"] = Convert.ToDecimal(item["DonGia"]).ToString("0"),
                    ["ThanhTien"] = Convert.ToDecimal(item["ThanhTien"]).ToString("0"),
                    ["SerialBaoHanh"] = serial
                });

                foreach (DataRow lk in dtLK.Rows)
                {
                    if (lk["MaLK"].ToString().Trim() == maLK)
                    {
                        int tonMoi = Convert.ToInt32(lk["SoLuongTon"]) - sl;
                        _xml.SuaBanGhi("LinhKien.xml", $"LinhKien[MaLK='{maLK}']", "LinhKien", new Dictionary<string, string>
                        {
                            ["MaLK"] = maLK,
                            ["TenLK"] = lk["TenLK"].ToString(),
                            ["MaLoai"] = lk["MaLoai"].ToString(),
                            ["HangSX"] = lk["HangSX"].ToString(),
                            ["ThongSo"] = lk["ThongSo"].ToString(),
                            ["BaoHanh"] = lk["BaoHanh"].ToString(),
                            ["SoLuongTon"] = tonMoi.ToString(),
                            ["DonGia"] = Convert.ToDecimal(lk["DonGia"]).ToString("0")
                        });
                        break;
                    }
                }
            }

            _xml.ThuDongBoNgamVeSQL();
            NapDanhMucQuay();
            TaiDanhSachHoaDon();
            LamMoiHoaDonQuay();

            if (MessageBox.Show($"Đã tạo hóa đơn {maHD} thành công!\nBạn có muốn mở trang in hóa đơn ngay không?",
                "Tạo hóa đơn thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                _xml.XuatHoaDonChiTietXSLT(maHD);
            }
        }
    }
}
