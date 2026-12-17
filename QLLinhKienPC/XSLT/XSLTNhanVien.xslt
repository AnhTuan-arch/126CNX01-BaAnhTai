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
        <title>Danh Sách Nhân Viên - Ba Anh Tài PC</title>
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
        </style>
      </head>
      <body>
        <div class="wrap">
          <div class="hdr">
            <div>
              <h1>DANH SÁCH NHÂN VIÊN CỬA HÀNG LINH KIỆN PC</h1>
              <div class="sub">Cửa hàng Linh kiện PC Ba Anh Tài · Từ khóa lọc: <b><xsl:choose><xsl:when test="$Data = ''">Tất cả nhân viên</xsl:when><xsl:otherwise><xsl:value-of select="$Data" /></xsl:otherwise></xsl:choose></b></div>
            </div>
            <button class="btn-print" onclick="window.print()">In Danh Sách</button>
          </div>
          <table>
            <tr>
              <th>Mã NV</th>
              <th>Họ và Tên</th>
              <th>Giới Tính</th>
              <th>Chức Vụ</th>
              <th>Số Điện Thoại</th>
              <th>Địa Chỉ</th>
            </tr>
            <xsl:for-each select="NhanVien">
              <xsl:variable name="rowText" select="translate(concat(MaNV,' ',HoTen,' ',GioiTinh,' ',ChucVu,' ',SDTNV,' ',DiaChi), $uc, $lc)" />
              <xsl:if test="$Data = '' or contains($rowText, $kw)">
                <tr>
                  <td><b><xsl:value-of select="MaNV" /></b></td>
                  <td><xsl:value-of select="HoTen" /></td>
                  <td><xsl:value-of select="GioiTinh" /></td>
                  <td><xsl:value-of select="ChucVu" /></td>
                  <td><xsl:value-of select="SDTNV" /></td>
                  <td><xsl:value-of select="DiaChi" /></td>
                </tr>
              </xsl:if>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
