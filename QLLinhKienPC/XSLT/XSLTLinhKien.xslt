<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="Data" select="''" />
  <xsl:variable name="lc" select="'abcdefghijklmnopqrstuvwxyzàáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ'" />
  <xsl:variable name="uc" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẠẢÃÂẦẤẬẨẪĂẰẮẶẲẴÈÉẸẺẼÊỀẾỆỂỄÌÍỊỈĨÒÓỌỎÕÔỒỐỘỔỖƠỜỚỢỞỠÙÚỤỦŨƯỪỨỰỬỮỲÝỴỶỸĐ'" />
  <xsl:variable name="kw" select="translate($Data, $uc, $lc)" />

  <xsl:template match="/NewDataSet">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Danh Sách Kho Linh Kiện PC - Ba Anh Tài PC</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f4f7fb; color: #1e293b; margin: 24px; }
          .wrap { max-width: 1200px; margin: 0 auto; background: #fff; border-radius: 10px; box-shadow: 0 4px 16px rgba(15,23,42,0.08); padding: 24px 28px; }
          .hdr { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #0284c7; padding-bottom: 14px; margin-bottom: 18px; }
          h1 { margin: 0; font-size: 22px; color: #0f172a; text-transform: uppercase; }
          .sub { font-size: 13px; color: #475569; margin-top: 4px; }
          .btn-print { background: #0284c7; color: #fff; border: none; padding: 9px 18px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; font-size: 14px; }
          th { background: #0f172a; color: #fff; padding: 10px 12px; text-align: left; }
          td { padding: 9px 12px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .price { font-weight: 700; color: #0369a1; text-align: right; }
          .low { color: #dc2626; font-weight: 700; }
          .tag { background: #e0f2fe; color: #0369a1; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 12px; }
          @media print { .btn-print { display: none; } body { background: #fff; margin: 0; } .wrap { box-shadow: none; } }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr">
            <div>
              <h1>BÁO CÁO DANH MỤC &amp; TỒN KHO LINH KIỆN PC</h1>
              <div class="sub">Cửa hàng Linh kiện PC Ba Anh Tài · 48 Cao Thắng, Hải Châu, Đà Nẵng · Hotline: 0853 094 839</div>
              <div class="sub">Điều kiện lọc: <b><xsl:choose><xsl:when test="$Data = ''">Tất cả linh kiện</xsl:when><xsl:otherwise><xsl:value-of select="$Data" /></xsl:otherwise></xsl:choose></b></div>
            </div>
            <button class="btn-print" onclick="window.print()">In Báo Cáo</button>
          </div>
          <table>
            <tr>
              <th>Mã LK</th>
              <th>Tên Linh Kiện PC</th>
              <th>Loại</th>
              <th>Hãng SX</th>
              <th>Thông Số Kỹ Thuật</th>
              <th>BH (Tháng)</th>
              <th>Tồn Kho</th>
              <th style="text-align:right">Đơn Giá (VNĐ)</th>
            </tr>
            <xsl:for-each select="LinhKien">
              <xsl:variable name="rowText" select="translate(concat(MaLK,' ',TenLK,' ',MaLoai,' ',HangSX,' ',ThongSo), $uc, $lc)" />
              <xsl:if test="$Data = '' or contains($rowText, $kw)">
                <tr>
                  <td><b><xsl:value-of select="MaLK" /></b></td>
                  <td><xsl:value-of select="TenLK" /></td>
                  <td><span class="tag"><xsl:value-of select="MaLoai" /></span></td>
                  <td><xsl:value-of select="HangSX" /></td>
                  <td><xsl:value-of select="ThongSo" /></td>
                  <td><xsl:value-of select="BaoHanh" /> tháng</td>
                  <td>
                    <xsl:choose>
                      <xsl:when test="number(SoLuongTon) &lt; 6"><span class="low"><xsl:value-of select="SoLuongTon" /> (Sắp hết)</span></xsl:when>
                      <xsl:otherwise><xsl:value-of select="SoLuongTon" /></xsl:otherwise>
                    </xsl:choose>
                  </td>
                  <td class="price"><xsl:value-of select="format-number(DonGia, '#,##0')" /> đ</td>
                </tr>
              </xsl:if>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
