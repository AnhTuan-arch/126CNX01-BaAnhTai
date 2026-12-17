<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="MaDHChon" select="''" />

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Báo Giá &amp; Hóa Đơn GTGT Doanh Nghiệp (XSLT) — Ba Anh Tài Tech</title>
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
          }
          * { box-sizing: border-box; margin: 0; padding: 0; }
          body { font-family: 'Lexend', 'Segoe UI', sans-serif; background: #070d19; color: #0f172a; padding: 30px 18px; }
          .toolbar { max-width: 960px; margin: 0 auto 18px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; }
          .switcher { display: flex; gap: 6px; background: rgba(15,23,42,.9); padding: 5px; border-radius: 999px; border: 1px solid rgba(56,189,248,.3); }
          .sw-btn { padding: 8px 15px; border-radius: 999px; font-size: 12.5px; font-weight: 600; text-decoration: none; color: #cbd5e1; }
          .sw-btn.active { background: #00e5ff; color: #04121f; }
          .btn { display: inline-flex; align-items: center; gap: 8px; padding: 9px 18px; border-radius: 999px; border: 1px solid rgba(56,189,248,.35); background: #00e5ff; color: #04101d; text-decoration: none; font-size: 13px; font-weight: 700; cursor: pointer; }
          .btn--ghost { background: rgba(15,23,42,.85); color: #e2e8f0; border-color: rgba(148,163,184,.28); }
          .sheet { max-width: 960px; margin: 0 auto 28px; background: #ffffff; border-radius: 16px; padding: 40px; border: 2px solid #cbd5e1; box-shadow: 0 28px 70px rgba(0,0,0,.5); }
          .corp-head { display: flex; justify-content: space-between; border-bottom: 3px double #1e3a8a; padding-bottom: 18px; margin-bottom: 20px; }
          .corp-title { font-size: 23px; font-weight: 800; color: #1e3a8a; text-transform: uppercase; }
          .tax-strip { background: #eff6ff; border: 1px solid #bfdbfe; border-radius: 10px; padding: 14px 18px; margin-bottom: 20px; font-size: 13.5px; line-height: 1.7; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }
          th, td { border: 1px solid #cbd5e1; padding: 10px 12px; font-size: 13px; }
          th { background: #1e3a8a; color: #ffffff; text-transform: uppercase; font-size: 11px; letter-spacing: .7px; }
          .num { text-align: right; font-variant-numeric: tabular-nums; white-space: nowrap; }
          .vat-summary { width: 380px; margin-left: auto; border: 1px solid #cbd5e1; border-radius: 10px; overflow: hidden; margin-bottom: 28px; }
          .vat-row { display: flex; justify-content: space-between; padding: 10px 14px; font-size: 13.5px; border-bottom: 1px solid #e2e8f0; }
          .vat-row.final { background: #1e3a8a; color: #fff; font-weight: 700; font-size: 16px; border-bottom: 0; }
          .signatures { display: grid; grid-template-columns: 1fr 1fr 1fr; text-align: center; gap: 20px; margin-top: 26px; padding-bottom: 64px; font-size: 13px; }
          .stamp-hint { display: inline-block; margin-top: 18px; padding: 8px 16px; border: 2px dashed #dc2626; color: #dc2626; font-size: 11px; font-weight: 700; border-radius: 8px; text-transform: uppercase; }
          @media print { body { background: #fff; padding: 0; } .toolbar { display: none; } .sheet { box-shadow: none; border-radius: 0; } }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <a class="btn btn--ghost" href="/Orders/Track">&#8592; Tra cứu BH</a>
          <div class="switcher">
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=le">1. Báo giá Khách lẻ</a>
            <a class="sw-btn active">2. Báo giá Doanh nghiệp (VAT)</a>
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=kythuat">3. Phiếu Xuất Kho Kỹ Thuật</a>
          </div>
          <button class="btn" onclick="window.print()">In Hóa Đơn VAT</button>
        </div>

        <xsl:for-each select="DanhSachDonHang/DonHang[$MaDHChon = '' or @MaDH = $MaDHChon]">
          <xsl:variable name="TongSauThue" select="number(TongTien)" />
          <xsl:variable name="TienTruocThue" select="round($TongSauThue div 1.1)" />
          <xsl:variable name="TienThueVAT" select="$TongSauThue - $TienTruocThue" />

          <section class="sheet">
            <div class="corp-head">
              <div>
                <div style="font-size:12px;font-weight:700;color:#1e3a8a;">CÔNG TY TNHH CÔNG NGHỆ PHẦN CỨNG BA ANH TÀI</div>
                <div style="font-size:12.5px;color:#475569;margin-top:3px;">Mã số thuế: <strong>0402198868</strong> · Đ/c: 48 Cao Thắng, Q. Hải Châu, TP. Đà Nẵng</div>
                <div style="font-size:12.5px;color:#475569;">TK Ngân hàng: 0041000889999 — Vietcombank CN Đà Nẵng</div>
              </div>
              <div style="text-align:right;">
                <div class="corp-title">Báo Giá / Hóa Đơn GTGT</div>
                <div style="font-size:13px;color:#475569;margin-top:4px;">Ký hiệu: <strong>1C26TAA</strong> · Số chứng từ: <strong><xsl:value-of select="@MaDH" /></strong></div>
                <div style="font-size:12.5px;color:#64748b;">Ngày phát hành: <xsl:value-of select="@NgayLap" /></div>
              </div>
            </div>

            <div class="tax-strip">
              <div><strong>Đơn vị mua hàng / Người đại diện:</strong>&#160;<xsl:value-of select="KhachHang/HoTen" /></div>
              <div><strong>Mã số thuế doanh nghiệp (MST):</strong>&#160;0401992688 (Khách hàng doanh nghiệp / Dự án B2B)</div>
              <div><strong>Địa chỉ xuất hóa đơn:</strong>&#160;<xsl:value-of select="KhachHang/DiaChi" /> · <strong>Điện thoại:</strong>&#160;<xsl:value-of select="KhachHang/SoDienThoai" /></div>
              <div><strong>Hình thức thanh toán:</strong> Chuyển khoản doanh nghiệp / VietQR B2B</div>
            </div>

            <table>
              <thead>
                <tr>
                  <th style="width:42px;">STT</th>
                  <th style="width:74px;">Mã HH</th>
                  <th>Tên Hàng Hóa, Linh Kiện Máy Trạm</th>
                  <th style="width:52px;">ĐVT</th>
                  <th class="num" style="width:48px;">SL</th>
                  <th class="num">Đơn giá trước thuế</th>
                  <th class="num">Thuế suất</th>
                  <th class="num">Thành tiền trước thuế</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTietDonHang/DongDonHang">
                  <xsl:variable name="DgTruocThue" select="round(@DonGia div 1.1)" />
                  <xsl:variable name="TtTruocThue" select="round(@ThanhTien div 1.1)" />
                  <tr>
                    <td style="text-align:center;"><xsl:value-of select="position()" /></td>
                    <td><strong><xsl:value-of select="@MaLK" /></strong></td>
                    <td><xsl:value-of select="@TenLK" /></td>
                    <td style="text-align:center;">Cái</td>
                    <td class="num"><xsl:value-of select="@SoLuong" /></td>
                    <td class="num"><xsl:value-of select="format-number($DgTruocThue, '#,##0')" /> ₫</td>
                    <td class="num">10%</td>
                    <td class="num"><strong><xsl:value-of select="format-number($TtTruocThue, '#,##0')" /> ₫</strong></td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>

            <div class="vat-summary">
              <div class="vat-row">
                <span>Cộng tiền hàng (Chưa gồm VAT):</span>
                <strong><xsl:value-of select="format-number($TienTruocThue, '#,##0')" /> ₫</strong>
              </div>
              <div class="vat-row">
                <span>Tiền thuế GTGT (VAT 10%):</span>
                <strong><xsl:value-of select="format-number($TienThueVAT, '#,##0')" /> ₫</strong>
              </div>
              <div class="vat-row final">
                <span>Tổng cộng tiền thanh toán:</span>
                <span><xsl:value-of select="format-number($TongSauThue, '#,##0')" /> ₫</span>
              </div>
            </div>

            <div class="signatures">
              <div>
                <strong>Người mua hàng</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký, ghi rõ họ tên)</div>
              </div>
              <div>
                <strong>Kế toán trưởng</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký, ghi rõ họ tên)</div>
              </div>
              <div>
                <strong>Thủ trưởng đơn vị bán hàng</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký, đóng dấu pháp nhân)</div>
                <span class="stamp-hint">Đã ký số · Ba Anh Tài Tech</span>
              </div>
            </div>
          </section>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
