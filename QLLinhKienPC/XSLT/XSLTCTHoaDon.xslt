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
        <title>Danh Sách Chi Tiết Hóa Đơn &amp; Serial Bảo Hành</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f4f7fb; color: #1e293b; margin: 24px; }
          .wrap { max-width: 1100px; margin: 0 auto; background: #fff; border-radius: 10px; box-shadow: 0 4px 16px rgba(15,23,42,0.08); padding: 24px 28px; }
          .hdr { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #0284c7; padding-bottom: 14px; margin-bottom: 18px; }
          h1 { margin: 0; font-size: 22px; color: #0f172a; }
          .sub { font-size: 13px; color: #475569; margin-top: 4px; }
          .btn-print { background: #0284c7; color: #fff; border: none; padding: 9px 18px; border-radius: 6px; cursor: pointer; font-weight: 600; }
          table { width: 100%; border-collapse: collapse; font-size: 14px; }
          th { background: #0f172a; color: #fff; padding: 10px 12px; text-align: left; }
          td { padding: 9px 12px; border-bottom: 1px solid #e2e8f0; }
          tr:nth-child(even) { background: #f8fafc; }
          .money { font-weight: 700; color: #0369a1; text-align: right; }
          code { background: #f1f5f9; padding: 2px 6px; border-radius: 4px; font-weight: 600; color: #0f766e; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr">
            <div>
              <h1>CHI TIẾT HÓA ĐƠN &amp; MÃ SERIAL BẢO HÀNH LINH KIỆN</h1>
              <div class="sub">Cửa hàng Linh kiện PC Ba Anh Tài · Từ khóa lọc: <b><xsl:choose><xsl:when test="$Data = ''">Tất cả chi tiết</xsl:when><xsl:otherwise><xsl:value-of select="$Data" /></xsl:otherwise></xsl:choose></b></div>
            </div>
            <button class="btn-print" onclick="window.print()">In Báo Cáo</button>
          </div>
          <table>
            <tr>
              <th>Mã Hóa Đơn</th>
              <th>Mã Linh Kiện</th>
              <th>Số Lượng Mua</th>
              <th style="text-align:right">Đơn Giá (VNĐ)</th>
              <th style="text-align:right">Thành Tiền (VNĐ)</th>
              <th>Serial Bảo Hành</th>
            </tr>
            <xsl:for-each select="CTHoaDon">
              <xsl:variable name="rowText" select="translate(concat(MaHD,' ',MaLK,' ',SerialBaoHanh), $uc, $lc)" />
              <xsl:if test="$Data = '' or contains($rowText, $kw)">
                <tr>
                  <td><b><xsl:value-of select="MaHD" /></b></td>
                  <td><xsl:value-of select="MaLK" /></td>
                  <td><xsl:value-of select="SLMua" /></td>
                  <td style="text-align:right"><xsl:value-of select="format-number(DonGia, '#,##0')" /> đ</td>
                  <td class="money"><xsl:value-of select="format-number(ThanhTien, '#,##0')" /> đ</td>
                  <td>
                    <xsl:choose>
                      <xsl:when test="string-length(normalize-space(SerialBaoHanh)) = 0"><i>Chờ kích hoạt khi duyệt đơn</i></xsl:when>
                      <xsl:otherwise><code><xsl:value-of select="SerialBaoHanh" /></code></xsl:otherwise>
                    </xsl:choose>
                  </td>
                </tr>
              </xsl:if>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
