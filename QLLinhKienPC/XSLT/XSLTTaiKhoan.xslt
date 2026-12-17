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
        <title>Danh Sách Tài Khoản Hệ Thống - Ba Anh Tài PC</title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #f4f7fb; color: #1e293b; margin: 24px; }
          .wrap { max-width: 1050px; margin: 0 auto; background: #fff; border-radius: 10px; box-shadow: 0 4px 16px rgba(15,23,42,0.08); padding: 24px 28px; }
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
              <h1>DANH SÁCH TÀI KHOẢN &amp; PHÂN QUYỀN HỆ THỐNG</h1>
              <div class="sub">Cửa hàng Linh kiện PC Ba Anh Tài · Từ khóa lọc: <b><xsl:choose><xsl:when test="$Data = ''">Tất cả tài khoản</xsl:when><xsl:otherwise><xsl:value-of select="$Data" /></xsl:otherwise></xsl:choose></b></div>
            </div>
            <button class="btn-print" onclick="window.print()">In Danh Sách</button>
          </div>
          <table>
            <tr>
              <th>Tên Đăng Nhập</th>
              <th>Quyền Hạn</th>
              <th>Mã NV Liên Kết</th>
              <th>Mã KH Liên Kết</th>
              <th>Trạng Thái</th>
            </tr>
            <xsl:for-each select="TaiKhoan">
              <xsl:variable name="rowText" select="translate(concat(TenDangNhap,' ',Quyen,' ',MaNV,' ',MaKH,' ',TrangThai), $uc, $lc)" />
              <xsl:if test="$Data = '' or contains($rowText, $kw)">
                <tr>
                  <td><b><xsl:value-of select="TenDangNhap" /></b></td>
                  <td>
                    <xsl:choose>
                      <xsl:when test="Quyen = '1'">1 - Quản lý (Admin)</xsl:when>
                      <xsl:when test="Quyen = '2'">2 - Nhân viên</xsl:when>
                      <xsl:otherwise>3 - Khách hàng</xsl:otherwise>
                    </xsl:choose>
                  </td>
                  <td><xsl:value-of select="MaNV" /></td>
                  <td><xsl:value-of select="MaKH" /></td>
                  <td><xsl:value-of select="TrangThai" /></td>
                </tr>
              </xsl:if>
            </xsl:for-each>
          </table>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
