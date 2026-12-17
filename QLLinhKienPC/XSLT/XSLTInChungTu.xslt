<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/ChungTu">
    <html>
      <head>
        <meta charset="utf-8" />
        <title><xsl:value-of select="TieuDe" /> - <xsl:value-of select="MaPhieu" /></title>
        <style>
          body { font-family: 'Segoe UI', Arial, sans-serif; background: #e2e8f0; color: #0f172a; padding: 28px; margin: 0; }
          .sheet { max-width: 920px; margin: 0 auto; background: #fff; padding: 34px 42px; border-radius: 10px; box-shadow: 0 10px 25px rgba(0,0,0,0.1); }
          .top { display: flex; justify-content: space-between; border-bottom: 3px solid #0284c7; padding-bottom: 16px; }
          .brand { font-size: 20px; font-weight: 800; color: #0284c7; }
          .meta { font-size: 13px; color: #475569; line-height: 1.6; }
          .doc-title { text-align: center; margin: 22px 0 18px; }
          .doc-title h1 { margin: 0; font-size: 24px; text-transform: uppercase; letter-spacing: 0.5px; }
          .badge { display: inline-block; margin-top: 6px; padding: 4px 12px; border-radius: 99px; background: #e0f2fe; color: #0369a1; font-weight: 700; font-size: 13px; }
          .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 10px 24px; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 8px; padding: 14px 18px; margin-bottom: 20px; font-size: 14px; }
          table { width: 100%; border-collapse: collapse; font-size: 14px; margin-bottom: 18px; }
          th { background: #0f172a; color: #fff; padding: 10px 12px; text-align: left; }
          td { padding: 10px 12px; border-bottom: 1px solid #cbd5e1; }
          .num { text-align: right; }
          .total-box { text-align: right; font-size: 18px; font-weight: 800; color: #0369a1; padding: 12px 0; border-top: 2px solid #0f172a; }
          .signs { display: flex; justify-content: space-around; margin-top: 36px; text-align: center; font-size: 14px; }
          .signs p { color: #64748b; font-size: 12px; margin-top: 4px; }
          .btn-bar { text-align: right; margin-bottom: 14px; max-width: 920px; margin-left: auto; margin-right: auto; }
          .btn { background: #0284c7; color: #fff; border: none; padding: 10px 22px; border-radius: 6px; font-weight: 700; cursor: pointer; }
          @media print { body { background: #fff; padding: 0; } .sheet { box-shadow: none; padding: 10px; } .btn-bar { display: none; } }
        </style>
      </head>
      <body>
        <div class="btn-bar"><button class="btn" onclick="window.print()">In Phiếu / Xuất PDF</button></div>
        <div class="sheet">
          <div class="top">
            <div>
              <div class="brand">CỬA HÀNG LINH KIỆN PC BA ANH TÀI</div>
              <div class="meta">Địa chỉ: 48 Cao Thắng, Quận Hải Châu, TP. Đà Nẵng</div>
              <div class="meta">Hotline / Zalo Kỹ thuật: 0853 094 839</div>
              <div class="meta">Sáng lập: Nguyễn Nhuận Trị · Phan Minh Anh Tuấn · Nguyễn Tiến Hoàng</div>
            </div>
            <div style="text-align:right">
              <div class="meta"><b>Mã chứng từ:</b> <xsl:value-of select="MaPhieu" /></div>
              <div class="meta"><b>Ngày lập:</b> <xsl:value-of select="NgayLap" /></div>
              <div class="meta"><b>Nguồn xuất:</b> Phiếu in điện tử cửa hàng</div>
            </div>
          </div>

          <div class="doc-title">
            <h1><xsl:value-of select="TieuDe" /></h1>
            <span class="badge"><xsl:value-of select="TrangThai" /></span>
          </div>

          <div class="info-grid">
            <div><b>Đối tác / Khách hàng:</b> <xsl:value-of select="DoiTac" /></div>
            <div><b>Số điện thoại:</b> <xsl:value-of select="SDTDoiTac" /></div>
            <div><b>Địa chỉ:</b> <xsl:value-of select="DiaChiDoiTac" /></div>
            <div><b>Nhân viên phụ trách:</b> <xsl:value-of select="NhanVienLap" /></div>
            <div style="grid-column: span 2"><b>Ghi chú:</b> <xsl:value-of select="GhiChu" /></div>
          </div>

          <table>
            <tr>
              <th>STT</th>
              <th>Mã LK</th>
              <th>Tên Linh Kiện PC</th>
              <th>SL</th>
              <th class="num">Đơn Giá (VNĐ)</th>
              <th class="num">Thành Tiền (VNĐ)</th>
              <th>Serial / Bảo Hành</th>
            </tr>
            <xsl:for-each select="ChiTiet/Dong">
              <tr>
                <td><xsl:value-of select="position()" /></td>
                <td><b><xsl:value-of select="MaLK" /></b></td>
                <td><xsl:value-of select="TenLK" /></td>
                <td><xsl:value-of select="SoLuong" /></td>
                <td class="num"><xsl:value-of select="format-number(DonGia, '#,##0')" /> đ</td>
                <td class="num"><b><xsl:value-of select="format-number(ThanhTien, '#,##0')" /> đ</b></td>
                <td><xsl:value-of select="BaoHanh" /></td>
              </tr>
            </xsl:for-each>
          </table>

          <div class="total-box">TỔNG THANH TOÁN: <xsl:value-of select="format-number(TongTien, '#,##0')" /> VNĐ</div>

          <div class="signs">
            <div>
              <b>ĐỐI TÁC / KHÁCH HÀNG</b>
              <p>(Ký và ghi rõ họ tên)</p>
            </div>
            <div>
              <b>NHÂN VIÊN LẬP / XÁC NHẬN</b>
              <p>(Ký, đóng dấu cửa hàng)</p>
              <br /><br />
              <b><xsl:value-of select="NhanVienLap" /></b>
            </div>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
