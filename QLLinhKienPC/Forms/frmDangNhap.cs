using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmDangNhap : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtTaiKhoan;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Đăng Nhập");
            this.Size = new Size(550, 440);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "CỬA HÀNG LINH KIỆN MÁY TÍNH BA ANH TÀI",
                "Quản lý bán hàng, kho linh kiện và đặt mua cấu hình máy tính"));

            GroupBox grpLogin = new GroupBox
            {
                Text = "Thông tin đăng nhập",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(24, 78),
                Size = new Size(486, 200),
                BackColor = Color.White
            };

            Label lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(26, 40), AutoSize = true, Font = GiaoDienHelper.FontDam };
            txtTaiKhoan = new TextBox { Location = new Point(160, 36), Size = new Size(295, 28), Font = GiaoDienHelper.FontThuong, Text = "admin" };

            Label lblPass = new Label { Text = "Mật khẩu:", Location = new Point(26, 86), AutoSize = true, Font = GiaoDienHelper.FontDam };
            txtMatKhau = new TextBox { Location = new Point(160, 82), Size = new Size(295, 28), Font = GiaoDienHelper.FontThuong, UseSystemPasswordChar = true, Text = "Abc123" };

            chkHienMatKhau = new CheckBox { Text = "Hiện mật khẩu", Location = new Point(160, 114), AutoSize = true, Font = GiaoDienHelper.FontThuong };
            chkHienMatKhau.CheckedChanged += (s, e) => txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;

            Button btnDangNhap = new Button { Text = "Đăng nhập", Location = new Point(75, 148), Size = new Size(125, 38) };
            GiaoDienHelper.TrangTriNut(btnDangNhap, GiaoDienHelper.MauChinh);
            btnDangNhap.Click += BtnDangNhap_Click;

            Button btnDangKy = new Button { Text = "Đăng ký", Location = new Point(210, 148), Size = new Size(130, 38) };
            GiaoDienHelper.TrangTriNut(btnDangKy, GiaoDienHelper.MauThanhCong);
            btnDangKy.Click += BtnDangKy_Click;

            Button btnThoat = new Button { Text = "Thoát", Location = new Point(350, 148), Size = new Size(105, 38) };
            GiaoDienHelper.TrangTriNut(btnThoat, GiaoDienHelper.MauNguyHiem);
            btnThoat.Click += (s, e) => Application.Exit();

            grpLogin.Controls.AddRange(new Control[] { lblUser, txtTaiKhoan, lblPass, txtMatKhau, chkHienMatKhau, btnDangNhap, btnDangKy, btnThoat });

            GroupBox grpQuick = new GroupBox
            {
                Text = "Chọn nhanh tài khoản dùng thử",
                Font = GiaoDienHelper.FontDam,
                Location = new Point(24, 290),
                Size = new Size(486, 90),
                BackColor = Color.White
            };

            Button btnDemoAdmin = new Button { Text = "Quản lý (admin)", Location = new Point(16, 32), Size = new Size(142, 38) };
            GiaoDienHelper.TrangTriNut(btnDemoAdmin, Color.FromArgb(15, 23, 42));
            btnDemoAdmin.Click += (s, e) => DienNhanh("admin", "Abc123");

            Button btnDemoNV = new Button { Text = "Nhân viên (nhanvien)", Location = new Point(168, 32), Size = new Size(156, 38) };
            GiaoDienHelper.TrangTriNut(btnDemoNV, Color.FromArgb(3, 105, 161));
            btnDemoNV.Click += (s, e) => DienNhanh("nhanvien", "Nv1234");

            Button btnDemoKH = new Button { Text = "Khách hàng (minhanh)", Location = new Point(334, 32), Size = new Size(136, 38) };
            GiaoDienHelper.TrangTriNut(btnDemoKH, Color.FromArgb(217, 119, 6));
            btnDemoKH.Click += (s, e) => DienNhanh("minhanh", "1234");

            grpQuick.Controls.AddRange(new Control[] { btnDemoAdmin, btnDemoNV, btnDemoKH });

            this.Controls.Add(grpLogin);
            this.Controls.Add(grpQuick);
            this.AcceptButton = btnDangNhap;
        }

        private void DienNhanh(string tk, string mk)
        {
            txtTaiKhoan.Text = tk;
            txtMatKhau.Text = mk;
        }

        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            using (frmDangKyKhach frm = new frmDangKyKhach())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(frm.TaiKhoanVuaTao))
                {
                    txtTaiKhoan.Text = frm.TaiKhoanVuaTao;
                    txtMatKhau.Text = "";
                    txtMatKhau.Focus();
                }
            }
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            string tk = txtTaiKhoan.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = _xml.loadDataGridView("TaiKhoan.xml");
            DataRow khop = null;
            foreach (DataRow r in dt.Rows)
            {
                if (string.Equals(r["TenDangNhap"].ToString().Trim(), tk, StringComparison.OrdinalIgnoreCase) &&
                    r["MatKhau"].ToString().Trim() == mk)
                {
                    khop = r;
                    break;
                }
            }

            if (khop == null)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng nhập thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string trangThai = khop["TrangThai"]?.ToString().Trim() ?? "Hoạt động";
            if (string.Equals(trangThai, "Khóa", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tài khoản này đang tạm khóa. Vui lòng liên hệ Quản lý!", "Tài khoản bị khóa",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            int quyen = int.TryParse(khop["Quyen"].ToString(), out int q) ? q : 3;
            string maNV = khop["MaNV"]?.ToString().Trim() ?? "";
            string maKH = khop["MaKH"]?.ToString().Trim() ?? "";

            PhienDangNhap.TenDangNhap = khop["TenDangNhap"].ToString().Trim();
            PhienDangNhap.Quyen = quyen;
            PhienDangNhap.MaNV = maNV;
            PhienDangNhap.MaKH = maKH;

            if (quyen == 1 || quyen == 2)
            {
                string hoTenNV = _xml.LayGiaTri("NhanVien.xml", "MaNV", maNV, "HoTen");
                PhienDangNhap.HoTen = string.IsNullOrEmpty(hoTenNV) ? PhienDangNhap.TenDangNhap : hoTenNV;

                this.Hide();
                using (frmMain main = new frmMain())
                {
                    main.ShowDialog();
                }
                PhienDangNhap.DangXuat();
                this.Show();
            }
            else
            {
                string hoTenKH = _xml.LayGiaTri("KhachHang.xml", "MaKH", maKH, "HoTen");
                PhienDangNhap.HoTen = string.IsNullOrEmpty(hoTenKH) ? PhienDangNhap.TenDangNhap : hoTenKH;

                this.Hide();
                using (frmKhachHangDatHang frmKH = new frmKhachHangDatHang(cheDoXemThuTuAdmin: false))
                {
                    frmKH.ShowDialog();
                }
                PhienDangNhap.DangXuat();
                this.Show();
            }
        }
    }
}
