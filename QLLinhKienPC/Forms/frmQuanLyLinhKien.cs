using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLLinhKienPC.Core;

namespace QLLinhKienPC.Forms
{
    public class frmQuanLyLinhKien : Form
    {
        private readonly TaoXML _xml = new TaoXML();
        private TextBox txtMaLK, txtTenLK, txtHangSX, txtThongSo, txtTimNhanh;
        private ComboBox cboLoaiLK, cboLocLoai;
        private NumericUpDown nudBaoHanh, nudSoLuong, nudDonGia;
        private DataGridView dgvLinhKien;

        public frmQuanLyLinhKien()
        {
            InitializeComponent();
            NapDanhMucLoai();
            TaiDanhSachLinhKien();
            LamMoiO();
        }

        private void InitializeComponent()
        {
            GiaoDienHelper.TrangTriForm(this, "Quản Lý Linh Kiện Máy Tính");
            this.Size = new Size(1160, 720);

            this.Controls.Add(GiaoDienHelper.TaoHeaderBanner(
                "QUẢN LÝ DANH MỤC & KHO LINH KIỆN MÁY TÍNH",
                "Tra cứu tức thời theo từng ký tự · Quản lý thông số, bảo hành, tồn kho và giá bán"));

            GroupBox grpThongTin = new GroupBox
            {
                Text = "Thông tin linh kiện",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 72),
                Size = new Size(1112, 160),
                BackColor = Color.White
            };

