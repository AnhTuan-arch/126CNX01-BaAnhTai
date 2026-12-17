using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyTaiKhoan : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtTenDN, txtMatKhau, txtTimNhanh;
        private ComboBox cboQuyen, cboMaNV, cboMaKH, cboTrangThai;
        private DataGridView dgvTK;

        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
            NapLienKet();
            TaiDuLieu();
            LamMoi();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Tài Khoản");
            this.Size = new Size(1040, 620);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ TÀI KHOẢN & PHÂN QUYỀN NGƯỜI DÙNG",
                "Quản lý tài khoản Quản lý, Nhân viên và Khách hàng · Tìm kiếm tức thời theo từng ký tự"));

            GroupBox grp = new GroupBox
            {
                Text = "Thông tin Tài khoản",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 72),
                Size = new Size(992, 132),
                BackColor = Color.White
            };

            grp.Controls.Add(new Label { Text = "Tài khoản:", Location = new Point(18, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTenDN = new TextBox { Location = new Point(110, 28), Size = new Size(195, 27) };

            grp.Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(330, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMatKhau = new TextBox { Location = new Point(415, 28), Size = new Size(195, 27) };

            grp.Controls.Add(new Label { Text = "Vai trò:", Location = new Point(635, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboQuyen = new ComboBox { Location = new Point(710, 28), Size = new Size(255, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboQuyen.Items.AddRange(new object[] { "1 - Quản lý", "2 - Nhân viên", "3 - Khách hàng" });
            cboQuyen.SelectedIndex = 1;
            cboQuyen.SelectedIndexChanged += (s, e) => CapNhatKhoaLienKet();

            grp.Controls.Add(new Label { Text = "Nhân viên:", Location = new Point(18, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboMaNV = new ComboBox { Location = new Point(110, 76), Size = new Size(235, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Khách hàng:", Location = new Point(365, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboMaKH = new ComboBox { Location = new Point(465, 76), Size = new Size(235, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(720, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboTrangThai = new ComboBox { Location = new Point(810, 76), Size = new Size(155, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Khóa" });
            cboTrangThai.SelectedIndex = 0;

            grp.Controls.AddRange(new Control[] { txtTenDN, txtMatKhau, cboQuyen, cboMaNV, cboMaKH, cboTrangThai });

            GroupBox grpBtn = new GroupBox
            {
                Text = "Thao tác & Tìm kiếm",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 212),
                Size = new Size(992, 74),
                BackColor = Color.White
            };

            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Location = new Point(16, 24),
                Size = new Size(610, 40),
                WrapContents = false
            };

            flp.Controls.Add(TaoNut("Thêm", GiaoDienHelper.MauThanhCong, 88, BtnThem_Click));
            flp.Controls.Add(TaoNut("Sửa", GiaoDienHelper.MauChinh, 85, BtnSua_Click));
            flp.Controls.Add(TaoNut("Khóa / Mở", Color.FromArgb(109, 40, 217), 108, BtnKhoaMo_Click));
            flp.Controls.Add(TaoNut("Xóa", GiaoDienHelper.MauNguyHiem, 80, BtnXoa_Click));
            flp.Controls.Add(TaoNut("Làm mới", GiaoDienHelper.MauXamDam, 95, (s, e) => { TaiDuLieu(); LamMoi(); }));
            flp.Controls.Add(TaoNut("In danh sách", GiaoDienHelper.MauCanhBao, 115, (s, e) => _xml.TimKiemXSLT(txtTimNhanh.Text.Trim(), "TaiKhoan.xml", "XSLTTaiKhoan.xslt")));

            grpBtn.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(635, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimNhanh = new TextBox { Location = new Point(720, 28), Size = new Size(180, 28) };
            txtTimNhanh.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvTK, txtTimNhanh.Text);

            Button btnThoat = new Button { Text = "Đóng", Location = new Point(908, 24), Size = new Size(70, 36) };
            GiaoDienHelper.TrangTriNut(btnThoat, Color.FromArgb(15, 23, 42));
            btnThoat.Click += (s, e) => this.Close();

            grpBtn.Controls.AddRange(new Control[] { flp, txtTimNhanh, btnThoat });

            dgvTK = new DataGridView { Location = new Point(16, 296), Size = new Size(992, 268) };
            GiaoDienHelper.TrangTriDataGridView(dgvTK);
            dgvTK.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow r = dgvTK.Rows[e.RowIndex];
                txtTenDN.Text = r.Cells["TenDangNhap"].Value?.ToString();
                txtMatKhau.Text = r.Cells["MatKhau"].Value?.ToString();
                int q = int.TryParse(r.Cells["Quyen"].Value?.ToString(), out int v) ? v : 3;
                cboQuyen.SelectedIndex = Math.Max(0, Math.Min(2, q - 1));
                cboMaNV.SelectedValue = r.Cells["MaNV"].Value?.ToString() ?? "";
                cboMaKH.SelectedValue = r.Cells["MaKH"].Value?.ToString() ?? "";
                cboTrangThai.Text = r.Cells["TrangThai"].Value?.ToString() ?? "Hoạt động";
            };

            this.Controls.AddRange(new Control[] { grp, grpBtn, dgvTK });
        }

        private Button TaoNut(string text, Color mau, int width, EventHandler click)
        {
            Button b = new Button { Text = text, Size = new Size(width, 36), Margin = new Padding(0, 0, 7, 0) };
            GiaoDienHelper.TrangTriNut(b, mau);
            b.Click += click;
            return b;
        }

        private void NapLienKet()
        {
            DataTable dtNV = _xml.loadDataGridView("NhanVien.xml");
            DataRow emptyNV = dtNV.NewRow();
            emptyNV["MaNV"] = "";
            emptyNV["HoTen"] = "-- Không gắn NV --";
            dtNV.Rows.InsertAt(emptyNV, 0);
            cboMaNV.DataSource = dtNV;
            cboMaNV.DisplayMember = "HoTen";
            cboMaNV.ValueMember = "MaNV";

            DataTable dtKH = _xml.loadDataGridView("KhachHang.xml");
            DataRow emptyKH = dtKH.NewRow();
            emptyKH["MaKH"] = "";
            emptyKH["HoTen"] = "-- Không gắn KH --";
            dtKH.Rows.InsertAt(emptyKH, 0);
            cboMaKH.DataSource = dtKH;
            cboMaKH.DisplayMember = "HoTen";
            cboMaKH.ValueMember = "MaKH";

            CapNhatKhoaLienKet();
        }

        private void CapNhatKhoaLienKet()
        {
            int q = cboQuyen.SelectedIndex + 1;
            if (q == 3)
            {
                cboMaNV.SelectedValue = "";
                cboMaNV.Enabled = false;
                cboMaKH.Enabled = true;
            }
            else
            {
                cboMaKH.SelectedValue = "";
                cboMaKH.Enabled = false;
                cboMaNV.Enabled = true;
            }
        }

        private void TaiDuLieu()
        {
            dgvTK.DataSource = _xml.loadDataGridView("TaiKhoan.xml");
            if (dgvTK.Columns.Contains("TenDangNhap")) dgvTK.Columns["TenDangNhap"].HeaderText = "Tài Khoản";
            if (dgvTK.Columns.Contains("MatKhau")) dgvTK.Columns["MatKhau"].HeaderText = "Mật Khẩu";
            if (dgvTK.Columns.Contains("Quyen")) dgvTK.Columns["Quyen"].HeaderText = "Vai Trò (1:QL, 2:NV, 3:KH)";
            if (dgvTK.Columns.Contains("MaNV")) dgvTK.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvTK.Columns.Contains("MaKH")) dgvTK.Columns["MaKH"].HeaderText = "Mã KH";
            if (dgvTK.Columns.Contains("TrangThai")) dgvTK.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (txtTimNhanh != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvTK, txtTimNhanh.Text);
        }

        private void LamMoi()
        {
            txtTenDN.Text = "";
            txtMatKhau.Text = "";
            cboQuyen.SelectedIndex = 1;
            cboTrangThai.SelectedIndex = 0;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tk = txtTenDN.Text.Trim();
            string mk = txtMatKhau.Text.Trim();
            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu!");
                return;
            }
            if (_xml.KiemTra("TaiKhoan.xml", "TenDangNhap", tk))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!");
                return;
            }
            int q = cboQuyen.SelectedIndex + 1;
            _xml.ThemBanGhi("TaiKhoan.xml", "TaiKhoan", new Dictionary<string, string>
            {
                ["TenDangNhap"] = tk,
                ["MatKhau"] = mk,
                ["Quyen"] = q.ToString(),
                ["MaNV"] = q == 3 ? "" : (cboMaNV.SelectedValue?.ToString() ?? ""),
                ["MaKH"] = q == 3 ? (cboMaKH.SelectedValue?.ToString() ?? "") : "",
                ["TrangThai"] = cboTrangThai.Text
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            LamMoi();
            MessageBox.Show("Đã thêm tài khoản " + tk + " thành công!");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string tk = txtTenDN.Text.Trim();
            if (!_xml.KiemTra("TaiKhoan.xml", "TenDangNhap", tk))
            {
                MessageBox.Show("Vui lòng chọn tài khoản dưới bảng để sửa!");
                return;
            }
            int q = cboQuyen.SelectedIndex + 1;
            _xml.SuaBanGhi("TaiKhoan.xml", $"TaiKhoan[TenDangNhap='{tk}']", "TaiKhoan", new Dictionary<string, string>
            {
                ["TenDangNhap"] = tk,
                ["MatKhau"] = txtMatKhau.Text.Trim(),
                ["Quyen"] = q.ToString(),
                ["MaNV"] = q == 3 ? "" : (cboMaNV.SelectedValue?.ToString() ?? ""),
                ["MaKH"] = q == 3 ? (cboMaKH.SelectedValue?.ToString() ?? "") : "",
                ["TrangThai"] = cboTrangThai.Text
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            MessageBox.Show("Đã cập nhật tài khoản " + tk + " thành công!");
        }

        private void BtnKhoaMo_Click(object sender, EventArgs e)
        {
            string tk = txtTenDN.Text.Trim();
            if (string.Equals(tk, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không được khóa tài khoản Quản lý gốc (admin)!");
                return;
            }
            if (!_xml.KiemTra("TaiKhoan.xml", "TenDangNhap", tk)) return;
            cboTrangThai.Text = cboTrangThai.Text == "Hoạt động" ? "Khóa" : "Hoạt động";
            BtnSua_Click(sender, e);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string tk = txtTenDN.Text.Trim();
            if (string.Equals(tk, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa tài khoản admin gốc!");
                return;
            }
            if (!_xml.KiemTra("TaiKhoan.xml", "TenDangNhap", tk)) return;
            if (MessageBox.Show("Xác nhận xóa tài khoản " + tk + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _xml.Xoa("TaiKhoan.xml", $"TaiKhoan[TenDangNhap='{tk}']");
                _xml.ThuDongBoNgamVeSQL();
                TaiDuLieu();
                LamMoi();
            }
        }
    }
}
