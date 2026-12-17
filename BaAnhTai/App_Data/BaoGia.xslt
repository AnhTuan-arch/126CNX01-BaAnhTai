<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="LoaiLoc" select="''" />

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Bảng Báo Giá Linh Kiện PC — Ba Anh Tài Tech</title>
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
            max-width: 1080px;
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
          .btn--ghost { background: rgba(15,23,42,.85); color: #e2e8f0; border-color: rgba(148,163,184,.25); }
          .sheet {
            max-width: 1080px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 24px;
            padding: 40px;
            box-shadow: 0 28px 70px rgba(0,0,0,.5);
          }
          .top {
            display: flex;
            justify-content: space-between;
            align-items: flex-end;
            padding-bottom: 20px;
            border-bottom: 2px solid #e2e8f0;
            margin-bottom: 22px;
          }
          h1 { font-size: 26px; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; }
          th {
            text-align: left;
            font-size: 11.5px;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: #475569;
            padding: 12px;
            background: #f1f5f9;
            border-bottom: 1px solid #cbd5e1;
          }
          td { padding: 13px 12px; font-size: 13.5px; border-bottom: 1px solid #e2e8f0; }
          .num { text-align: right; font-variant-numeric: tabular-nums; }
          .pill {
            display: inline-block;
            padding: 3px 10px;
            border-radius: 999px;
            font-size: 11px;
            font-weight: 600;
            background: #e0f2fe;
            color: #0369a1;
          }
          .stock-ok { color: #15803d; font-weight: 600; }
          .stock-low { color: #b45309; font-weight: 600; }
          .stock-out { color: #b91c1c; font-weight: 600; }
          @media print {
            body { background: #fff; padding: 0; }
            .toolbar { display: none; }
            .sheet { box-shadow: none; border-radius: 0; padding: 16px; }
          }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <a class="btn btn--ghost" href="/Products">&#8592; Quay lại Danh mục Linh kiện</a>
          <button class="btn" onclick="window.print()">In Bảng Báo Giá / Xuất PDF</button>
        </div>
        <section class="sheet">
          <div class="top">
            <div>
              <p style="font-size:11px;letter-spacing:2px;text-transform:uppercase;color:#0284c7;font-weight:600;margin-bottom:6px;">BA ANH TÀI TECH · OFFICIAL PRICE LIST</p>
              <h1>Bảng Báo Giá Linh Kiện PC Chính Hãng</h1>
            </div>
            <div style="text-align:right;font-size:13px;color:#64748b;">
              <p>Tổng sản phẩm niêm yết: <strong><xsl:value-of select="count(CuaHangPC/LinhKien[$LoaiLoc = '' or @Loai = $LoaiLoc])" /></strong> mặt hàng</p>
              <p>Giá đã bao gồm VAT &amp; chế độ bảo hành chính hãng</p>
            </div>
          </div>

          <table>
            <thead>
              <tr>
                <th>Mã SP</th>
                <th>Danh Mục</th>
                <th>Tên Linh Kiện &amp; Thông Số</th>
                <th>Thương Hiệu</th>
                <th>Bảo Hành</th>
                <th>Kho Hàng</th>
                <th class="num">Giá Bán Lẻ</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="CuaHangPC/LinhKien[$LoaiLoc = '' or @Loai = $LoaiLoc]">
                <xsl:sort select="@Loai" order="ascending" />
                <xsl:sort select="Gia" data-type="number" order="descending" />
                <tr>
                  <td><strong><xsl:value-of select="@MaLK" /></strong></td>
                  <td><span class="pill"><xsl:value-of select="@Loai" /></span></td>
                  <td>
                    <div style="font-weight:600;"><xsl:value-of select="TenLK" /></div>
                    <div style="font-size:12px;color:#64748b;margin-top:2px;"><xsl:value-of select="ThongSo" /></div>
                  </td>
                  <td><xsl:value-of select="HangSX" /></td>
                  <td><xsl:value-of select="BaoHanh" /></td>
                  <td>
                    <xsl:choose>
                      <xsl:when test="SoLuongTon &gt; 8">
                        <span class="stock-ok">Sẵn hàng (<xsl:value-of select="SoLuongTon" />)</span>
                      </xsl:when>
                      <xsl:when test="SoLuongTon &gt; 0">
                        <span class="stock-low">Còn ít (<xsl:value-of select="SoLuongTon" />)</span>
                      </xsl:when>
                      <xsl:otherwise>
                        <span class="stock-out">Tạm hết</span>
                      </xsl:otherwise>
                    </xsl:choose>
                  </td>
                  <td class="num"><strong><xsl:value-of select="format-number(Gia, '#,##0')" /> ₫</strong></td>
                </tr>
              </xsl:for-each>
            </tbody>
          </table>
        </section>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
