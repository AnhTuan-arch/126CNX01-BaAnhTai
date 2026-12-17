<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="MaDHChon" select="''" />

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Hóa Đơn Bán Hàng — Ba Anh Tài PC</title>
        <style>
          @font-face {
            font-family: 'Lexend';
            src: url('/fonts/lexend-vietnamese.woff2') format('woff2');
            font-weight: 100 900;
            unicode-range: U+0102-0103, U+0110-0111, U+0128-0129, U+0168-0169, U+01A0-01A1, U+01AF-01B0, U+0300-0301, U+0303-0304, U+0308-0309, U+0323, U+0329, U+1EA0-1EF9, U+20AB;
          }
          @font-face {
            font-family: 'Lexend';
            src: url('/landing-pages/inner-green-assets/lexend-latin.woff2') format('woff2');
            font-weight: 100 900;
            unicode-range: U+0000-00FF, U+0131, U+0152-0153, U+02BB-02BC, U+02C6, U+02DA, U+02DC, U+0304, U+0308, U+0329, U+2000-206F, U+20AC, U+2122, U+2191, U+2193, U+2212, U+2215, U+FEFF, U+FFFD;
          }
          * { box-sizing: border-box; margin: 0; padding: 0; }
          body {
            font-family: 'Lexend', 'Segoe UI', sans-serif;
            background: #080e1a;
            color: #0f172a;
            padding: 36px 20px;
          }
          .toolbar {
            max-width: 900px;
            margin: 0 auto 20px;
            display: flex;
            justify-content: space-between;
            align-items: center;
          }
          .btn {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 20px;
            border-radius: 999px;
            border: 1px solid rgba(56,189,248,.35);
            background: #38bdf8;
            color: #04101d;
            text-decoration: none;
            font-size: 13.5px;
            font-weight: 600;
            cursor: pointer;
          }
          .btn--ghost {
            background: rgba(15,23,42,.85);
            color: #e2e8f0;
            border-color: rgba(148,163,184,.25);
          }
          .sheet {
            max-width: 900px;
            margin: 0 auto 32px;
            background: #ffffff;
            border-radius: 24px;
            padding: 44px;
            box-shadow: 0 28px 70px rgba(0,0,0,.5);
          }
          .header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            padding-bottom: 24px;
            border-bottom: 2px solid #e2e8f0;
            margin-bottom: 24px;
          }
          .brand-tag {
            font-size: 11px;
            letter-spacing: 2px;
            text-transform: uppercase;
            color: #0284c7;
            font-weight: 600;
            margin-bottom: 6px;
          }
          .brand-title { font-size: 26px; font-weight: 600; color: #0f172a; }
          .meta { text-align: right; }
          .badge {
            display: inline-block;
            padding: 5px 14px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 600;
            margin-top: 8px;
          }
          .badge--done { background: #dcfce7; color: #166534; }
          .badge--pending { background: #e0f2fe; color: #075985; }
          .grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 24px;
          }
          .box {
            background: #f8fafc;
            border-radius: 16px;
            padding: 18px 22px;
            border: 1px solid #e2e8f0;
          }
          .box h3 {
            font-size: 11.5px;
            text-transform: uppercase;
            letter-spacing: 1.2px;
            color: #64748b;
            margin-bottom: 8px;
          }
          .box p { font-size: 13.5px; line-height: 1.65; color: #1e293b; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 24px; }
          th {
            text-align: left;
            font-size: 11.5px;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: #475569;
            padding: 12px 14px;
            background: #f1f5f9;
            border-bottom: 1px solid #cbd5e1;
          }
          td { padding: 14px; font-size: 13.5px; border-bottom: 1px solid #e2e8f0; }
          .num { text-align: right; font-variant-numeric: tabular-nums; }
          .summary { display: flex; justify-content: flex-end; }
          .total-card {
            background: #0f172a;
            color: #ffffff;
            border-radius: 16px;
            padding: 20px 26px;
            min-width: 310px;
          }
          .total-row {
            display: flex;
            justify-content: space-between;
            font-size: 13px;
            color: #94a3b8;
            margin-bottom: 8px;
          }
          .total-final {
            display: flex;
            justify-content: space-between;
            font-size: 19px;
            font-weight: 600;
            color: #38bdf8;
            padding-top: 10px;
            border-top: 1px solid rgba(255,255,255,.14);
          }
          .footer-note {
            margin-top: 28px;
            padding-top: 16px;
            border-top: 1px dashed #cbd5e1;
            font-size: 12px;
            color: #64748b;
            display: flex;
            justify-content: space-between;
          }
          @media print {
            body { background: #fff; padding: 0; }
            .toolbar { display: none; }
            .sheet { box-shadow: none; border-radius: 0; padding: 16px; }
          }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <a class="btn btn--ghost" href="/">&#8592; Quay lại Cửa hàng</a>
          <button class="btn" onclick="window.print()">In Hóa Đơn / Xuất PDF</button>
        </div>

        <xsl:for-each select="DanhSachDonHang/DonHang[$MaDHChon = '' or @MaDH = $MaDHChon]">
          <section class="sheet">
            <div class="header">
              <div>
                <p class="brand-tag">BA ANH TÀI TECH · HIGH-END PC &amp; WORKSTATION</p>
                <h1 class="brand-title">Phiếu Xuất Kho &amp; Bảo Hành Linh Kiện</h1>
                <p style="font-size:13px;color:#64748b;margin-top:4px;">Hotline kỹ thuật: 1900 6886 · Đà Nẵng &amp; Toàn Quốc</p>
              </div>
              <div class="meta">
                <p style="font-size:18px;font-weight:600;">Mã đơn: <xsl:value-of select="@MaDH" /></p>
                <p style="font-size:13px;color:#64748b;margin-top:2px;">Ngày lập: <xsl:value-of select="@NgayLap" /></p>
                <xsl:choose>
                  <xsl:when test="@TrangThai = 'Đã hoàn thành'">
                    <span class="badge badge--done"><xsl:value-of select="@TrangThai" /></span>
                  </xsl:when>
                  <xsl:otherwise>
                    <span class="badge badge--pending"><xsl:value-of select="@TrangThai" /></span>
                  </xsl:otherwise>
                </xsl:choose>
              </div>
            </div>

            <div class="grid">
              <div class="box">
                <h3>Thông tin khách hàng</h3>
                <p><strong><xsl:value-of select="KhachHang/HoTen" /></strong></p>
                <p>Điện thoại: <xsl:value-of select="KhachHang/SoDienThoai" /></p>
                <xsl:if test="string-length(KhachHang/Email) &gt; 0">
                  <p>Email: <xsl:value-of select="KhachHang/Email" /></p>
                </xsl:if>
                <p>Địa chỉ nhận hàng: <xsl:value-of select="KhachHang/DiaChi" /></p>
              </div>
              <div class="box">
                <h3>Chính sách &amp; Ghi chú đơn hàng</h3>
                <p><strong>Showroom Ba Anh Tài Tech</strong></p>
                <p>Bảo hành chính hãng 1 đổi 1 trong 30 ngày đầu nếu lỗi nhà sản xuất.</p>
                <xsl:if test="string-length(KhachHang/GhiChu) &gt; 0">
                  <p style="margin-top:6px;color:#0284c7;"><em>Ghi chú: <xsl:value-of select="KhachHang/GhiChu" /></em></p>
                </xsl:if>
              </div>
            </div>

            <table>
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Mã SP</th>
                  <th>Tên Linh Kiện PC</th>
                  <th class="num">Đơn giá</th>
                  <th class="num">SL</th>
                  <th class="num">Thành tiền</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTietDonHang/DongDonHang">
                  <tr>
                    <td><xsl:value-of select="position()" /></td>
                    <td><strong><xsl:value-of select="@MaLK" /></strong></td>
                    <td><xsl:value-of select="@TenLK" /></td>
                    <td class="num"><xsl:value-of select="format-number(@DonGia, '#,##0')" /> ₫</td>
                    <td class="num"><xsl:value-of select="@SoLuong" /></td>
                    <td class="num"><strong><xsl:value-of select="format-number(@ThanhTien, '#,##0')" /> ₫</strong></td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>

            <div class="summary">
              <div class="total-card">
                <div class="total-row">
                  <span>Số danh mục linh kiện:</span>
                  <span><xsl:value-of select="count(ChiTietDonHang/DongDonHang)" /> mục</span>
                </div>
                <div class="total-row">
                  <span>Tổng số lượng sản phẩm:</span>
                  <span><xsl:value-of select="sum(ChiTietDonHang/DongDonHang/@SoLuong)" /> sản phẩm</span>
                </div>
                <div class="total-final">
                  <span>Tổng thanh toán:</span>
                  <span><xsl:value-of select="format-number(TongTien, '#,##0')" /> ₫</span>
                </div>
              </div>
            </div>

            <div class="footer-note">
              <span>Quý khách dùng SĐT hoặc Mã đơn hàng để tra cứu Bảo hành điện tử trực tuyến trên website.</span>
              <span>Cảm ơn Quý khách đã tin chọn Ba Anh Tài Tech!</span>
            </div>
          </section>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
