using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmKhachHangDatHang : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private readonly bool _cheDoXemThu;
        private string _maKHDangDung;

        private TabControl _tabs;

        // Tab 1: Mua linh kiện & Giỏ hàng
        private ComboBox cboLocLoaiSP, cboChonKhachMoPhong;
        private TextBox txtTimSP, txtGhiChuDatHang;
        private NumericUpDown nudSLDat;
        private DataGridView dgvSanPham, dgvGioHang;
        private Label lblTongGioHang, lblSoMonGio;
        private DataTable _dtGioHang;

        // Tab 2: Tự lắp cấu hình PC (Lọc tương thích tự động theo thời gian thực)
        private DataTable _dtKhoLinhKienGoc;
        private bool _dangCapNhatKheBuild;
        private readonly string[] _thuTu8Khe = { "CPU", "MAIN", "RAM", "VGA", "SSD", "PSU", "CASE", "COOLER" };
        private readonly Dictionary<string, string> _tenHienThiKhe = new Dictionary<string, string>
        {
            ["CPU"] = "Vi xử lý (CPU)",
            ["MAIN"] = "Bo mạch chủ",
            ["RAM"] = "Bộ nhớ RAM",
            ["VGA"] = "Card đồ họa",
            ["SSD"] = "Ổ cứng SSD",
            ["PSU"] = "Nguồn máy tính",
            ["CASE"] = "Vỏ thùng máy",
            ["COOLER"] = "Tản nhiệt CPU"
        };
        private readonly Dictionary<string, ComboBox> _cboBuildSlots = new Dictionary<string, ComboBox>();
        private ListBox lstKetQuaTuongThich;
        private Label lblTongTienBuild;

        // Tab 3: Đơn hàng & Bảo hành
        private TextBox txtTimDonCuaToi;
        private DataGridView dgvDonCuaToi, dgvChiTietDonCuaToi;

        public frmKhachHangDatHang(bool cheDoXemThuTuAdmin)
        {
            _cheDoXemThu = cheDoXemThuTuAdmin;
            _maKHDangDung = string.IsNullOrEmpty(PhienDangNhap.MaKH) ? "KH001" : PhienDangNhap.MaKH;

            InitializeComponent();
            KhoiTaoGioHang();
            TaiDanhSachSanPham();
            KhoiTaoDuLieuBuildPC();
            TaiDonHangCuaToi();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Mua Sắm & Tự Lắp Cấu Hình PC");
            this.Size = new Size(1240, 765);

            string moTaKhach = _cheDoXemThu
                ? $"Đang đặt hàng thử từ quyền {PhienDangNhap.TenQuyen} · Hotline / Zalo hỗ trợ: 0853 094 839"
                : $"Khách hàng: {PhienDangNhap.HoTen} (Mã: {_maKHDangDung}) · Hotline / Zalo hỗ trợ: 0853 094 839";

            Panel banner = GiaoDienHelper.TaoHeaderBanner(
                "CỬA HÀNG LINH KIỆN MÁY TÍNH BA ANH TÀI",
                moTaKhach);

            Button btnDangXuat = new Button
            {
                Text = _cheDoXemThu ? "Quay lại" : "Đăng xuất",
                Location = new Point(1085, 13),
                Size = new Size(118, 36)
            };
            GiaoDienHelper.TrangTriNut(btnDangXuat, GiaoDienHelper.MauNguyHiem);
            btnDangXuat.Click += (s, e) => this.Close();
            banner.Controls.Add(btnDangXuat);
            this.Controls.Add(banner);

            _tabs = new TabControl
            {
                Location = new Point(14, 70),
                Size = new Size(1196, 645),
                Font = GiaoDienHelper.FontDam
            };

            TabPage tabMua = new TabPage("1. Mua linh kiện") { BackColor = GiaoDienHelper.MauNenForm };
            TabPage tabBuild = new TabPage("2. Tự lắp cấu hình PC") { BackColor = GiaoDienHelper.MauNenForm };
            TabPage tabDonToi = new TabPage("3. Đơn hàng & Bảo hành") { BackColor = GiaoDienHelper.MauNenForm };

            XayDungTabMuaSam(tabMua);
            XayDungTabBuildPC(tabBuild);
            XayDungTabDonCuaToi(tabDonToi);

            _tabs.TabPages.AddRange(new[] { tabMua, tabBuild, tabDonToi });
            this.Controls.Add(_tabs);
        }

        // ===================== TAB 1: MUA LINH KIỆN & GIỎ HÀNG =====================

        private void XayDungTabMuaSam(TabPage tab)
        {
            GroupBox grpSP = new GroupBox
            {
                Text = "Danh sách linh kiện chính hãng",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 12),
                Size = new Size(735, 590),
                BackColor = Color.White
            };

            grpSP.Controls.Add(new Label { Text = "Nhóm:", Location = new Point(16, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboLocLoaiSP = new ComboBox { Location = new Point(74, 28), Size = new Size(185, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            DataTable dtLoai = _xml.loadDataGridView("LoaiLinhKien.xml");
            DataRow all = dtLoai.NewRow();
            all["MaLoai"] = "ALL";
            all["TenLoai"] = "Tất cả nhóm";
            dtLoai.Rows.InsertAt(all, 0);
            cboLocLoaiSP.DataSource = dtLoai;
            cboLocLoaiSP.DisplayMember = "TenLoai";
            cboLocLoaiSP.ValueMember = "MaLoai";
            cboLocLoaiSP.SelectedIndexChanged += (s, e) => LocSanPham();

            grpSP.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(278, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimSP = new TextBox { Location = new Point(364, 28), Size = new Size(265, 28) };
            txtTimSP.TextChanged += (s, e) => LocSanPham();

            Button btnXoaLoc = new Button { Text = "Xóa lọc", Location = new Point(638, 26), Size = new Size(82, 32) };
            GiaoDienHelper.TrangTriNut(btnXoaLoc, GiaoDienHelper.MauXamDam);
            btnXoaLoc.Click += (s, e) => { cboLocLoaiSP.SelectedIndex = 0; txtTimSP.Text = ""; };

            dgvSanPham = new DataGridView { Location = new Point(16, 68), Size = new Size(704, 456) };
            GiaoDienHelper.TrangTriDataGridView(dgvSanPham);
            dgvSanPham.CellDoubleClick += (s, e) => BtnThemGio_Click(s, e);

            Label lblHuongDanChon = new Label
            {
                Text = "Chọn linh kiện trên bảng rồi bấm thêm (hoặc nhấp đúp chuột vào dòng sản phẩm):",
                Location = new Point(16, 544),
                AutoSize = true,
                ForeColor = GiaoDienHelper.MauXamDam
            };

            grpSP.Controls.Add(new Label { Text = "Số lượng:", Location = new Point(458, 542), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudSLDat = new NumericUpDown { Location = new Point(532, 538), Size = new Size(62, 28), Minimum = 1, Maximum = 50, Value = 1 };

            Button btnThemGio = new Button { Text = "+ Thêm vào giỏ", Location = new Point(602, 533), Size = new Size(118, 38) };
            GiaoDienHelper.TrangTriNut(btnThemGio, GiaoDienHelper.MauChinh);
            btnThemGio.Click += BtnThemGio_Click;

            grpSP.Controls.AddRange(new Control[] { cboLocLoaiSP, txtTimSP, btnXoaLoc, dgvSanPham, lblHuongDanChon, nudSLDat, btnThemGio });

            GroupBox grpGio = new GroupBox
            {
                Text = "Giỏ hàng của bạn",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(758, 12),
                Size = new Size(416, 590),
                BackColor = Color.White
            };

            int yStart = 28;
            if (_cheDoXemThu)
            {
                grpGio.Controls.Add(new Label { Text = "Khách đặt:", Location = new Point(14, yStart + 4), AutoSize = true, Font = GiaoDienHelper.FontDam });
                cboChonKhachMoPhong = new ComboBox { Location = new Point(102, yStart), Size = new Size(298, 27), DropDownStyle = ComboBoxStyle.DropDownList };
                DataTable dtKH = _xml.loadDataGridView("KhachHang.xml");
                cboChonKhachMoPhong.DataSource = dtKH;
                cboChonKhachMoPhong.DisplayMember = "HoTen";
                cboChonKhachMoPhong.ValueMember = "MaKH";
                cboChonKhachMoPhong.SelectedIndexChanged += (s, e) =>
                {
                    _maKHDangDung = cboChonKhachMoPhong.SelectedValue?.ToString() ?? "KH001";
                    TaiDonHangCuaToi();
                };
                grpGio.Controls.Add(cboChonKhachMoPhong);
                yStart += 38;
            }

            dgvGioHang = new DataGridView { Location = new Point(14, yStart), Size = new Size(388, 336 - (yStart - 28)) };
            GiaoDienHelper.TrangTriDataGridView(dgvGioHang);

            lblSoMonGio = new Label
            {
                Text = "Đang có 0 sản phẩm trong giỏ",
                Location = new Point(14, 376),
                AutoSize = true,
                ForeColor = GiaoDienHelper.MauXamDam
            };

            Button btnXoaMonGio = new Button { Text = "Xóa món", Location = new Point(214, 370), Size = new Size(90, 32) };
            GiaoDienHelper.TrangTriNut(btnXoaMonGio, GiaoDienHelper.MauXamDam);
            btnXoaMonGio.Click += (s, e) =>
            {
                if (dgvGioHang.CurrentRow != null && dgvGioHang.CurrentRow.Index >= 0)
                {
                    _dtGioHang.Rows.RemoveAt(dgvGioHang.CurrentRow.Index);
                    CapNhatTongGio();
                }
            };

            Button btnXoaHetGio = new Button { Text = "Làm trống", Location = new Point(312, 370), Size = new Size(90, 32) };
            GiaoDienHelper.TrangTriNut(btnXoaHetGio, Color.FromArgb(15, 23, 42));
            btnXoaHetGio.Click += (s, e) => { _dtGioHang.Clear(); CapNhatTongGio(); };

            grpGio.Controls.Add(new Label { Text = "Ghi chú giao hàng / lắp ráp:", Location = new Point(14, 416), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtGhiChuDatHang = new TextBox { Location = new Point(14, 440), Size = new Size(388, 28), Text = "Nhờ cửa hàng lắp ráp hoàn chỉnh & giao tận nơi" };

            lblTongGioHang = new Label
            {
                Text = "Tổng thanh toán: 0 đ",
                Location = new Point(14, 480),
                AutoSize = true,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = GiaoDienHelper.MauThanhCong
            };

            Label lblChuThichDat = new Label
            {
                Text = "Nhân viên cửa hàng sẽ kiểm tra và xác nhận đơn của bạn ngay sau khi đặt.",
                Location = new Point(14, 511),
                Size = new Size(388, 22),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = GiaoDienHelper.MauXamDam
            };

            Button btnGuiDonDatHang = new Button
            {
                Text = "Đặt hàng ngay",
                Location = new Point(14, 535),
                Size = new Size(388, 42)
            };
            GiaoDienHelper.TrangTriNut(btnGuiDonDatHang, GiaoDienHelper.MauThanhCong);
            btnGuiDonDatHang.Click += BtnGuiDonDatHang_Click;

            grpGio.Controls.AddRange(new Control[]
            {
                dgvGioHang, lblSoMonGio, btnXoaMonGio, btnXoaHetGio, txtGhiChuDatHang, lblTongGioHang, lblChuThichDat, btnGuiDonDatHang
            });

            tab.Controls.Add(grpSP);
            tab.Controls.Add(grpGio);
        }

        // ===================== TAB 2: TỰ LẮP CẤU HÌNH PC (LỌC TƯƠNG THÍCH TỨC THỜI) =====================

        private void XayDungTabBuildPC(TabPage tab)
        {
            GroupBox grpSlots = new GroupBox
            {
                Text = "Chọn linh kiện lắp máy (Hệ thống tự động chỉ hiển thị các món tương thích với nhau)",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 12),
                Size = new Size(715, 590),
                BackColor = Color.White
            };

            int y = 38;
            for (int i = 0; i < _thuTu8Khe.Length; i++)
            {
                string maLoai = _thuTu8Khe[i];
                string nhan = $"{i + 1}. {_tenHienThiKhe[maLoai]}:";

                grpSlots.Controls.Add(new Label { Text = nhan, Location = new Point(18, y + 4), AutoSize = true, Font = GiaoDienHelper.FontDam });
                ComboBox cbo = new ComboBox
                {
                    Location = new Point(185, y),
                    Size = new Size(508, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Tag = maLoai
                };
                cbo.SelectedIndexChanged += CboBuildSlot_SelectedIndexChanged;
                _cboBuildSlots[maLoai] = cbo;
                grpSlots.Controls.Add(cbo);
                y += 56;
            }

            Label lblGhiChuLoc = new Label
            {
                Text = "Mẹo: Khi chọn bất kỳ món nào, các ô còn lại sẽ tự ẩn đi những linh kiện không khớp chân cắm hoặc thiếu nguồn.",
                Location = new Point(18, 494),
                Size = new Size(675, 24),
                ForeColor = GiaoDienHelper.MauXamDam
            };

            Button btnChonLai = new Button { Text = "Chọn lại từ đầu", Location = new Point(18, 528), Size = new Size(165, 42) };
            GiaoDienHelper.TrangTriNut(btnChonLai, GiaoDienHelper.MauXamDam);
            btnChonLai.Click += (s, e) => DatLai8KheBuildPC();

            Button btnDuaVaoGio = new Button { Text = "Thêm cấu hình vào giỏ", Location = new Point(458, 528), Size = new Size(235, 42) };
            GiaoDienHelper.TrangTriNut(btnDuaVaoGio, GiaoDienHelper.MauThanhCong);
            btnDuaVaoGio.Click += BtnDuaBuildVaoGio_Click;

            grpSlots.Controls.AddRange(new Control[] { lblGhiChuLoc, btnChonLai, btnDuaVaoGio });

            GroupBox grpCheck = new GroupBox
            {
                Text = "Tóm tắt cấu hình đã chọn",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(738, 12),
                Size = new Size(436, 590),
                BackColor = Color.White
            };

            lblTongTienBuild = new Label
            {
                Text = "Tạm tính (0/8 món): 0 đ",
                Location = new Point(16, 34),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = GiaoDienHelper.MauChinh
            };

            lstKetQuaTuongThich = new ListBox
            {
                Location = new Point(16, 74),
                Size = new Size(402, 388),
                Font = GiaoDienHelper.FontThuong
            };

            Label lblHuongDanLuu = new Label
            {
                Text = "Lưu cấu hình về máy để gửi bạn bè hoặc mở lại cấu hình đã lưu:",
                Location = new Point(16, 480),
                Size = new Size(402, 36),
                ForeColor = GiaoDienHelper.MauXamDam
            };

            Button btnLuuFile = new Button
            {
                Text = "Lưu cấu hình",
                Location = new Point(16, 528),
                Size = new Size(194, 42)
            };
            GiaoDienHelper.TrangTriNut(btnLuuFile, GiaoDienHelper.MauChinh);
            btnLuuFile.Click += BtnXuatBuildXML_Click;

            Button btnMoFile = new Button
            {
                Text = "Mở cấu hình đã lưu",
                Location = new Point(224, 528),
                Size = new Size(194, 42)
            };
            GiaoDienHelper.TrangTriNut(btnMoFile, Color.FromArgb(109, 40, 217));
            btnMoFile.Click += BtnNhapBuildXML_Click;

            grpCheck.Controls.AddRange(new Control[] { lblTongTienBuild, lstKetQuaTuongThich, lblHuongDanLuu, btnLuuFile, btnMoFile });

            tab.Controls.Add(grpSlots);
            tab.Controls.Add(grpCheck);
        }

        // ===================== TAB 3: ĐƠN HÀNG & BẢO HÀNH =====================

        private void XayDungTabDonCuaToi(TabPage tab)
        {
            GroupBox grpDon = new GroupBox
            {
                Text = "Đơn đặt hàng của tôi",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 12),
                Size = new Size(1162, 290),
                BackColor = Color.White
            };

            grpDon.Controls.Add(new Label { Text = "Tìm đơn hàng:", Location = new Point(14, 30), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimDonCuaToi = new TextBox { Location = new Point(122, 26), Size = new Size(275, 27) };
            txtTimDonCuaToi.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDonCuaToi, txtTimDonCuaToi.Text);

            Button btnLamMoiDon = new Button { Text = "Làm mới", Location = new Point(412, 22), Size = new Size(105, 34) };
            GiaoDienHelper.TrangTriNut(btnLamMoiDon, GiaoDienHelper.MauXamDam);
            btnLamMoiDon.Click += (s, e) => TaiDonHangCuaToi();

            Button btnKhachHuyDon = new Button { Text = "Hủy đơn", Location = new Point(526, 22), Size = new Size(105, 34) };
            GiaoDienHelper.TrangTriNut(btnKhachHuyDon, GiaoDienHelper.MauNguyHiem);
            btnKhachHuyDon.Click += BtnKhachHuyDon_Click;

            Button btnXemHoaDon = new Button { Text = "Xem hóa đơn", Location = new Point(640, 22), Size = new Size(135, 34) };
            GiaoDienHelper.TrangTriNut(btnXemHoaDon, GiaoDienHelper.MauCanhBao);
            btnXemHoaDon.Click += (s, e) =>
            {
                if (dgvDonCuaToi.CurrentRow == null) return;
                string maHD = dgvDonCuaToi.CurrentRow.Cells["MaHD"]?.Value?.ToString();
                if (!string.IsNullOrEmpty(maHD)) _xml.XuatHoaDonChiTietXSLT(maHD);
            };

            dgvDonCuaToi = new DataGridView { Location = new Point(14, 66), Size = new Size(1132, 210) };
            GiaoDienHelper.TrangTriDataGridView(dgvDonCuaToi);
            dgvDonCuaToi.SelectionChanged += DgvDonCuaToi_SelectionChanged;

            grpDon.Controls.AddRange(new Control[] { txtTimDonCuaToi, btnLamMoiDon, btnKhachHuyDon, btnXemHoaDon, dgvDonCuaToi });

            GroupBox grpCTDon = new GroupBox
            {
                Text = "Chi tiết linh kiện & thông tin bảo hành của đơn đang chọn",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(12, 310),
                Size = new Size(1162, 290),
                BackColor = Color.White
            };

            dgvChiTietDonCuaToi = new DataGridView { Location = new Point(14, 28), Size = new Size(1132, 246) };
            GiaoDienHelper.TrangTriDataGridView(dgvChiTietDonCuaToi);
            grpCTDon.Controls.Add(dgvChiTietDonCuaToi);

            tab.Controls.Add(grpDon);
            tab.Controls.Add(grpCTDon);
        }

        // ===================== XỬ LÝ DỮ LIỆU TAB 1 =====================

        private void KhoiTaoGioHang()
        {
            _dtGioHang = new DataTable();
            _dtGioHang.Columns.Add("MaLK");
            _dtGioHang.Columns.Add("TenLK");
            _dtGioHang.Columns.Add("SL", typeof(int));
            _dtGioHang.Columns.Add("DonGia", typeof(decimal));
            _dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioHang.DataSource = _dtGioHang;

            dgvGioHang.Columns["MaLK"].HeaderText = "Mã";
            dgvGioHang.Columns["MaLK"].FillWeight = 58;
            dgvGioHang.Columns["TenLK"].HeaderText = "Linh Kiện";
            dgvGioHang.Columns["TenLK"].FillWeight = 185;
            dgvGioHang.Columns["SL"].HeaderText = "SL";
            dgvGioHang.Columns["SL"].FillWeight = 42;
            dgvGioHang.Columns["DonGia"].Visible = false;
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            dgvGioHang.Columns["ThanhTien"].FillWeight = 105;
            GiaoDienHelper.DinhDangCotTienTe(dgvGioHang, "ThanhTien");
        }

        private void TaiDanhSachSanPham()
        {
            DataTable dt = _xml.loadDataGridView("LinhKien.xml");
            dgvSanPham.DataSource = dt;

            if (dgvSanPham.Columns.Contains("MaLK")) { dgvSanPham.Columns["MaLK"].HeaderText = "Mã"; dgvSanPham.Columns["MaLK"].FillWeight = 55; }
            if (dgvSanPham.Columns.Contains("TenLK")) { dgvSanPham.Columns["TenLK"].HeaderText = "Tên Linh Kiện"; dgvSanPham.Columns["TenLK"].FillWeight = 225; }
            if (dgvSanPham.Columns.Contains("MaLoai")) { dgvSanPham.Columns["MaLoai"].HeaderText = "Nhóm"; dgvSanPham.Columns["MaLoai"].FillWeight = 58; }
            if (dgvSanPham.Columns.Contains("HangSX")) { dgvSanPham.Columns["HangSX"].HeaderText = "Hãng"; dgvSanPham.Columns["HangSX"].FillWeight = 78; }
            if (dgvSanPham.Columns.Contains("ThongSo")) { dgvSanPham.Columns["ThongSo"].HeaderText = "Thông Số"; dgvSanPham.Columns["ThongSo"].FillWeight = 185; }
            if (dgvSanPham.Columns.Contains("BaoHanh")) { dgvSanPham.Columns["BaoHanh"].HeaderText = "BH"; dgvSanPham.Columns["BaoHanh"].FillWeight = 44; }
            if (dgvSanPham.Columns.Contains("SoLuongTon")) { dgvSanPham.Columns["SoLuongTon"].HeaderText = "Còn"; dgvSanPham.Columns["SoLuongTon"].FillWeight = 46; }
            if (dgvSanPham.Columns.Contains("DonGia")) { dgvSanPham.Columns["DonGia"].HeaderText = "Giá Bán"; dgvSanPham.Columns["DonGia"].FillWeight = 95; }

            GiaoDienHelper.DinhDangCotTienTe(dgvSanPham, "DonGia");
        }

        private void LocSanPham()
        {
            if (cboLocLoaiSP == null || txtTimSP == null) return;
            string loai = cboLocLoaiSP.SelectedValue?.ToString() ?? "ALL";
            string dkPhu = loai != "ALL" ? $"MaLoai = '{loai}'" : "";
            GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvSanPham, txtTimSP.Text, dkPhu);
        }

        private void BtnThemGio_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null) return;
            string maLK = dgvSanPham.CurrentRow.Cells["MaLK"].Value.ToString();
            string tenLK = dgvSanPham.CurrentRow.Cells["TenLK"].Value.ToString();
            int ton = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["SoLuongTon"].Value);
            decimal gia = Convert.ToDecimal(dgvSanPham.CurrentRow.Cells["DonGia"].Value);
            int sl = (int)nudSLDat.Value;

            ThemMonVaoGio(maLK, tenLK, sl, ton, gia);
        }

        private void ThemMonVaoGio(string maLK, string tenLK, int sl, int ton, decimal gia)
        {
            if (ton <= 0 || sl > ton)
            {
                MessageBox.Show($"Linh kiện {tenLK} hiện chỉ còn {ton} sản phẩm!", "Kiểm tra tồn kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataRow r in _dtGioHang.Rows)
            {
                if (r["MaLK"].ToString() == maLK)
                {
                    int slMoi = Convert.ToInt32(r["SL"]) + sl;
                    if (slMoi > ton)
                    {
                        MessageBox.Show($"Số lượng vượt quá số hàng còn lại ({ton}) của {tenLK}!");
                        return;
                    }
                    r["SL"] = slMoi;
                    r["ThanhTien"] = slMoi * gia;
                    CapNhatTongGio();
                    return;
                }
            }

            _dtGioHang.Rows.Add(maLK, tenLK, sl, gia, sl * gia);
            CapNhatTongGio();
        }

        private decimal CapNhatTongGio()
        {
            decimal tong = 0;
            int tongSL = 0;
            foreach (DataRow r in _dtGioHang.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
                tongSL += Convert.ToInt32(r["SL"]);
            }
            lblTongGioHang.Text = $"Tổng thanh toán: {tong:N0} đ";
            if (lblSoMonGio != null) lblSoMonGio.Text = $"Đang có {_dtGioHang.Rows.Count} mặt hàng ({tongSL} sản phẩm)";
            return tong;
        }

        private void BtnGuiDonDatHang_Click(object sender, EventArgs e)
        {
            if (_dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng của bạn đang trống! Hãy chọn linh kiện trước khi đặt hàng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHD = _xml.TaoMaTuDong("HD", "HoaDon.xml", "MaHD");
            decimal tongTien = CapNhatTongGio();

            _xml.ThemBanGhi("HoaDon.xml", "HoaDon", new Dictionary<string, string>
            {
                ["MaHD"] = maHD,
                ["MaKH"] = _maKHDangDung,
                ["MaNV"] = "",
                ["NgayLap"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["TongTien"] = tongTien.ToString("0"),
                ["TrangThai"] = "Chờ xác nhận",
                ["GhiChu"] = txtGhiChuDatHang.Text.Trim()
            });

            foreach (DataRow item in _dtGioHang.Rows)
            {
                _xml.ThemBanGhi("CTHoaDon.xml", "CTHoaDon", new Dictionary<string, string>
                {
                    ["MaHD"] = maHD,
                    ["MaLK"] = item["MaLK"].ToString(),
                    ["SLMua"] = item["SL"].ToString(),
                    ["DonGia"] = Convert.ToDecimal(item["DonGia"]).ToString("0"),
                    ["ThanhTien"] = Convert.ToDecimal(item["ThanhTien"]).ToString("0"),
                    ["SerialBaoHanh"] = ""
                });
            }

            _xml.ThuDongBoNgamVeSQL();
            _dtGioHang.Clear();
            CapNhatTongGio();
            TaiDonHangCuaToi();
            _tabs.SelectedIndex = 2;

            MessageBox.Show(
                $"Đặt hàng thành công! Mã đơn của bạn là {maHD}.\n" +
                "Đơn hàng đang ở trạng thái 'Chờ xác nhận'. Bạn có thể theo dõi tiến độ ngay tại mục Đơn hàng & Bảo hành.",
                "Đặt hàng thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XỬ LÝ TAB 2: LỌC TƯƠNG THÍCH TỨC THỜI KHI BUILD PC =====================

        private void KhoiTaoDuLieuBuildPC()
        {
            _dtKhoLinhKienGoc = _xml.loadDataGridView("LinhKien.xml");
            DatLai8KheBuildPC();
        }

        private void DatLai8KheBuildPC()
        {
            _dangCapNhatKheBuild = true;
            try
            {
                Dictionary<string, DataRow> rong = new Dictionary<string, DataRow>();
                foreach (string loai in _thuTu8Khe)
                {
                    NapDanhSachCho1Khe(loai, "", rong);
                }
            }
            finally
            {
                _dangCapNhatKheBuild = false;
            }
            CapNhatTomTatBuildPC();
        }

        private void CboBuildSlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangCapNhatKheBuild) return;

            _dangCapNhatKheBuild = true;
            try
            {
                // Ghi nhận các mã đang chọn hiện tại ở 8 khe
                Dictionary<string, DataRow> dangChon = LayCauHinhDangChon();

                // Cập nhật lại danh sách lựa chọn cho tất cả 8 khe:
                // Chỉ giữ lại các sản phẩm TƯƠNG THÍCH với các món đã chọn ở các khe khác!
                foreach (string loai in _thuTu8Khe)
                {
                    string maDangChon = dangChon.ContainsKey(loai) ? dangChon[loai]["MaLK"].ToString() : "";

                    // Khi lọc cho khe `loai`, xét tương thích dựa trên tất cả các khe KHÁC đang có lựa chọn
                    Dictionary<string, DataRow> cacKheKhac = new Dictionary<string, DataRow>();
                    foreach (var kv in dangChon)
                    {
                        if (kv.Key != loai) cacKheKhac[kv.Key] = kv.Value;
                    }

                    NapDanhSachCho1Khe(loai, maDangChon, cacKheKhac);
                }
            }
            finally
            {
                _dangCapNhatKheBuild = false;
            }

            CapNhatTomTatBuildPC();
        }

        private void NapDanhSachCho1Khe(string maLoai, string maLKGiuLai, Dictionary<string, DataRow> cacKheKhacDangChon)
        {
            ComboBox cbo = _cboBuildSlots[maLoai];
            DataTable dtKhe = _dtKhoLinhKienGoc.Clone();
            dtKhe.Columns.Add("HienThi", typeof(string));

            DataRow trong = dtKhe.NewRow();
            trong["MaLK"] = "";
            trong["HienThi"] = $"-- Chọn {_tenHienThiKhe[maLoai]} --";
            dtKhe.Rows.Add(trong);

            bool vanConHopLe = false;
            foreach (DataRow r in _dtKhoLinhKienGoc.Rows)
            {
                if (!string.Equals(r["MaLoai"].ToString().Trim(), maLoai, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (Convert.ToInt32(r["SoLuongTon"]) <= 0)
                    continue;

                // Loại bỏ ngay lập tức các linh kiện không tương thích với lựa chọn hiện tại
                if (!KiemTraCauHinhPC.KiemTraUngVienTuongThich(maLoai, r, cacKheKhacDangChon))
                    continue;

                DataRow copy = dtKhe.NewRow();
                foreach (DataColumn col in _dtKhoLinhKienGoc.Columns)
                    copy[col.ColumnName] = r[col.ColumnName];
                copy["HienThi"] = $"{r["TenLK"]} — {Convert.ToDecimal(r["DonGia"]):N0}đ";
                dtKhe.Rows.Add(copy);

                if (!string.IsNullOrEmpty(maLKGiuLai) &&
                    string.Equals(r["MaLK"].ToString().Trim(), maLKGiuLai, StringComparison.OrdinalIgnoreCase))
                {
                    vanConHopLe = true;
                }
            }

            cbo.DataSource = dtKhe;
            cbo.DisplayMember = "HienThi";
            cbo.ValueMember = "MaLK";
            cbo.SelectedValue = vanConHopLe ? maLKGiuLai : "";
        }

        private Dictionary<string, DataRow> LayCauHinhDangChon()
        {
            Dictionary<string, DataRow> ds = new Dictionary<string, DataRow>();
            foreach (var kv in _cboBuildSlots)
            {
                if (kv.Value.SelectedItem is DataRowView drv && !string.IsNullOrEmpty(drv["MaLK"]?.ToString()))
                {
                    ds[kv.Key] = drv.Row;
                }
            }
            return ds;
        }

        private void CapNhatTomTatBuildPC()
        {
            Dictionary<string, DataRow> chon = LayCauHinhDangChon();
            decimal tong = 0;
            foreach (var kv in chon)
                tong += Convert.ToDecimal(kv.Value["DonGia"]);

            lblTongTienBuild.Text = $"Tạm tính ({chon.Count}/8 món): {tong:N0} đ";

            lstKetQuaTuongThich.Items.Clear();
            List<string> danhGia = KiemTraCauHinhPC.DanhGiaTuongThich(chon, out _);
            foreach (string dong in danhGia)
                lstKetQuaTuongThich.Items.Add(dong);

            if (chon.Count > 0)
            {
                lstKetQuaTuongThich.Items.Add("--------------------------------------------------");
                foreach (string loai in _thuTu8Khe)
                {
                    if (chon.ContainsKey(loai))
                    {
                        DataRow r = chon[loai];
                        lstKetQuaTuongThich.Items.Add($"• {_tenHienThiKhe[loai]}: {r["TenLK"]}");
                    }
                }
            }
        }

        private void BtnDuaBuildVaoGio_Click(object sender, EventArgs e)
        {
            Dictionary<string, DataRow> chon = LayCauHinhDangChon();
            if (chon.Count == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất 1 linh kiện trước khi thêm vào giỏ hàng!");
                return;
            }

            foreach (var kv in chon)
            {
                DataRow r = kv.Value;
                ThemMonVaoGio(r["MaLK"].ToString(), r["TenLK"].ToString(), 1,
                    Convert.ToInt32(r["SoLuongTon"]), Convert.ToDecimal(r["DonGia"]));
            }

            _tabs.SelectedIndex = 0;
            MessageBox.Show($"Đã thêm {chon.Count} linh kiện trong cấu hình sang Giỏ hàng!");
        }

        private void BtnXuatBuildXML_Click(object sender, EventArgs e)
        {
            Dictionary<string, DataRow> chon = LayCauHinhDangChon();
            if (chon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 linh kiện trước khi lưu cấu hình!");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Tệp cấu hình máy tính (*.xml)|*.xml",
                FileName = "CauHinhPC_BaAnhTai.xml"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    KiemTraCauHinhPC.XuatCauHinhRaXML(sfd.FileName, PhienDangNhap.HoTen, chon);
                    MessageBox.Show("Đã lưu cấu hình máy tính thành công!",
                        "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnNhapBuildXML_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Tệp cấu hình máy tính (*.xml)|*.xml" })
            {
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    if (KiemTraCauHinhPC.NhapCauHinhTuXML(_xml, ofd.FileName, out Dictionary<string, string> dsMa, out string tb))
                    {
                        DatLai8KheBuildPC();
                        foreach (string loai in _thuTu8Khe)
                        {
                            if (dsMa.ContainsKey(loai) && _cboBuildSlots.ContainsKey(loai))
                            {
                                _cboBuildSlots[loai].SelectedValue = dsMa[loai];
                            }
                        }
                        MessageBox.Show(tb, "Mở cấu hình thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(tb, "Không thể mở tệp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ===================== XỬ LÝ TAB 3: ĐƠN HÀNG & BẢO HÀNH =====================

        private void TaiDonHangCuaToi()
        {
            DataTable dt = _xml.TimKiemXPath("HoaDon.xml", $"/NewDataSet/HoaDon[MaKH='{_maKHDangDung}']");
            dgvDonCuaToi.DataSource = dt;
            if (dgvDonCuaToi.Columns.Contains("MaHD")) dgvDonCuaToi.Columns["MaHD"].HeaderText = "Mã Đơn";
            if (dgvDonCuaToi.Columns.Contains("MaKH")) dgvDonCuaToi.Columns["MaKH"].Visible = false;
            if (dgvDonCuaToi.Columns.Contains("MaNV")) dgvDonCuaToi.Columns["MaNV"].HeaderText = "Mã NV Xử Lý";
            if (dgvDonCuaToi.Columns.Contains("NgayLap")) dgvDonCuaToi.Columns["NgayLap"].HeaderText = "Ngày Đặt";
            if (dgvDonCuaToi.Columns.Contains("TongTien")) dgvDonCuaToi.Columns["TongTien"].HeaderText = "Tổng Tiền";
            if (dgvDonCuaToi.Columns.Contains("TrangThai")) dgvDonCuaToi.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (dgvDonCuaToi.Columns.Contains("GhiChu")) dgvDonCuaToi.Columns["GhiChu"].HeaderText = "Ghi Chú";
            GiaoDienHelper.DinhDangCotTienTe(dgvDonCuaToi, "TongTien");

            if (txtTimDonCuaToi != null && !string.IsNullOrEmpty(txtTimDonCuaToi.Text))
                GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDonCuaToi, txtTimDonCuaToi.Text);
        }

        private void DgvDonCuaToi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDonCuaToi.CurrentRow == null)
            {
                dgvChiTietDonCuaToi.DataSource = null;
                return;
            }
            string maHD = dgvDonCuaToi.CurrentRow.Cells["MaHD"]?.Value?.ToString() ?? "";
            DataTable dtCT = _xml.TimKiemXPath("CTHoaDon.xml", $"/NewDataSet/CTHoaDon[MaHD='{maHD}']");

            DataTable bang = new DataTable();
            bang.Columns.Add("Mã LK");
            bang.Columns.Add("Tên Linh Kiện");
            bang.Columns.Add("Số Lượng");
            bang.Columns.Add("Đơn Giá", typeof(decimal));
            bang.Columns.Add("Thành Tiền", typeof(decimal));
            bang.Columns.Add("Bảo Hành");
            bang.Columns.Add("Mã Bảo Hành");

            foreach (DataRow r in dtCT.Rows)
            {
                string mlk = r["MaLK"].ToString();
                string ten = _xml.LayGiaTri("LinhKien.xml", "MaLK", mlk, "TenLK");
                string bh = _xml.LayGiaTri("LinhKien.xml", "MaLK", mlk, "BaoHanh") + " tháng";
                string sn = string.IsNullOrWhiteSpace(r["SerialBaoHanh"]?.ToString())
                    ? "Cấp sau khi cửa hàng xác nhận"
                    : r["SerialBaoHanh"].ToString();
                bang.Rows.Add(mlk, ten, r["SLMua"], Convert.ToDecimal(r["DonGia"]), Convert.ToDecimal(r["ThanhTien"]), bh, sn);
            }

            dgvChiTietDonCuaToi.DataSource = bang;
            GiaoDienHelper.DinhDangCotTienTe(dgvChiTietDonCuaToi, "Đơn Giá", "Thành Tiền");
        }

        private void BtnKhachHuyDon_Click(object sender, EventArgs e)
        {
            if (dgvDonCuaToi.CurrentRow == null) return;
            string maHD = dgvDonCuaToi.CurrentRow.Cells["MaHD"]?.Value?.ToString() ?? "";
            string tt = dgvDonCuaToi.CurrentRow.Cells["TrangThai"]?.Value?.ToString() ?? "";
            if (tt != "Chờ xác nhận")
            {
                MessageBox.Show("Chỉ có thể hủy đơn khi cửa hàng chưa xác nhận giao hàng!");
                return;
            }

            if (MessageBox.Show($"Bạn muốn hủy đơn đặt hàng {maHD}?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataRowView drv = dgvDonCuaToi.CurrentRow.DataBoundItem as DataRowView;
                _xml.SuaBanGhi("HoaDon.xml", $"HoaDon[MaHD='{maHD}']", "HoaDon", new Dictionary<string, string>
                {
                    ["MaHD"] = maHD,
                    ["MaKH"] = _maKHDangDung,
                    ["MaNV"] = "",
                    ["NgayLap"] = drv?["NgayLap"]?.ToString() ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["TongTien"] = Convert.ToDecimal(drv?["TongTien"] ?? 0).ToString("0"),
                    ["TrangThai"] = "Đã hủy",
                    ["GhiChu"] = (drv?["GhiChu"]?.ToString() ?? "") + " (Khách hủy)"
                });
                _xml.ThuDongBoNgamVeSQL();
                TaiDonHangCuaToi();
            }
        }
    }
}
