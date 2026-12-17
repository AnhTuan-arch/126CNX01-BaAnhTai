using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyNhanVien : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtMaNV, txtHoTen, txtSDT, txtDiaChi, txtTimNhanh;
        private ComboBox cboGioiTinh, cboChucVu;
        private DataGridView dgvNV;

        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            TaiDuLieu();
            LamMoi();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Nhân Viên");
            this.Size = new Size(1020, 620);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ NHÂN VIÊN CỬA HÀNG",
                "Quản lý hồ sơ nhân sự và tìm kiếm tức thời theo từng ký tự"));

            GroupBox grp = new GroupBox
            {
                Text = "Thông tin Nhân viên",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 72),
                Size = new Size(972, 132),
                BackColor = Color.White
            };

            grp.Controls.Add(new Label { Text = "Mã NV:", Location = new Point(18, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaNV = new TextBox { Location = new Point(105, 28), Size = new Size(110, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grp.Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(235, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtHoTen = new TextBox { Location = new Point(320, 28), Size = new Size(295, 27) };

            grp.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(640, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboGioiTinh = new ComboBox { Location = new Point(720, 28), Size = new Size(110, 27), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;

            grp.Controls.Add(new Label { Text = "Điện thoại:", Location = new Point(18, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtSDT = new TextBox { Location = new Point(105, 76), Size = new Size(155, 27) };

            grp.Controls.Add(new Label { Text = "Chức vụ:", Location = new Point(280, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboChucVu = new ComboBox { Location = new Point(360, 76), Size = new Size(255, 27), DropDownStyle = ComboBoxStyle.DropDown };
            cboChucVu.Items.AddRange(new object[] { "Quản lý cửa hàng", "Nhân viên bán hàng", "Nhân viên kỹ thuật & Kho", "Kế toán bán hàng" });
            cboChucVu.SelectedIndex = 1;

            grp.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(640, 80), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtDiaChi = new TextBox { Location = new Point(720, 76), Size = new Size(230, 27) };

            grp.Controls.AddRange(new Control[] { txtMaNV, txtHoTen, cboGioiTinh, txtSDT, cboChucVu, txtDiaChi });

            GroupBox grpBtn = new GroupBox
            {
                Text = "Thao tác & Tìm kiếm",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 212),
                Size = new Size(972, 74),
                BackColor = Color.White
            };

            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Location = new Point(16, 24),
                Size = new Size(540, 40),
                WrapContents = false
            };

            flp.Controls.Add(TaoNut("Thêm", GiaoDienHelper.MauThanhCong, 95, BtnThem_Click));
            flp.Controls.Add(TaoNut("Sửa", GiaoDienHelper.MauChinh, 90, BtnSua_Click));
            flp.Controls.Add(TaoNut("Xóa", GiaoDienHelper.MauNguyHiem, 90, BtnXoa_Click));
            flp.Controls.Add(TaoNut("Làm mới", GiaoDienHelper.MauXamDam, 98, (s, e) => { TaiDuLieu(); LamMoi(); }));
            flp.Controls.Add(TaoNut("In danh sách", GiaoDienHelper.MauCanhBao, 120, (s, e) => _xml.TimKiemXSLT(txtTimNhanh.Text.Trim(), "NhanVien.xml", "XSLTNhanVien.xslt")));

            grpBtn.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(575, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimNhanh = new TextBox { Location = new Point(662, 28), Size = new Size(205, 28) };
            txtTimNhanh.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvNV, txtTimNhanh.Text);

            Button btnThoat = new Button { Text = "Đóng", Location = new Point(878, 24), Size = new Size(78, 36) };
            GiaoDienHelper.TrangTriNut(btnThoat, Color.FromArgb(15, 23, 42));
            btnThoat.Click += (s, e) => this.Close();

            grpBtn.Controls.AddRange(new Control[] { flp, txtTimNhanh, btnThoat });

            dgvNV = new DataGridView { Location = new Point(16, 296), Size = new Size(972, 268) };
            GiaoDienHelper.TrangTriDataGridView(dgvNV);
            dgvNV.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow r = dgvNV.Rows[e.RowIndex];
                txtMaNV.Text = r.Cells["MaNV"].Value?.ToString();
                txtHoTen.Text = r.Cells["HoTen"].Value?.ToString();
                cboGioiTinh.Text = r.Cells["GioiTinh"].Value?.ToString();
                txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = r.Cells["SDTNV"].Value?.ToString();
                cboChucVu.Text = r.Cells["ChucVu"].Value?.ToString();
            };

            this.Controls.AddRange(new Control[] { grp, grpBtn, dgvNV });
        }

        private Button TaoNut(string text, Color mau, int width, EventHandler click)
        {
            Button b = new Button { Text = text, Size = new Size(width, 36), Margin = new Padding(0, 0, 8, 0) };
            GiaoDienHelper.TrangTriNut(b, mau);
            b.Click += click;
            return b;
        }

        private void TaiDuLieu()
        {
            dgvNV.DataSource = _xml.loadDataGridView("NhanVien.xml");
            if (dgvNV.Columns.Contains("MaNV")) { dgvNV.Columns["MaNV"].HeaderText = "Mã NV"; dgvNV.Columns["MaNV"].FillWeight = 65; }
            if (dgvNV.Columns.Contains("HoTen")) { dgvNV.Columns["HoTen"].HeaderText = "Họ và Tên"; dgvNV.Columns["HoTen"].FillWeight = 140; }
            if (dgvNV.Columns.Contains("GioiTinh")) { dgvNV.Columns["GioiTinh"].HeaderText = "Giới Tính"; dgvNV.Columns["GioiTinh"].FillWeight = 65; }
            if (dgvNV.Columns.Contains("DiaChi")) { dgvNV.Columns["DiaChi"].HeaderText = "Địa Chỉ"; dgvNV.Columns["DiaChi"].FillWeight = 180; }
            if (dgvNV.Columns.Contains("SDTNV")) { dgvNV.Columns["SDTNV"].HeaderText = "Điện Thoại"; dgvNV.Columns["SDTNV"].FillWeight = 95; }
            if (dgvNV.Columns.Contains("ChucVu")) { dgvNV.Columns["ChucVu"].HeaderText = "Chức Vụ"; dgvNV.Columns["ChucVu"].FillWeight = 135; }
            if (txtTimNhanh != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvNV, txtTimNhanh.Text);
        }

        private void LamMoi()
        {
            txtMaNV.Text = _xml.TaoMaTuDong("NV", "NhanVien.xml", "MaNV");
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            cboGioiTinh.SelectedIndex = 0;
            cboChucVu.SelectedIndex = 1;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, SĐT và Địa chỉ nhân viên!");
                return;
            }
            string ma = _xml.TaoMaTuDong("NV", "NhanVien.xml", "MaNV");
            _xml.ThemBanGhi("NhanVien.xml", "NhanVien", new Dictionary<string, string>
            {
                ["MaNV"] = ma,
                ["HoTen"] = txtHoTen.Text.Trim(),
                ["GioiTinh"] = cboGioiTinh.Text,
                ["DiaChi"] = txtDiaChi.Text.Trim(),
                ["SDTNV"] = txtSDT.Text.Trim(),
                ["ChucVu"] = cboChucVu.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            LamMoi();
            MessageBox.Show("Đã thêm nhân viên " + ma + " thành công!");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (!_xml.KiemTra("NhanVien.xml", "MaNV", ma))
            {
                MessageBox.Show("Vui lòng chọn nhân viên dưới bảng để sửa!");
                return;
            }
            _xml.SuaBanGhi("NhanVien.xml", $"NhanVien[MaNV='{ma}']", "NhanVien", new Dictionary<string, string>
            {
                ["MaNV"] = ma,
                ["HoTen"] = txtHoTen.Text.Trim(),
                ["GioiTinh"] = cboGioiTinh.Text,
                ["DiaChi"] = txtDiaChi.Text.Trim(),
                ["SDTNV"] = txtSDT.Text.Trim(),
                ["ChucVu"] = cboChucVu.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            MessageBox.Show("Đã cập nhật nhân viên " + ma + " thành công!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNV.Text.Trim();
            if (!_xml.KiemTra("NhanVien.xml", "MaNV", ma)) return;
            if (_xml.KiemTra("HoaDon.xml", "MaNV", ma) || _xml.KiemTra("PhieuNhap.xml", "MaNV", ma) || _xml.KiemTra("TaiKhoan.xml", "MaNV", ma))
            {
                MessageBox.Show("Không thể xóa nhân viên đang gắn với Tài khoản, Hóa đơn hoặc Phiếu nhập kho!", "Ràng buộc dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Xác nhận xóa nhân viên " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _xml.Xoa("NhanVien.xml", $"NhanVien[MaNV='{ma}']");
                _xml.ThuDongBoNgamVeSQL();
                TaiDuLieu();
                LamMoi();
            }
        }
    }
}
