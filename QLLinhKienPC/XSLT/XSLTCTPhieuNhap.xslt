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
        <title>Chi Tiết Phiếu Nhập Kho Linh Kiện</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f4f7fb; color: #1e293b; margin: 24px; }
          .wrap { max-width: 980px; margin: 0 auto; background: #fff; border-radius: 10px; box-shadow: 0 4px 16px rgba(15,23,42,0.08); padding: 24px 28px; }
          table { width: 100%; border-collapse: collapse; font-size: 14px; margin-top: 16px; }
          th { background: #0f172a; color: #fff; padding: 10px 12px; text-align: left; }
          td { padding: 9px 12px; border-bottom: 1px solid #e2e8f0; }
        </style>
      </head>
      <body>
        <div class="wrap">
          <h1>CHI TIẾT PHIẾU NHẬP KHO LINH KIỆN PC</h1>
          <table>
            <tr><th>Mã Phiếu Nhập</th><th>Mã Linh Kiện</th><th>Số Lượng Nhập</th><th style="text-align:right">Đơn Giá Nhập</th><th style="text-align:right">Thành Tiền</th></tr>
            <xsl:for-each select="CTPhieuNhap">
              <xsl:variable name="rowText" select="translate(concat(MaPN,' ',MaLK), $uc, $lc)" />
              <xsl:if test="$Data = '' or contains($rowText, $kw)">
                <tr>
                  <td><b><xsl:value-of select="MaPN" /></b></td>
                  <td><xsl:value-of select="MaLK" /></td>
                  <td><xsl:value-of select="SLNhap" /></td>
                  <td style="text-align:right"><xsl:value-of select="format-number(DonGiaNhap, '#,##0')" /> đ</td>
                  <td style="text-align:right"><b><xsl:value-of select="format-number(ThanhTien, '#,##0')" /> đ</b></td>
                </tr>
              </xsl:if>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
