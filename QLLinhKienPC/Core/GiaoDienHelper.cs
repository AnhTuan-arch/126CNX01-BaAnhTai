using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLLinhKienPC.Core
{
    public static class GiaoDienHelper
    {
        public static readonly Color MauNenForm = Color.FromArgb(241, 245, 249);
        public static readonly Color MauThe = Color.White;
        public static readonly Color MauHeader = Color.FromArgb(15, 23, 42);
        public static readonly Color MauChinh = Color.FromArgb(2, 132, 199);
        public static readonly Color MauThanhCong = Color.FromArgb(5, 150, 105);
        public static readonly Color MauCanhBao = Color.FromArgb(217, 119, 6);
        public static readonly Color MauNguyHiem = Color.FromArgb(220, 38, 38);
        public static readonly Color MauXamDam = Color.FromArgb(71, 85, 105);

        public static readonly Font FontTieuDeForm = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font FontNhom = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontThuong = new Font("Segoe UI", 9.75F, FontStyle.Regular);
        public static readonly Font FontDam = new Font("Segoe UI", 9.75F, FontStyle.Bold);

        public static void TrangTriForm(Form frm, string tieuDe)
        {
            frm.Text = tieuDe + " — Cửa Hàng Linh Kiện PC Ba Anh Tài";
            frm.BackColor = MauNenForm;
            frm.Font = FontThuong;
            frm.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Panel TaoHeaderBanner(string tieuDe, string moTaPhu)
        {
            Panel pnl = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = MauHeader,
                Padding = new Padding(18, 8, 18, 8)
            };

            Label lblTitle = new Label
            {
                Text = tieuDe.ToUpperInvariant(),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                UseMnemonic = false,
                Location = new Point(18, 9)
            };

            Label lblSub = new Label
            {
                Text = moTaPhu,
                ForeColor = Color.FromArgb(186, 230, 253),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = true,
                UseMnemonic = false,
                Location = new Point(19, 36)
            };

            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblSub);
            return pnl;
        }

        public static void TrangTriNut(Button btn, Color mauNen, Color? mauChu = null)
        {
            btn.BackColor = mauNen;
            btn.ForeColor = mauChu ?? Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontDam;
            btn.Cursor = Cursors.Hand;
            btn.UseMnemonic = false;
            if (btn.Height < 34) btn.Height = 35;
        }

        public static void TrangTriDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = MauHeader,
                ForeColor = Color.White,
                SelectionBackColor = MauHeader,
                SelectionForeColor = Color.White,
                Font = FontDam,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(5, 0, 5, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = FontThuong,
                SelectionBackColor = Color.FromArgb(224, 242, 254),
                SelectionForeColor = Color.FromArgb(3, 105, 161),
                Padding = new Padding(5, 0, 5, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(15, 23, 42),
                SelectionBackColor = Color.FromArgb(224, 242, 254),
                SelectionForeColor = Color.FromArgb(3, 105, 161),
                Padding = new Padding(5, 0, 5, 0)
            };
        }

        public static void DinhDangCotTienTe(DataGridView dgv, params string[] tenCots)
        {
            foreach (string c in tenCots)
            {
                if (dgv.Columns.Contains(c))
                {
                    dgv.Columns[c].DefaultCellStyle.Format = "N0";
                    dgv.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        /// <summary>
        /// Lọc dữ liệu theo thời gian thực ngay khi gõ từng ký tự trên mọi cột của DataTable
        /// </summary>
        public static void LocTheoKyTuThoiGianThuc(DataGridView dgv, string tuKhoa, string dieuKienPhu = "")
        {
            if (!(dgv.DataSource is DataTable dt)) return;
            string kw = (tuKhoa ?? "").Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");

            string bieuThucTim = "";
            if (!string.IsNullOrEmpty(kw) && dt.Columns.Count > 0)
            {
                var ds = new System.Collections.Generic.List<string>();
                foreach (DataColumn col in dt.Columns)
                {
                    ds.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{kw}%'");
                }
                bieuThucTim = "(" + string.Join(" OR ", ds) + ")";
            }

            if (!string.IsNullOrEmpty(dieuKienPhu) && !string.IsNullOrEmpty(bieuThucTim))
                dt.DefaultView.RowFilter = dieuKienPhu + " AND " + bieuThucTim;
            else if (!string.IsNullOrEmpty(dieuKienPhu))
                dt.DefaultView.RowFilter = dieuKienPhu;
            else
                dt.DefaultView.RowFilter = bieuThucTim;
        }
    }
}