            grpThongTin.Controls.Add(new Label { Text = "Mã LK:", Location = new Point(18, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtMaLK = new TextBox { Location = new Point(120, 28), Size = new Size(140, 27), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            grpThongTin.Controls.Add(new Label { Text = "Nhóm LK:", Location = new Point(285, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            cboLoaiLK = new ComboBox { Location = new Point(380, 28), Size = new Size(235, 27), DropDownStyle = ComboBoxStyle.DropDownList };

            grpThongTin.Controls.Add(new Label { Text = "Hãng SX:", Location = new Point(640, 32), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtHangSX = new TextBox { Location = new Point(758, 28), Size = new Size(330, 27) };

            grpThongTin.Controls.Add(new Label { Text = "Tên linh kiện:", Location = new Point(18, 74), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTenLK = new TextBox { Location = new Point(120, 70), Size = new Size(495, 27) };

            grpThongTin.Controls.Add(new Label { Text = "Bảo hành (tháng):", Location = new Point(640, 74), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudBaoHanh = new NumericUpDown { Location = new Point(775, 70), Size = new Size(95, 27), Minimum = 0, Maximum = 120, Value = 36 };

            grpThongTin.Controls.Add(new Label { Text = "Tồn kho:", Location = new Point(892, 74), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudSoLuong = new NumericUpDown { Location = new Point(968, 70), Size = new Size(120, 27), Minimum = 0, Maximum = 100000, Value = 10 };

            grpThongTin.Controls.Add(new Label { Text = "Thông số:", Location = new Point(18, 116), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtThongSo = new TextBox { Location = new Point(120, 112), Size = new Size(495, 27) };

            grpThongTin.Controls.Add(new Label { Text = "Đơn giá (VNĐ):", Location = new Point(640, 116), AutoSize = true, Font = GiaoDienHelper.FontDam });
            nudDonGia = new NumericUpDown
            {
                Location = new Point(775, 112),
                Size = new Size(313, 27),
                Minimum = 0,
                Maximum = 500000000,
                Increment = 100000,
                ThousandsSeparator = true,
                Value = 1500000
            };

            grpThongTin.Controls.AddRange(new Control[] { txtMaLK, cboLoaiLK, txtHangSX, txtTenLK, nudBaoHanh, nudSoLuong, txtThongSo, nudDonGia });

            GroupBox grpChucNang = new GroupBox
            {
                Text = "Thao tác & Tìm kiếm tức thời",
                Font = GiaoDienHelper.FontNhom,
                Location = new Point(16, 240),
                Size = new Size(1112, 76),
                BackColor = Color.White
            };

            FlowLayoutPanel flpNut = new FlowLayoutPanel
            {
                Location = new Point(14, 24),
                Size = new Size(575, 42),
                WrapContents = false
            };

            // Nhân viên không có quyền Thêm/Sửa/Xóa/Quản lý nhóm linh kiện -> loại bỏ hẳn các nút này
            if (PhienDangNhap.LaAdmin)
            {
                flpNut.Controls.Add(TaoNut("Thêm", GiaoDienHelper.MauThanhCong, 88, BtnThem_Click));
                flpNut.Controls.Add(TaoNut("Sửa", GiaoDienHelper.MauChinh, 82, BtnSua_Click));
                flpNut.Controls.Add(TaoNut("Xóa", GiaoDienHelper.MauNguyHiem, 78, BtnXoa_Click));
                flpNut.Controls.Add(TaoNut("Nhóm LK", Color.FromArgb(109, 40, 217), 96, BtnQLDanhMuc_Click));
            }

            flpNut.Controls.Add(TaoNut("Làm mới", GiaoDienHelper.MauXamDam, 92, (s, e) => { TaiDanhSachLinhKien(); LamMoiO(); }));
            flpNut.Controls.Add(TaoNut("In báo cáo", GiaoDienHelper.MauCanhBao, 108, (s, e) => _xml.TimKiemXSLT(txtTimNhanh.Text.Trim(), "LinhKien.xml", "XSLTLinhKien.xslt")));

            cboLocLoai = new ComboBox { Location = new Point(598, 29), Size = new Size(165, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocLoai.SelectedIndexChanged += (s, e) => ApDungBoLoc();

            grpChucNang.Controls.Add(new Label { Text = "Tìm nhanh:", Location = new Point(774, 33), AutoSize = true, Font = GiaoDienHelper.FontDam });
            txtTimNhanh = new TextBox { Location = new Point(858, 29), Size = new Size(162, 28) };
            txtTimNhanh.TextChanged += (s, e) => ApDungBoLoc();

            Button btnThoat = new Button { Text = "Đóng", Location = new Point(1028, 25), Size = new Size(72, 36) };
            GiaoDienHelper.TrangTriNut(btnThoat, Color.FromArgb(15, 23, 42));
            btnThoat.Click += (s, e) => this.Close();

            grpChucNang.Controls.AddRange(new Control[] { flpNut, cboLocLoai, txtTimNhanh, btnThoat });

            dgvLinhKien = new DataGridView
            {
                Location = new Point(16, 326),
                Size = new Size(1112, 340)
            };
            GiaoDienHelper.TrangTriDataGridView(dgvLinhKien);
            dgvLinhKien.CellClick += DgvLinhKien_CellClick;
            dgvLinhKien.RowPrePaint += DgvLinhKien_RowPrePaint;

            this.Controls.AddRange(new Control[] { grpThongTin, grpChucNang, dgvLinhKien });
        }

        private Button TaoNut(string text, Color mau, int width, EventHandler click)
        {
            Button b = new Button { Text = text, Size = new Size(width, 36), Margin = new Padding(0, 0, 7, 0) };
            GiaoDienHelper.TrangTriNut(b, mau);
            b.Click += click;
            return b;
        }

        private void NapDanhMucLoai()
        {
            DataTable dtLoai = _xml.loadDataGridView("LoaiLinhKien.xml");
            cboLoaiLK.DataSource = dtLoai.Copy();
            cboLoaiLK.DisplayMember = "TenLoai";
            cboLoaiLK.ValueMember = "MaLoai";

            DataTable dtLoc = dtLoai.Copy();
            DataRow all = dtLoc.NewRow();
            all["MaLoai"] = "ALL";
            all["TenLoai"] = "Tất cả nhóm";
            dtLoc.Rows.InsertAt(all, 0);
            cboLocLoai.DataSource = dtLoc;
            cboLocLoai.DisplayMember = "TenLoai";
            cboLocLoai.ValueMember = "MaLoai";
        }

        private void TaiDanhSachLinhKien()
        {
            DataTable dt = _xml.loadDataGridView("LinhKien.xml");
            dgvLinhKien.DataSource = dt;

            if (dgvLinhKien.Columns.Contains("MaLK")) { dgvLinhKien.Columns["MaLK"].HeaderText = "Mã"; dgvLinhKien.Columns["MaLK"].FillWeight = 58; }
            if (dgvLinhKien.Columns.Contains("TenLK")) { dgvLinhKien.Columns["TenLK"].HeaderText = "Tên Linh Kiện"; dgvLinhKien.Columns["TenLK"].FillWeight = 225; }
            if (dgvLinhKien.Columns.Contains("MaLoai")) { dgvLinhKien.Columns["MaLoai"].HeaderText = "Nhóm"; dgvLinhKien.Columns["MaLoai"].FillWeight = 62; }
            if (dgvLinhKien.Columns.Contains("HangSX")) { dgvLinhKien.Columns["HangSX"].HeaderText = "Hãng"; dgvLinhKien.Columns["HangSX"].FillWeight = 82; }
            if (dgvLinhKien.Columns.Contains("ThongSo")) { dgvLinhKien.Columns["ThongSo"].HeaderText = "Thông Số Kỹ Thuật"; dgvLinhKien.Columns["ThongSo"].FillWeight = 205; }
            if (dgvLinhKien.Columns.Contains("BaoHanh")) { dgvLinhKien.Columns["BaoHanh"].HeaderText = "BH"; dgvLinhKien.Columns["BaoHanh"].FillWeight = 48; }
            if (dgvLinhKien.Columns.Contains("SoLuongTon")) { dgvLinhKien.Columns["SoLuongTon"].HeaderText = "Tồn"; dgvLinhKien.Columns["SoLuongTon"].FillWeight = 50; }
            if (dgvLinhKien.Columns.Contains("DonGia")) { dgvLinhKien.Columns["DonGia"].HeaderText = "Đơn Giá"; dgvLinhKien.Columns["DonGia"].FillWeight = 95; }
            GiaoDienHelper.DinhDangCotTienTe(dgvLinhKien, "DonGia");
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (cboLocLoai == null || txtTimNhanh == null) return;
            string maLoai = cboLocLoai.SelectedValue?.ToString() ?? "ALL";
            string dkPhu = maLoai != "ALL" ? $"MaLoai = '{maLoai}'" : "";
            GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgvLinhKien, txtTimNhanh.Text, dkPhu);
        }

        private void DgvLinhKien_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvLinhKien.Rows.Count) return;
            object val = dgvLinhKien.Rows[e.RowIndex].Cells["SoLuongTon"]?.Value;
            if (val != null && int.TryParse(val.ToString(), out int sl) && sl <= 5)
            {
                dgvLinhKien.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private void LamMoiO()
        {
            txtMaLK.Text = _xml.TaoMaTuDong("LK", "LinhKien.xml", "MaLK");
            txtTenLK.Text = "";
            txtHangSX.Text = "";
            txtThongSo.Text = "";
            nudBaoHanh.Value = 36;
            nudSoLuong.Value = 10;
            nudDonGia.Value = 1500000;
            if (cboLoaiLK.Items.Count > 0) cboLoaiLK.SelectedIndex = 0;
        }

        private void DgvLinhKien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvLinhKien.Rows[e.RowIndex];
            txtMaLK.Text = row.Cells["MaLK"].Value?.ToString();
            txtTenLK.Text = row.Cells["TenLK"].Value?.ToString();
            cboLoaiLK.SelectedValue = row.Cells["MaLoai"].Value?.ToString() ?? "CPU";
            txtHangSX.Text = row.Cells["HangSX"].Value?.ToString();
            txtThongSo.Text = row.Cells["ThongSo"].Value?.ToString();
            if (decimal.TryParse(row.Cells["BaoHanh"].Value?.ToString(), out decimal bh)) nudBaoHanh.Value = bh;
            if (decimal.TryParse(row.Cells["SoLuongTon"].Value?.ToString(), out decimal sl)) nudSoLuong.Value = sl;
            if (decimal.TryParse(row.Cells["DonGia"].Value?.ToString(), out decimal dg)) nudDonGia.Value = dg;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLK.Text) || string.IsNullOrWhiteSpace(txtHangSX.Text) || string.IsNullOrWhiteSpace(txtThongSo.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên linh kiện, Hãng SX và Thông số!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMoi = _xml.TaoMaTuDong("LK", "LinhKien.xml", "MaLK");
            _xml.ThemBanGhi("LinhKien.xml", "LinhKien", new Dictionary<string, string>
            {
                ["MaLK"] = maMoi,
                ["TenLK"] = txtTenLK.Text.Trim(),
                ["MaLoai"] = cboLoaiLK.SelectedValue.ToString(),
                ["HangSX"] = txtHangSX.Text.Trim(),
                ["ThongSo"] = txtThongSo.Text.Trim(),
                ["BaoHanh"] = ((int)nudBaoHanh.Value).ToString(),
                ["SoLuongTon"] = ((int)nudSoLuong.Value).ToString(),
                ["DonGia"] = ((decimal)nudDonGia.Value).ToString("0")
            });

            _xml.ThuDongBoNgamVeSQL();
            TaiDanhSachLinhKien();
            LamMoiO();
            MessageBox.Show("Đã thêm linh kiện " + maMoi + " thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaLK.Text.Trim();
            if (!_xml.KiemTra("LinhKien.xml", "MaLK", ma))
            {
                MessageBox.Show("Vui lòng chọn một linh kiện dưới bảng để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _xml.SuaBanGhi("LinhKien.xml", $"LinhKien[MaLK='{ma}']", "LinhKien", new Dictionary<string, string>
            {
                ["MaLK"] = ma,
                ["TenLK"] = txtTenLK.Text.Trim(),
                ["MaLoai"] = cboLoaiLK.SelectedValue.ToString(),
                ["HangSX"] = txtHangSX.Text.Trim(),
                ["ThongSo"] = txtThongSo.Text.Trim(),
                ["BaoHanh"] = ((int)nudBaoHanh.Value).ToString(),
                ["SoLuongTon"] = ((int)nudSoLuong.Value).ToString(),
                ["DonGia"] = ((decimal)nudDonGia.Value).ToString("0")
            });

            _xml.ThuDongBoNgamVeSQL();
            TaiDanhSachLinhKien();
            MessageBox.Show("Đã cập nhật linh kiện " + ma + " thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaLK.Text.Trim();
            if (!_xml.KiemTra("LinhKien.xml", "MaLK", ma))
            {
                MessageBox.Show("Vui lòng chọn linh kiện cần xóa dưới bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_xml.KiemTra("CTHoaDon.xml", "MaLK", ma) || _xml.KiemTra("CTPhieuNhap.xml", "MaLK", ma))
            {
                MessageBox.Show("Không thể xóa linh kiện đã phát sinh giao dịch mua bán hoặc nhập kho!",
                    "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa linh kiện {ma}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _xml.Xoa("LinhKien.xml", $"LinhKien[MaLK='{ma}']");
                _xml.ThuDongBoNgamVeSQL();
                TaiDanhSachLinhKien();
                LamMoiO();
            }
        }

        private void BtnQLDanhMuc_Click(object sender, EventArgs e)
        {
            using (Form dlg = new Form())
            {
                GiaoDienHelper.TrangTriForm(dlg, "Quản Lý Nhóm Linh Kiện");
                dlg.Size = new Size(740, 460);

                TextBox tMa = new TextBox { Location = new Point(85, 22), Size = new Size(95, 27) };
                TextBox tTen = new TextBox { Location = new Point(265, 22), Size = new Size(180, 27) };
                TextBox tMoTa = new TextBox { Location = new Point(510, 22), Size = new Size(195, 27) };
                TextBox tTim = new TextBox { Location = new Point(510, 65), Size = new Size(195, 27) };

                DataGridView dgv = new DataGridView { Location = new Point(16, 108), Size = new Size(689, 295) };
                GiaoDienHelper.TrangTriDataGridView(dgv);
                dgv.DataSource = _xml.loadDataGridView("LoaiLinhKien.xml");

                tTim.TextChanged += (s2, e2) => GiaoDienHelper.LocTheoKyTuThoiGianThuc(dgv, tTim.Text);

                dgv.CellClick += (s2, e2) =>
                {
                    if (e2.RowIndex < 0) return;
                    tMa.Text = dgv.Rows[e2.RowIndex].Cells["MaLoai"].Value?.ToString();
                    tTen.Text = dgv.Rows[e2.RowIndex].Cells["TenLoai"].Value?.ToString();
                    tMoTa.Text = dgv.Rows[e2.RowIndex].Cells["MoTa"].Value?.ToString();
                };

                Button bThem = new Button { Text = "Thêm", Location = new Point(16, 62), Size = new Size(95, 34) };
                GiaoDienHelper.TrangTriNut(bThem, GiaoDienHelper.MauThanhCong);
                bThem.Click += (s2, e2) =>
                {
                    string ml = tMa.Text.Trim().ToUpperInvariant();
                    if (string.IsNullOrEmpty(ml) || string.IsNullOrEmpty(tTen.Text.Trim())) return;
                    if (_xml.KiemTra("LoaiLinhKien.xml", "MaLoai", ml))
                    {
                        MessageBox.Show("Mã nhóm đã tồn tại!");
                        return;
                    }
                    _xml.ThemBanGhi("LoaiLinhKien.xml", "LoaiLinhKien", new Dictionary<string, string>
                    {
                        ["MaLoai"] = ml,
                        ["TenLoai"] = tTen.Text.Trim(),
                        ["MoTa"] = tMoTa.Text.Trim()
                    });
                    _xml.ThuDongBoNgamVeSQL();
                    dgv.DataSource = _xml.loadDataGridView("LoaiLinhKien.xml");
                    NapDanhMucLoai();
                };

                Button bSua = new Button { Text = "Sửa", Location = new Point(120, 62), Size = new Size(95, 34) };
                GiaoDienHelper.TrangTriNut(bSua, GiaoDienHelper.MauChinh);
                bSua.Click += (s2, e2) =>
                {
                    string ml = tMa.Text.Trim().ToUpperInvariant();
                    if (!_xml.KiemTra("LoaiLinhKien.xml", "MaLoai", ml)) return;
                    _xml.SuaBanGhi("LoaiLinhKien.xml", $"LoaiLinhKien[MaLoai='{ml}']", "LoaiLinhKien", new Dictionary<string, string>
                    {
                        ["MaLoai"] = ml,
                        ["TenLoai"] = tTen.Text.Trim(),
                        ["MoTa"] = tMoTa.Text.Trim()
                    });
                    _xml.ThuDongBoNgamVeSQL();
                    dgv.DataSource = _xml.loadDataGridView("LoaiLinhKien.xml");
                    NapDanhMucLoai();
                };

                Button bIn = new Button { Text = "In báo cáo", Location = new Point(224, 62), Size = new Size(125, 34) };
                GiaoDienHelper.TrangTriNut(bIn, GiaoDienHelper.MauCanhBao);
                bIn.Click += (s2, e2) => _xml.TimKiemXSLT(tTim.Text.Trim(), "LoaiLinhKien.xml", "XSLTLoaiLinhKien.xslt");

                dlg.Controls.AddRange(new Control[]
                {
                    new Label { Text = "Mã nhóm:", Location = new Point(16, 26), AutoSize = true, Font = GiaoDienHelper.FontDam }, tMa,
                    new Label { Text = "Tên nhóm:", Location = new Point(190, 26), AutoSize = true, Font = GiaoDienHelper.FontDam }, tTen,
                    new Label { Text = "Mô tả:", Location = new Point(458, 26), AutoSize = true, Font = GiaoDienHelper.FontDam }, tMoTa,
                    bThem, bSua, bIn,
                    new Label { Text = "Tìm nhanh:", Location = new Point(425, 69), AutoSize = true, Font = GiaoDienHelper.FontDam }, tTim,
                    dgv
                });

                dlg.ShowDialog(this);
            }
        }
    }
}
