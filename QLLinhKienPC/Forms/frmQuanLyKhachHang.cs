using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyKhachHang : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtMaKH, txtHoTen, txtSDT, txtEmail, txtDiaChi, txtTimNhanh;
        private DataGridView dgvKH;

        public frmQuanLyKhachHang()
        {
            InitializeComponent();
            TaiDuLieu();
            LamMoi();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Khách Hàng");
            this.Size = new Size(1060, 620);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ HỒ SƠ KHÁCH HÀNG",
                "Tra cứu thông tin khách hàng tức thời theo từng ký tự và xem lịch sử đơn mua hàng"));

            GroupBox grp = new GroupBox
            {
                Text = "Thông tin Khách hàng",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 72),
                Size = new Size(1012, 130),
                BackColor = Color.White
            };

            grp.Controls.Add(new Label { Text = "Mã KH:", Location = new Point(18, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaKH = new TextBox { Location = new Point(100, 28), Size = new Size(115, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grp.Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(240, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtHoTen = new TextBox { Location = new Point(330, 28), Size = new Size(310, 27) };

            grp.Controls.Add(new Label { Text = "Điện thoại:", Location = new Point(665, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtSDT = new TextBox { Location = new Point(760, 28), Size = new Size(225, 27) };

            grp.Controls.Add(new Label { Text = "Email:", Location = new Point(18, 78), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtEmail = new TextBox { Location = new Point(100, 74), Size = new Size(255, 27) };

            grp.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(378, 78), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtDiaChi = new TextBox { Location = new Point(450, 74), Size = new Size(535, 27) };

            grp.Controls.AddRange(new Control[] { txtMaKH, txtHoTen, txtSDT, txtEmail, txtDiaChi });

            GroupBox grpBtn = new GroupBox
            {
                Text = "Thao tác & Tìm kiếm",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 210),
                Size = new Size(1012, 74),
                BackColor = Color.White
            };

            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Location = new Point(16, 24),
                Size = new Size(620, 40),
                WrapContents = false
            };

            flp.Controls.Add(TaoNut("Thêm", GiaoDienHelper.MauThanhCong, 85, BtnThem_Click));
            flp.Controls.Add(TaoNut("Sửa", GiaoDienHelper.MauChinh, 82, BtnSua_Click));
            if (PhienDangNhap.LaAdmin)
            {
                flp.Controls.Add(TaoNut("Xóa", GiaoDienHelper.MauNguyHiem, 80, BtnXoa_Click));
            }
            flp.Controls.Add(TaoNut("Làm mới", GiaoDienHelper.MauXamDam, 92, (s, e) => { TaiDuLieu(); LamMoi(); }));
            flp.Controls.Add(TaoNut("Đơn đã mua", Color.FromArgb(109, 40, 217), 115, (s, e) =>
            {
                string mkh = txtMaKH.Text.Trim();
                if (!_xml.KiemTra("KhachHang.xml", "MaKH", mkh))
                {
                    MessageBox.Show("Hãy chọn một khách hàng dưới bảng trước!");
                    return;
                }
                _xml.TimKiemXSLT(mkh, "HoaDon.xml", "XSLTHoaDon.xslt");
            }));
            flp.Controls.Add(TaoNut("In danh sách", GiaoDienHelper.MauCanhBao, 115, (s, e) => _xml.TimKiemXSLT(txtTimNhanh.Text.Trim(), "KhachHang.xml", "XSLTKhachHang.xslt")));

            grpBtn.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(645, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimNhanh = new TextBox { Location = new Point(730, 28), Size = new Size(185, 28) };
            txtTimNhanh.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvKH, txtTimNhanh.Text);

            Button btnThoat = new Button { Text = "Đóng", Location = new Point(924, 24), Size = new Size(74, 36) };
            GiaoDienHelper.TrangTriNut(btnThoat, Color.FromArgb(15, 23, 42));
            btnThoat.Click += (s, e) => this.Close();

            grpBtn.Controls.AddRange(new Control[] { flp, txtTimNhanh, btnThoat });

            dgvKH = new DataGridView { Location = new Point(16, 294), Size = new Size(1012, 270) };
            GiaoDienHelper.TrangTriDataGridView(dgvKH);
            dgvKH.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow r = dgvKH.Rows[e.RowIndex];
                txtMaKH.Text = r.Cells["MaKH"].Value?.ToString();
                txtHoTen.Text = r.Cells["HoTen"].Value?.ToString();
                txtSDT.Text = r.Cells["SDT"].Value?.ToString();
                txtEmail.Text = r.Cells["Email"].Value?.ToString();
                txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
            };

            this.Controls.AddRange(new Control[] { grp, grpBtn, dgvKH });
        }

        private Button TaoNut(string text, Color mau, int width, EventHandler click)
        {
            Button b = new Button { Text = text, Size = new Size(width, 36), Margin = new Padding(0, 0, 7, 0) };
            GiaoDienHelper.TrangTriNut(b, mau);
            b.Click += click;
            return b;
        }

        private void TaiDuLieu()
        {
            dgvKH.DataSource = _xml.loadDataGridView("KhachHang.xml");
            if (dgvKH.Columns.Contains("MaKH")) { dgvKH.Columns["MaKH"].HeaderText = "Mã KH"; dgvKH.Columns["MaKH"].FillWeight = 65; }
            if (dgvKH.Columns.Contains("HoTen")) { dgvKH.Columns["HoTen"].HeaderText = "Họ và Tên Khách Hàng"; dgvKH.Columns["HoTen"].FillWeight = 145; }
            if (dgvKH.Columns.Contains("SDT")) { dgvKH.Columns["SDT"].HeaderText = "Số Điện Thoại"; dgvKH.Columns["SDT"].FillWeight = 95; }
            if (dgvKH.Columns.Contains("Email")) { dgvKH.Columns["Email"].HeaderText = "Email"; dgvKH.Columns["Email"].FillWeight = 130; }
            if (dgvKH.Columns.Contains("DiaChi")) { dgvKH.Columns["DiaChi"].HeaderText = "Địa Chỉ Nhận Hàng"; dgvKH.Columns["DiaChi"].FillWeight = 195; }
            if (txtTimNhanh != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvKH, txtTimNhanh.Text);
        }

        private void LamMoi()
        {
            txtMaKH.Text = _xml.TaoMaTuDong("KH", "KhachHang.xml", "MaKH");
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Số điện thoại và Địa chỉ khách hàng!");
                return;
            }
            string ma = _xml.TaoMaTuDong("KH", "KhachHang.xml", "MaKH");
            _xml.ThemBanGhi("KhachHang.xml", "KhachHang", new Dictionary<string, string>
            {
                ["MaKH"] = ma,
                ["HoTen"] = txtHoTen.Text.Trim(),
                ["SDT"] = txtSDT.Text.Trim(),
                ["Email"] = txtEmail.Text.Trim(),
                ["DiaChi"] = txtDiaChi.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            LamMoi();
            MessageBox.Show("Đã thêm khách hàng " + ma + " thành công!");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            if (!_xml.KiemTra("KhachHang.xml", "MaKH", ma))
            {
                MessageBox.Show("Vui lòng chọn khách hàng dưới bảng để cập nhật!");
                return;
            }
            _xml.SuaBanGhi("KhachHang.xml", $"KhachHang[MaKH='{ma}']", "KhachHang", new Dictionary<string, string>
            {
                ["MaKH"] = ma,
                ["HoTen"] = txtHoTen.Text.Trim(),
                ["SDT"] = txtSDT.Text.Trim(),
                ["Email"] = txtEmail.Text.Trim(),
                ["DiaChi"] = txtDiaChi.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            MessageBox.Show("Đã cập nhật khách hàng " + ma + " thành công!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaKH.Text.Trim();
            if (!_xml.KiemTra("KhachHang.xml", "MaKH", ma)) return;
            if (_xml.KiemTra("HoaDon.xml", "MaKH", ma) || _xml.KiemTra("TaiKhoan.xml", "MaKH", ma))
            {
                MessageBox.Show("Không thể xóa khách hàng đã có Đơn đặt hàng hoặc Tài khoản liên kết!", "Ràng buộc dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Xác nhận xóa khách hàng " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _xml.Xoa("KhachHang.xml", $"KhachHang[MaKH='{ma}']");
                _xml.ThuDongBoNgamVeSQL();
                TaiDuLieu();
                LamMoi();
            }
        }
    }
}
