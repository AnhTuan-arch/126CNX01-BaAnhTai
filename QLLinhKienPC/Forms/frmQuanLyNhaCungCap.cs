using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyNhaCungCap : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtMaNCC, txtTenNCC, txtSDT, txtEmail, txtDiaChi, txtTimNhanh;
        private DataGridView dgvNCC;

        public frmQuanLyNhaCungCap()
        {
            InitializeComponent();
            TaiDuLieu();
            LamMoi();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Nhà Cung Cấp");
            this.Size = new Size(1020, 620);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ NHÀ CUNG CẤP & ĐỐI TÁC PHÂN PHỐI",
                "Quản lý thông tin nhà phân phối chính hãng và tra cứu tức thời theo ký tự"));

            GroupBox grp = new GroupBox
            {
                Text = "Thông tin Nhà cung cấp",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 72),
                Size = new Size(972, 130),
                BackColor = Color.White
            };

            grp.Controls.Add(new Label { Text = "Mã NCC:", Location = new Point(18, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaNCC = new TextBox { Location = new Point(115, 28), Size = new Size(125, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grp.Controls.Add(new Label { Text = "Tên Nhà CC:", Location = new Point(265, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTenNCC = new TextBox { Location = new Point(370, 28), Size = new Size(575, 27) };

            grp.Controls.Add(new Label { Text = "Điện thoại:", Location = new Point(18, 78), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtSDT = new TextBox { Location = new Point(115, 74), Size = new Size(165, 27) };

            grp.Controls.Add(new Label { Text = "Email:", Location = new Point(300, 78), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtEmail = new TextBox { Location = new Point(360, 74), Size = new Size(210, 27) };

            grp.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(590, 78), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtDiaChi = new TextBox { Location = new Point(660, 74), Size = new Size(285, 27) };

            grp.Controls.AddRange(new Control[] { txtMaNCC, txtTenNCC, txtSDT, txtEmail, txtDiaChi });

            GroupBox grpBtn = new GroupBox
            {
                Text = "Thao tác & Tìm kiếm",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 210),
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
            if (PhienDangNhap.LaAdmin)
            {
                flp.Controls.Add(TaoNut("Xóa", GiaoDienHelper.MauNguyHiem, 90, BtnXoa_Click));
            }
            flp.Controls.Add(TaoNut("Làm mới", GiaoDienHelper.MauXamDam, 98, (s, e) => { TaiDuLieu(); LamMoi(); }));
            flp.Controls.Add(TaoNut("In danh sách", GiaoDienHelper.MauCanhBao, 120, (s, e) => _xml.TimKiemXSLT(txtTimNhanh.Text.Trim(), "NhaCungCap.xml", "XSLTNhaCungCap.xslt")));

            grpBtn.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(575, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimNhanh = new TextBox { Location = new Point(662, 28), Size = new Size(205, 28) };
            txtTimNhanh.TextChanged += (s, e) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvNCC, txtTimNhanh.Text);

            Button btnThoat = new Button { Text = "Đóng", Location = new Point(878, 24), Size = new Size(78, 36) };
            GiaoDienHelper.TrangTriNut(btnThoat, Color.FromArgb(15, 23, 42));
            btnThoat.Click += (s, e) => this.Close();

            grpBtn.Controls.AddRange(new Control[] { flp, txtTimNhanh, btnThoat });

            dgvNCC = new DataGridView { Location = new Point(16, 294), Size = new Size(972, 270) };
            GiaoDienHelper.TrangTriDataGridView(dgvNCC);
            dgvNCC.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow r = dgvNCC.Rows[e.RowIndex];
                txtMaNCC.Text = r.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = r.Cells["TenNCC"].Value?.ToString();
                txtSDT.Text = r.Cells["SDT"].Value?.ToString();
                txtEmail.Text = r.Cells["Email"].Value?.ToString();
                txtDiaChi.Text = r.Cells["DiaChi"].Value?.ToString();
            };

            this.Controls.AddRange(new Control[] { grp, grpBtn, dgvNCC });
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
            dgvNCC.DataSource = _xml.loadDataGridView("NhaCungCap.xml");
            if (dgvNCC.Columns.Contains("MaNCC")) { dgvNCC.Columns["MaNCC"].HeaderText = "Mã NCC"; dgvNCC.Columns["MaNCC"].FillWeight = 70; }
            if (dgvNCC.Columns.Contains("TenNCC")) { dgvNCC.Columns["TenNCC"].HeaderText = "Tên Nhà Cung Cấp"; dgvNCC.Columns["TenNCC"].FillWeight = 190; }
            if (dgvNCC.Columns.Contains("DiaChi")) { dgvNCC.Columns["DiaChi"].HeaderText = "Địa Chỉ"; dgvNCC.Columns["DiaChi"].FillWeight = 190; }
            if (dgvNCC.Columns.Contains("SDT")) { dgvNCC.Columns["SDT"].HeaderText = "Số Điện Thoại"; dgvNCC.Columns["SDT"].FillWeight = 95; }
            if (dgvNCC.Columns.Contains("Email")) { dgvNCC.Columns["Email"].HeaderText = "Email"; dgvNCC.Columns["Email"].FillWeight = 120; }
            if (txtTimNhanh != null) GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvNCC, txtTimNhanh.Text);
        }

        private void LamMoi()
        {
            txtMaNCC.Text = _xml.TaoMaTuDong("NCC", "NhaCungCap.xml", "MaNCC");
            txtTenNCC.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên nhà cung cấp, SĐT và Địa chỉ!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string ma = _xml.TaoMaTuDong("NCC", "NhaCungCap.xml", "MaNCC");
            _xml.ThemBanGhi("NhaCungCap.xml", "NhaCungCap", new Dictionary<string, string>
            {
                ["MaNCC"] = ma,
                ["TenNCC"] = txtTenNCC.Text.Trim(),
                ["DiaChi"] = txtDiaChi.Text.Trim(),
                ["SDT"] = txtSDT.Text.Trim(),
                ["Email"] = txtEmail.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            LamMoi();
            MessageBox.Show("Đã thêm Nhà cung cấp " + ma + " thành công!");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (!_xml.KiemTra("NhaCungCap.xml", "MaNCC", ma))
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp dưới bảng để sửa!");
                return;
            }
            _xml.SuaBanGhi("NhaCungCap.xml", $"NhaCungCap[MaNCC='{ma}']", "NhaCungCap", new Dictionary<string, string>
            {
                ["MaNCC"] = ma,
                ["TenNCC"] = txtTenNCC.Text.Trim(),
                ["DiaChi"] = txtDiaChi.Text.Trim(),
                ["SDT"] = txtSDT.Text.Trim(),
                ["Email"] = txtEmail.Text.Trim()
            });
            _xml.ThuDongBoNgamVeSQL();
            TaiDuLieu();
            MessageBox.Show("Đã cập nhật Nhà cung cấp " + ma + " thành công!");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (!_xml.KiemTra("NhaCungCap.xml", "MaNCC", ma)) return;
            if (_xml.KiemTra("PhieuNhap.xml", "MaNCC", ma))
            {
                MessageBox.Show("Không thể xóa Nhà cung cấp đã phát sinh phiếu nhập kho!", "Ràng buộc dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Xác nhận xóa Nhà cung cấp " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _xml.Xoa("NhaCungCap.xml", $"NhaCungCap[MaNCC='{ma}']");
                _xml.ThuDongBoNgamVeSQL();
                TaiDuLieu();
                LamMoi();
            }
        }
    }
}
