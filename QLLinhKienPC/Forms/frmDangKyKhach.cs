using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmDangKyKhach : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtTenDN, txtMatKhau, txtNhapLaiMK, txtHoTen, txtSDT, txtEmail, txtDiaChi;
        public string TaiKhoanVuaTao { get; private set; } = "";

        public frmDangKyKhach()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Đăng Ký Tài Khoản Khách Hàng");
            this.Size = new Size(520, 520);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "ĐĂNG KÝ KHÁCH HÀNG MỚI",
                "Tạo tài khoản để xem linh kiện, tự Build PC và gửi đơn đặt hàng"));

            Panel pnl = new Panel
            {
                Location = new Point(20, 76),
                Size = new Size(465, 385),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            int y = 18;
            txtHoTen = TaoDongNhap(pnl, "Họ và tên (*):", ref y);
            txtSDT = TaoDongNhap(pnl, "Số điện thoại (*):", ref y);
            txtEmail = TaoDongNhap(pnl, "Email:", ref y);
            txtDiaChi = TaoDongNhap(pnl, "Địa chỉ giao hàng (*):", ref y);
            txtTenDN = TaoDongNhap(pnl, "Tên đăng nhập (*):", ref y);
            txtMatKhau = TaoDongNhap(pnl, "Mật khẩu (*):", ref y, true);
            txtNhapLaiMK = TaoDongNhap(pnl, "Nhập lại mật khẩu (*):", ref y, true);

            Button btnDangKy = new Button { Text = "Đăng Ký Ngay", Location = new Point(155, y + 12), Size = new Size(145, 38) };
            GiaoDienHelper.TrangTriNut(btnDangKy, GiaoDienHelper.MauThanhCong);
            btnDangKy.Click += BtnDangKy_Click;

            Button btnDong = new Button { Text = "Hủy Bỏ", Location = new Point(312, y + 12), Size = new Size(120, 38) };
            GiaoDienHelper.TrangTriNut(btnDong, GiaoDienHelper.MauXamDam);
            btnDong.Click += (s, e) => this.Close();

            pnl.Controls.Add(btnDangKy);
            pnl.Controls.Add(btnDong);
            this.Controls.Add(pnl);
        }

        private TextBox TaoDongNhap(Panel cha, string nhan, ref int y, bool laMatKhau = false)
        {
            Label lbl = new Label
            {
                Text = nhan,
                Location = new Point(18, y + 4),
                AutoSize = true,
                Font = GiaoDienHelper.FontDam
            };
            TextBox txt = new TextBox
            {
                Location = new Point(175, y),
                Size = new Size(258, 27),
                UseSystemPasswordChar = laMatKhau
            };
            cha.Controls.Add(lbl);
            cha.Controls.Add(txt);
            y += 42;
            return txt;
        }

        private void BtnDangKy_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string tenDN = txtTenDN.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) ||
                string.IsNullOrEmpty(diaChi) || string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường bắt buộc (*)!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!", "Kiểm tra SĐT",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mk != txtNhapLaiMK.Text.Trim())
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Kiểm tra mật khẩu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_xml.KiemTra("TaiKhoan.xml", "TenDangNhap", tenDN))
            {
                MessageBox.Show("Tên đăng nhập này đã tồn tại! Vui lòng chọn tên khác.", "Trùng tài khoản",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_xml.KiemTra("KhachHang.xml", "SDT", sdt))
            {
                MessageBox.Show("Số điện thoại này đã được đăng ký!", "Trùng số điện thoại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKHMoi = _xml.TaoMaTuDong("KH", "KhachHang.xml", "MaKH");

            _xml.ThemBanGhi("KhachHang.xml", "KhachHang", new Dictionary<string, string>
            {
                ["MaKH"] = maKHMoi,
                ["HoTen"] = hoTen,
                ["SDT"] = sdt,
                ["Email"] = email,
                ["DiaChi"] = diaChi
            });

            _xml.ThemBanGhi("TaiKhoan.xml", "TaiKhoan", new Dictionary<string, string>
            {
                ["TenDangNhap"] = tenDN,
                ["MatKhau"] = mk,
                ["Quyen"] = "3",
                ["MaNV"] = "",
                ["MaKH"] = maKHMoi,
                ["TrangThai"] = "Hoạt động"
            });

            _xml.ThuDongBoNgamVeSQL();

            TaiKhoanVuaTao = tenDN;
            MessageBox.Show($"Đăng ký thành công khách hàng {hoTen} (Mã: {maKHMoi})!\nBạn có thể đăng nhập ngay bây giờ.",
                "Đăng ký thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
