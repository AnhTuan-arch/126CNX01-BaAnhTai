using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmMain : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private Label lblKpiLinhKien, lblKpiDonCho, lblKpiDoanhThu, lblKpiNhapKho;
        private TextBox txtTimDonNhanh;
        private DataGridView dgvDonChoNhanh;

        public frmMain()
        {
            InitializeComponent();
            CapNhatThongKeTongQuan();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Trang Quản Lý Cửa Hàng");
            this.Size = new Size(1240, 760);

            // 1. Thanh Menu phía trên (ẩn hoàn toàn các mục Nhân viên không có quyền)
            MenuStrip menu = new MenuStrip
            {
                BackColor = Color.White,
                Font = GiaoDienHelper.FontDam,
                Padding = new Padding(8, 4, 0, 4)
            };

            ToolStripMenuItem mHeThong = new ToolStripMenuItem("Hệ thống");
            mHeThong.DropDownItems.Add(new ToolStripMenuItem("Mở trang Khách đặt hàng & Build PC", null,
                (s, e) => MoForm(new frmKhachHangDatHang(cheDoXemThuTuAdmin: true))));
            mHeThong.DropDownItems.Add(new ToolStripSeparator());
            mHeThong.DropDownItems.Add(new ToolStripMenuItem("Đăng xuất", null, (s, e) => this.Close()));
            mHeThong.DropDownItems.Add(new ToolStripMenuItem("Thoát", null, (s, e) => Application.Exit()));

            ToolStripMenuItem mDanhMuc = new ToolStripMenuItem("Quản lý danh mục");
            mDanhMuc.DropDownItems.Add(new ToolStripMenuItem("Linh kiện máy tính", null, (s, e) => MoForm(new frmQuanLyLinhKien())));
            mDanhMuc.DropDownItems.Add(new ToolStripMenuItem("Nhà cung cấp", null, (s, e) => MoForm(new frmQuanLyNhaCungCap())));
            mDanhMuc.DropDownItems.Add(new ToolStripMenuItem("Khách hàng", null, (s, e) => MoForm(new frmQuanLyKhachHang())));
            if (PhienDangNhap.LaAdmin)
            {
                mDanhMuc.DropDownItems.Add(new ToolStripMenuItem("Nhân viên", null, (s, e) => MoForm(new frmQuanLyNhanVien())));
                mDanhMuc.DropDownItems.Add(new ToolStripMenuItem("Tài khoản", null, (s, e) => MoForm(new frmQuanLyTaiKhoan())));
            }

            ToolStripMenuItem mNghiepVu = new ToolStripMenuItem("Nhập kho & Bán hàng");
            mNghiepVu.DropDownItems.Add(new ToolStripMenuItem("Nhập kho từ Nhà cung cấp", null, (s, e) => MoForm(new frmQuanLyPhieuNhap())));
            mNghiepVu.DropDownItems.Add(new ToolStripMenuItem("Đơn hàng & Bán tại quầy", null, (s, e) => MoForm(new frmQuanLyHoaDon())));

            ToolStripMenuItem mBaoCao = new ToolStripMenuItem("Tra cứu & Thống kê", null, (s, e) => MoForm(new frmTimKiemXSLT()));

            ToolStripMenuItem mGioiThieu = new ToolStripMenuItem("Giới thiệu", null, (s, e) =>
            {
                MessageBox.Show(
                    "PHẦN MỀM QUẢN LÝ BÁN LINH KIỆN MÁY TÍNH BA ANH TÀI\n\n" +
                    "Nhóm thực hiện:\n" +
                    "  1. Nguyễn Nhuận Trị\n" +
                    "  2. Phan Minh Anh Tuấn\n" +
                    "  3. Nguyễn Tiến Hoàng\n\n" +
                    "Địa chỉ: 48 Cao Thắng, Hải Châu, Đà Nẵng | Điện thoại: 0853 094 839",
                    "Giới thiệu cửa hàng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            menu.Items.AddRange(new ToolStripItem[] { mHeThong, mDanhMuc, mNghiepVu, mBaoCao, mGioiThieu });

            // 2. Banner thông tin phiên đăng nhập
            Panel pnlTopBanner = GiaoDienHelper.TaoHeaderBanner(
                "PHẦN MỀM QUẢN LÝ BÁN LINH KIỆN PC — BA ANH TÀI",
                $"Người dùng: {PhienDangNhap.HoTen} ({PhienDangNhap.TenDangNhap}) · Quyền hạn: {PhienDangNhap.TenQuyen}");

            // 3. Thanh công cụ ngang (Chỉ hiện đúng các nút tài khoản có quyền dùng)
            FlowLayoutPanel pnlToolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10),
                WrapContents = false
            };

            pnlToolbar.Controls.Add(TaoNutToolbar("Linh Kiện", GiaoDienHelper.MauChinh, (s, e) => MoForm(new frmQuanLyLinhKien())));
            pnlToolbar.Controls.Add(TaoNutToolbar("Nhà Cung Cấp", Color.FromArgb(13, 148, 136), (s, e) => MoForm(new frmQuanLyNhaCungCap())));
            pnlToolbar.Controls.Add(TaoNutToolbar("Nhập Kho", Color.FromArgb(5, 150, 105), (s, e) => MoForm(new frmQuanLyPhieuNhap())));
            pnlToolbar.Controls.Add(TaoNutToolbar("Đơn Hàng", Color.FromArgb(217, 119, 6), (s, e) => MoForm(new frmQuanLyHoaDon())));
            pnlToolbar.Controls.Add(TaoNutToolbar("Khách Hàng", Color.FromArgb(37, 99, 235), (s, e) => MoForm(new frmQuanLyKhachHang())));

            if (PhienDangNhap.LaAdmin)
            {
                pnlToolbar.Controls.Add(TaoNutToolbar("Nhân Viên", Color.FromArgb(79, 70, 229), (s, e) => MoForm(new frmQuanLyNhanVien())));
                pnlToolbar.Controls.Add(TaoNutToolbar("Tài Khoản", Color.FromArgb(109, 40, 217), (s, e) => MoForm(new frmQuanLyTaiKhoan())));
            }

            pnlToolbar.Controls.Add(TaoNutToolbar("Tra Cứu & Thống Kê", Color.FromArgb(194, 65, 12), (s, e) => MoForm(new frmTimKiemXSLT()), 155));
            pnlToolbar.Controls.Add(TaoNutToolbar("Đăng Xuất", GiaoDienHelper.MauNguyHiem, (s, e) => this.Close(), 110));

            // 4. Vùng tổng quan cửa hàng
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18)
            };

            lblKpiLinhKien = TaoTheKPI(pnlBody, "KHO LINH KIỆN", "0 mã", Color.FromArgb(2, 132, 199), 18);
            lblKpiDonCho = TaoTheKPI(pnlBody, "ĐƠN CHỜ XÁC NHẬN", "0 đơn", Color.FromArgb(217, 119, 6), 312);
            lblKpiDoanhThu = TaoTheKPI(pnlBody, "DOANH THU BÁN HÀNG", "0 đ", Color.FromArgb(5, 150, 105), 606);
            lblKpiNhapKho = TaoTheKPI(pnlBody, "TỔNG TIỀN NHẬP KHO", "0 đ", Color.FromArgb(109, 40, 217), 900);

            GroupBox grpDonCho = new GroupBox
            {
                Text = "Danh sách đơn đặt hàng & hóa đơn gần nhất",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(18, 126),
                Size = new Size(1185, 345),
                BackColor = Color.White
            };

            grpDonCho.Controls.Add(new Label
            {
                Text = "Tìm đơn hàng:",
                Location = new Point(18, 32),
                AutoSize = true,
                Font = GiaoDienHelper.FontDam
            });

            txtTimDonNhanh = new TextBox
            {
                Location = new Point(125, 28),
                Size = new Size(310, 28)
            };
            txtTimDonNhanh.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDonChoNhanh, txtTimDonNhanh.Text);

            Button btnLamMoiDashboard = new Button
            {
                Text = "Làm mới",
                Location = new Point(450, 25),
                Size = new Size(115, 35)
            };
            GiaoDienHelper.TrangTriNut(btnLamMoiDashboard, GiaoDienHelper.MauXamDam);
            btnLamMoiDashboard.Click += (s, e) => CapNhatThongKeTongQuan();

            Button btnMoCongKhach = new Button
            {
                Text = "Đặt hàng thử",
                Location = new Point(825, 25),
                Size = new Size(160, 35)
            };
            GiaoDienHelper.TrangTriNut(btnMoCongKhach, GiaoDienHelper.MauChinh);
            btnMoCongKhach.Click += (s, e) => MoForm(new frmKhachHangDatHang(cheDoXemThuTuAdmin: true));

            Button btnMoDuyetNgay = new Button
            {
                Text = "Xử lý đơn hàng",
                Location = new Point(995, 25),
                Size = new Size(170, 35)
            };
            GiaoDienHelper.TrangTriNut(btnMoDuyetNgay, GiaoDienHelper.MauCanhBao);
            btnMoDuyetNgay.Click += (s, e) => MoForm(new frmQuanLyHoaDon());

            dgvDonChoNhanh = new DataGridView
            {
                Location = new Point(18, 70),
                Size = new Size(1148, 258)
            };
            GiaoDienHelper.TrangTriDataGridView(dgvDonChoNhanh);
            dgvDonChoNhanh.CellDoubleClick += (s, e) => MoForm(new frmQuanLyHoaDon());

            grpDonCho.Controls.AddRange(new Control[] { txtTimDonNhanh, btnLamMoiDashboard, btnMoCongKhach, btnMoDuyetNgay, dgvDonChoNhanh });

            Panel pnlFooter = new Panel
            {
                Location = new Point(18, 482),
                Size = new Size(1185, 62),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblFoot = new Label
            {
                Text = "CỬA HÀNG LINH KIỆN MÁY TÍNH BA ANH TÀI  |  48 Cao Thắng, Hải Châu, Đà Nẵng  |  Hotline/Zalo: 0853 094 839\n" +
                       "Sáng lập & Thực hiện: Nguyễn Nhuận Trị · Phan Minh Anh Tuấn · Nguyễn Tiến Hoàng",
                Font = GiaoDienHelper.FontDam,
                ForeColor = GiaoDienHelper.MauXamDam,
                AutoSize = true,
                UseMnemonic = false,
                Location = new Point(16, 11)
            };
            pnlFooter.Controls.Add(lblFoot);

            pnlBody.Controls.Add(grpDonCho);
            pnlBody.Controls.Add(pnlFooter);

            this.Controls.Add(pnlBody);
            this.Controls.Add(pnlToolbar);
            this.Controls.Add(pnlTopBanner);
            this.Controls.Add(menu);
            this.MainMenuStrip = menu;
        }

        private Button TaoNutToolbar(string text, Color mau, EventHandler suKien, int width = 122)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(width, 42),
                Margin = new Padding(0, 0, 8, 0)
            };
            GiaoDienHelper.TrangTriNut(btn, mau);
            btn.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btn.Click += suKien;
            return btn;
        }

        private Label TaoTheKPI(Panel cha, string tieuDe, string giaTriMacDinh, Color mauVien, int x)
        {
            Panel the = new Panel
            {
                Location = new Point(x, 16),
                Size = new Size(282, 95),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel vachMau = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = mauVien
            };

            Label lblTitle = new Label
            {
                Text = tieuDe,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                ForeColor = GiaoDienHelper.MauXamDam,
                Location = new Point(18, 14),
                AutoSize = true
            };

            Label lblVal = new Label
            {
                Text = giaTriMacDinh,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = mauVien,
                Location = new Point(18, 44),
                AutoSize = true
            };

            the.Controls.Add(lblVal);
            the.Controls.Add(lblTitle);
            the.Controls.Add(vachMau);
            cha.Controls.Add(the);
            return lblVal;
        }

        private void MoForm(Form frmCon)
        {
            using (frmCon)
            {
                frmCon.ShowDialog(this);
            }
            CapNhatThongKeTongQuan();
        }

        private void CapNhatThongKeTongQuan()
        {
            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            DataTable dtHD = _xml.loadDataGridView("HoaDon.xml");
            DataTable dtPN = _xml.loadDataGridView("PhieuNhap.xml");

            int tongTon = 0, sapHet = 0;
            foreach (DataRow r in dtLK.Rows)
            {
                int sl = int.TryParse(r["SoLuongTon"]?.ToString(), out int v) ? v : 0;
                tongTon += sl;
                if (sl <= 5) sapHet++;
            }

            int donCho = 0;
            decimal doanhThu = 0;
            foreach (DataRow r in dtHD.Rows)
            {
                string tt = r["TrangThai"]?.ToString().Trim() ?? "";
                decimal tien = decimal.TryParse(r["TongTien"]?.ToString(), out decimal t) ? t : 0;
                if (tt == "Chờ xác nhận") donCho++;
                else if (tt != "Đã hủy") doanhThu += tien;
            }

            decimal tongNhap = 0;
            foreach (DataRow r in dtPN.Rows)
            {
                if (decimal.TryParse(r["TongTienNhap"]?.ToString(), out decimal tn))
                    tongNhap += tn;
            }

            lblKpiLinhKien.Text = $"{dtLK.Rows.Count} mã ({tongTon} tồn · {sapHet} sắp hết)";
            lblKpiDonCho.Text = $"{donCho} đơn chờ duyệt";
            lblKpiDoanhThu.Text = doanhThu.ToString("N0") + " đ";
            lblKpiNhapKho.Text = tongNhap.ToString("N0") + " đ";

            DataTable bangHienThi = new DataTable();
            bangHienThi.Columns.Add("Mã Đơn");
            bangHienThi.Columns.Add("Khách Hàng");
            bangHienThi.Columns.Add("Nhân Viên Xử Lý");
            bangHienThi.Columns.Add("Ngày Đặt");
            bangHienThi.Columns.Add("Trạng Thái");
            bangHienThi.Columns.Add("Tổng Tiền", typeof(decimal));
            bangHienThi.Columns.Add("Ghi Chú");

            for (int i = dtHD.Rows.Count - 1; i >= 0; i--)
            {
                DataRow r = dtHD.Rows[i];
                string maKH = r["MaKH"]?.ToString().Trim() ?? "";
                string maNV = r["MaNV"]?.ToString().Trim() ?? "";
                string tenKH = _xml.LayGiaTri("KhachHang.xml", "MaKH", maKH, "HoTen");
                string tenNV = string.IsNullOrEmpty(maNV) ? "Chờ xác nhận" : $"{_xml.LayGiaTri("NhanVien.xml", "MaNV", maNV, "HoTen")} ({maNV})";
                decimal tien = decimal.TryParse(r["TongTien"]?.ToString(), out decimal t) ? t : 0;
                bangHienThi.Rows.Add(r["MaHD"], $"{tenKH} ({maKH})", tenNV, r["NgayLap"], r["TrangThai"], tien, r["GhiChu"]);
            }

            dgvDonChoNhanh.DataSource = bangHienThi;
            GiaoDienHelper.DinhDangCotTienTe(dgvDonChoNhanh, "Tổng Tiền");
            if (txtTimDonNhanh != null && !string.IsNullOrEmpty(txtTimDonNhanh.Text))
                GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDonChoNhanh, txtTimDonNhanh.Text);
        }
    }
}
