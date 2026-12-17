using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyPhieuNhap : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtMaPN, txtNhanVien, txtGhiChu, txtTimPhieu;
        private ComboBox cboNCC, cboLinhKien;
        private NumericUpDown nudSLNhap, nudGiaNhap;
        private Label lblTongTienTam;
        private DataGridView dgvGioNhapTam, dgvDSPhieuNhap, dgvChiTietPN;
        private DataTable _dtGioTam;

        public frmQuanLyPhieuNhap()
        {
            InitializeComponent();
            KhoiTaoGioTam();
            NapDanhMuc();
            TaiDanhSachPhieuNhap();
            LamMoiPhieu();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Nhập Kho Linh Kiện");
            this.Size = new Size(1180, 740);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ NHẬP KHO TỪ NHÀ CUNG CẤP",
                "Lập phiếu nhập hàng mới, tự động cộng số lượng tồn kho và tra cứu lịch sử nhập hàng"));

            GroupBox grpLap = new GroupBox
            {
                Text = "Lập phiếu nhập kho mới",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 70),
                Size = new Size(1132, 285),
                BackColor = Color.White
            };

            grpLap.Controls.Add(new Label { Text = "Mã phiếu:", Location = new Point(16, 30), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaPN = new TextBox { Location = new Point(110, 26), Size = new Size(105, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grpLap.Controls.Add(new Label { Text = "Nhà cung cấp:", Location = new Point(230, 30), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboNCC = new ComboBox { Location = new Point(340, 26), Size = new Size(340, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grpLap.Controls.Add(new Label { Text = "Người lập:", Location = new Point(700, 30), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtNhanVien = new TextBox { Location = new Point(805, 26), Size = new Size(305, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grpLap.Controls.Add(new Label { Text = "Ghi chú:", Location = new Point(16, 68), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtGhiChu = new TextBox { Location = new Point(110, 64), Size = new Size(570, 27), Text = "Nhập linh kiện chính hãng bổ sung kho" };

            lblTongTienTam = new Label
            {
                Text = "Tổng tiền nhập: 0 đ",
                Location = new Point(700, 66),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = GiaoDienHelper.MauThanhCong
            };
            grpLap.Controls.Add(lblTongTienTam);

            grpLap.Controls.Add(new Label { Text = "Linh kiện:", Location = new Point(16, 108), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboLinhKien = new ComboBox { Location = new Point(110, 104), Size = new Size(380, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLinhKien.SelectedIndexChanged += CboLinhKien_SelectedIndexChanged;

            grpLap.Controls.Add(new Label { Text = "SL nhập:", Location = new Point(505, 108), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudSLNhap = new NumericUpDown { Location = new Point(575, 104), Size = new Size(75, 27), Minimum = 1, Maximum = 5000, Value = 5 };

            grpLap.Controls.Add(new Label { Text = "Giá nhập:", Location = new Point(665, 108), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudGiaNhap = new NumericUpDown
            {
                Location = new Point(750, 104),
                Size = new Size(195, 27),
                Minimum = 10000,
                Maximum = 500000000,
                Increment = 100000,
                ThousandsSeparator = true,
                Value = 3500000
            };

            Button btnThemDong = new Button { Text = "+ Thêm món", Location = new Point(958, 100), Size = new Size(152, 34) };
            GiaoDienHelper.TrangTriNut(btnThemDong, GiaoDienHelper.MauChinh);
            btnThemDong.Click += BtnThemDong_Click;

            dgvGioNhapTam = new DataGridView { Location = new Point(16, 142), Size = new Size(825, 128) };
            GiaoDienHelper.TrangTriDataGridView(dgvGioNhapTam);

            Button btnXoaDong = new Button { Text = "Xóa dòng", Location = new Point(856, 142), Size = new Size(122, 36) };
            GiaoDienHelper.TrangTriNut(btnXoaDong, GiaoDienHelper.MauXamDam);
            btnXoaDong.Click += (s, e) =>
            {
                if (dgvGioNhapTam.CurrentRow != null && dgvGioNhapTam.CurrentRow.Index >= 0)
                {
                    _dtGioTam.Rows.RemoveAt(dgvGioNhapTam.CurrentRow.Index);
                    CapNhatTongTam();
                }
            };

            Button btnLamMoi = new Button { Text = "Làm mới", Location = new Point(988, 142), Size = new Size(122, 36) };
            GiaoDienHelper.TrangTriNut(btnLamMoi, Color.FromArgb(15, 23, 42));
            btnLamMoi.Click += (s, e) => LamMoiPhieu();

            Button btnLuuPhieu = new Button { Text = "Lưu phiếu nhập", Location = new Point(856, 192), Size = new Size(254, 44) };
            GiaoDienHelper.TrangTriNut(btnLuuPhieu, GiaoDienHelper.MauThanhCong);
            btnLuuPhieu.Click += BtnLuuPhieu_Click;

            grpLap.Controls.AddRange(new Control[]
            {
                txtMaPN, cboNCC, txtNhanVien, txtGhiChu, cboLinhKien, nudSLNhap, nudGiaNhap,
                btnThemDong, dgvGioNhapTam, btnXoaDong, btnLamMoi, btnLuuPhieu
            });

            GroupBox grpLichSu = new GroupBox
            {
                Text = "Lịch sử phiếu nhập kho",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 364),
                Size = new Size(1132, 322),
                BackColor = Color.White
            };

            grpLichSu.Controls.Add(new Label { Text = "Tìm phiếu nhập:", Location = new Point(16, 30), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimPhieu = new TextBox { Location = new Point(138, 26), Size = new Size(255, 27) };
            txtTimPhieu.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDSPhieuNhap, txtTimPhieu.Text);

            Button btnInPhieu = new Button { Text = "In phiếu chọn", Location = new Point(408, 22), Size = new Size(135, 34) };
            GiaoDienHelper.TrangTriNut(btnInPhieu, GiaoDienHelper.MauCanhBao);
            btnInPhieu.Click += (s, e) =>
            {
                if (dgvDSPhieuNhap.CurrentRow == null) return;
                string maPN = dgvDSPhieuNhap.CurrentRow.Cells["MaPN"].Value?.ToString();
                if (!string.IsNullOrEmpty(maPN)) _xml.XuatPhieuNhapChiTietXSLT(maPN);
            };

            Button btnInDanhSach = new Button { Text = "In danh sách", Location = new Point(552, 22), Size = new Size(130, 34) };
            GiaoDienHelper.TrangTriNut(btnInDanhSach, GiaoDienHelper.MauChinh);
            btnInDanhSach.Click += (s, e) => _xml.TimKiemXSLT(txtTimPhieu.Text.Trim(), "PhieuNhap.xml", "XSLTPhieuNhap.xslt");

            Button btnDong = new Button { Text = "Đóng", Location = new Point(1026, 22), Size = new Size(90, 34) };
            GiaoDienHelper.TrangTriNut(btnDong, Color.FromArgb(15, 23, 42));
            btnDong.Click += (s, e) => this.Close();

            dgvDSPhieuNhap = new DataGridView { Location = new Point(16, 66), Size = new Size(610, 242) };
            GiaoDienHelper.TrangTriDataGridView(dgvDSPhieuNhap);
            dgvDSPhieuNhap.SelectionChanged += DgvDSPhieuNhap_SelectionChanged;

            dgvChiTietPN = new DataGridView { Location = new Point(638, 66), Size = new Size(478, 242) };
            GiaoDienHelper.TrangTriDataGridView(dgvChiTietPN);

            grpLichSu.Controls.AddRange(new Control[] { txtTimPhieu, btnInPhieu, btnInDanhSach, btnDong, dgvDSPhieuNhap, dgvChiTietPN });

            this.Controls.Add(grpLap);
            this.Controls.Add(grpLichSu);
        }

        private void KhoiTaoGioTam()
        {
            _dtGioTam = new DataTable();
            _dtGioTam.Columns.Add("MaLK");
            _dtGioTam.Columns.Add("TenLK");
            _dtGioTam.Columns.Add("SLNhap", typeof(int));
            _dtGioTam.Columns.Add("DonGiaNhap", typeof(decimal));
            _dtGioTam.Columns.Add("ThanhTien", typeof(decimal));
            dgvGioNhapTam.DataSource = _dtGioTam;
            dgvGioNhapTam.Columns["MaLK"].HeaderText = "Mã";
            dgvGioNhapTam.Columns["MaLK"].FillWeight = 60;
            dgvGioNhapTam.Columns["TenLK"].HeaderText = "Tên Linh Kiện";
            dgvGioNhapTam.Columns["TenLK"].FillWeight = 210;
            dgvGioNhapTam.Columns["SLNhap"].HeaderText = "SL";
            dgvGioNhapTam.Columns["SLNhap"].FillWeight = 50;
            dgvGioNhapTam.Columns["DonGiaNhap"].HeaderText = "Giá Nhập";
            dgvGioNhapTam.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            GiaoDienHelper.DinhDangCotTienTe(dgvGioNhapTam, "DonGiaNhap", "ThanhTien");
        }

        private void NapDanhMuc()
        {
            cboNCC.DataSource = _xml.loadDataGridView("NhaCungCap.xml");
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";

            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            dtLK.Columns.Add("HienThi", typeof(string));
            foreach (DataRow r in dtLK.Rows)
            {
                r["HienThi"] = $"[{r["MaLK"]}] {r["TenLK"]} (Tồn: {r["SoLuongTon"]})";
            }
            cboLinhKien.DataSource = dtLK;
            cboLinhKien.DisplayMember = "HienThi";
            cboLinhKien.ValueMember = "MaLK";
        }

        private void CboLinhKien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLinhKien.SelectedItem is DataRowView drv)
            {
                if (decimal.TryParse(drv["DonGia"]?.ToString(), out decimal giaBan) && giaBan > 0)
                {
                    decimal goiYGiaVon = Math.Round(giaBan * 0.82m / 10000m) * 10000m;
                    if (goiYGiaVon >= nudGiaNhap.Minimum && goiYGiaVon <= nudGiaNhap.Maximum)
                        nudGiaNhap.Value = goiYGiaVon;
                }
            }
        }

        private void LamMoiPhieu()
        {
            txtMaPN.Text = _xml.TaoMaTuDong("PN", "PhieuNhap.xml", "MaPN");
            string maNV = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;
            txtNhanVien.Text = $"{PhienDangNhap.HoTen} ({maNV})";
            _dtGioTam.Clear();
            CapNhatTongTam();
        }

        private void BtnThemDong_Click(object sender, EventArgs e)
        {
            if (!(cboLinhKien.SelectedItem is DataRowView drv)) return;
            string maLK = drv["MaLK"].ToString();
            string tenLK = drv["TenLK"].ToString();
            int sl = (int)nudSLNhap.Value;
            decimal gia = nudGiaNhap.Value;

            foreach (DataRow r in _dtGioTam.Rows)
            {
                if (r["MaLK"].ToString() == maLK)
                {
                    int slMoi = Convert.ToInt32(r["SLNhap"]) + sl;
                    r["SLNhap"] = slMoi;
                    r["DonGiaNhap"] = gia;
                    r["ThanhTien"] = slMoi * gia;
                    CapNhatTongTam();
                    return;
                }
            }

            _dtGioTam.Rows.Add(maLK, tenLK, sl, gia, sl * gia);
            CapNhatTongTam();
        }

        private decimal CapNhatTongTam()
        {
            decimal tong = 0;
            foreach (DataRow r in _dtGioTam.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);
            lblTongTienTam.Text = "Tổng tiền nhập: " + tong.ToString("N0") + " đ";
            return tong;
        }

        private void BtnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (_dtGioTam.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất 1 linh kiện vào phiếu nhập!", "Chưa có linh kiện",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPN = _xml.TaoMaTuDong("PN", "PhieuNhap.xml", "MaPN");
            string maNCC = cboNCC.SelectedValue?.ToString() ?? "NCC001";
            string maNV = string.IsNullOrEmpty(PhienDangNhap.MaNV) ? "NV001" : PhienDangNhap.MaNV;
            decimal tongTien = CapNhatTongTam();

            _xml.ThemBanGhi("PhieuNhap.xml", "PhieuNhap", new Dictionary<string, string>
            {
                ["MaPN"] = maPN,
                ["MaNCC"] = maNCC,
                ["MaNV"] = maNV,
                ["NgayNhap"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["TongTienNhap"] = tongTien.ToString("0"),
                ["GhiChu"] = txtGhiChu.Text.Trim()
            });

            DataTable dtLK = _xml.loadDataGridView("LinhKien.xml");
            foreach (DataRow item in _dtGioTam.Rows)
            {
                string maLK = item["MaLK"].ToString();
                int slNhap = Convert.ToInt32(item["SLNhap"]);
                decimal giaNhap = Convert.ToDecimal(item["DonGiaNhap"]);
                decimal thanhTien = Convert.ToDecimal(item["ThanhTien"]);

                _xml.ThemBanGhi("CTPhieuNhap.xml", "CTPhieuNhap", new Dictionary<string, string>
                {
                    ["MaPN"] = maPN,
                    ["MaLK"] = maLK,
                    ["SLNhap"] = slNhap.ToString(),
                    ["DonGiaNhap"] = giaNhap.ToString("0"),
                    ["ThanhTien"] = thanhTien.ToString("0")
                });

                foreach (DataRow lk in dtLK.Rows)
                {
                    if (lk["MaLK"].ToString().Trim() == maLK)
                    {
                        int tonCu = int.TryParse(lk["SoLuongTon"]?.ToString(), out int v) ? v : 0;
                        int tonMoi = tonCu + slNhap;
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
            NapDanhMuc();
            TaiDanhSachPhieuNhap();
            LamMoiPhieu();

            if (MessageBox.Show($"Đã lưu phiếu nhập kho {maPN} và cộng tồn kho thành công!\nBạn có muốn mở bản in phiếu nhập ngay không?",
                "Nhập kho thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                _xml.XuatPhieuNhapChiTietXSLT(maPN);
            }
        }

        private void TaiDanhSachPhieuNhap()
        {
            dgvDSPhieuNhap.DataSource = _xml.loadDataGridView("PhieuNhap.xml");
            if (dgvDSPhieuNhap.Columns.Contains("MaPN")) dgvDSPhieuNhap.Columns["MaPN"].HeaderText = "Mã Phiếu";
            if (dgvDSPhieuNhap.Columns.Contains("MaNCC")) dgvDSPhieuNhap.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgvDSPhieuNhap.Columns.Contains("MaNV")) dgvDSPhieuNhap.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvDSPhieuNhap.Columns.Contains("NgayNhap")) dgvDSPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
            if (dgvDSPhieuNhap.Columns.Contains("TongTienNhap")) dgvDSPhieuNhap.Columns["TongTienNhap"].HeaderText = "Tổng Tiền";
            if (dgvDSPhieuNhap.Columns.Contains("GhiChu")) dgvDSPhieuNhap.Columns["GhiChu"].HeaderText = "Ghi Chú";
            GiaoDienHelper.DinhDangCotTienTe(dgvDSPhieuNhap, "TongTienNhap");
            if (txtTimPhieu != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvDSPhieuNhap, txtTimPhieu.Text);
        }

        private void DgvDSPhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDSPhieuNhap.CurrentRow == null) return;
            string maPN = dgvDSPhieuNhap.CurrentRow.Cells["MaPN"]?.Value?.ToString() ?? "";
            DataTable dtCT = _xml.TimKiemXPath("CTPhieuNhap.xml", $"/NewDataSet/CTPhieuNhap[MaPN='{maPN}']");
            dgvChiTietPN.DataSource = dtCT;
            if (dgvChiTietPN.Columns.Contains("MaPN")) dgvChiTietPN.Columns["MaPN"].HeaderText = "Mã Phiếu";
            if (dgvChiTietPN.Columns.Contains("MaLK")) dgvChiTietPN.Columns["MaLK"].HeaderText = "Mã LK";
            if (dgvChiTietPN.Columns.Contains("SLNhap")) dgvChiTietPN.Columns["SLNhap"].HeaderText = "SL";
            if (dgvChiTietPN.Columns.Contains("DonGiaNhap")) dgvChiTietPN.Columns["DonGiaNhap"].HeaderText = "Giá Nhập";
            if (dgvChiTietPN.Columns.Contains("ThanhTien")) dgvChiTietPN.Columns["ThanhTien"].HeaderText = "Thành Tiền";
            GiaoDienHelper.DinhDangCotTienTe(dgvChiTietPN, "DonGiaNhap", "ThanhTien");
        }
    }
}
