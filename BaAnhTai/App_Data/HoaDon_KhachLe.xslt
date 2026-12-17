<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="MaDHChon" select="''" />

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Báo Giá &amp; Hóa Đơn Khách Lẻ (XSLT) — Ba Anh Tài Tech</title>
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
          .toolbar { max-width: 940px; margin: 0 auto 18px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; }
          .switcher { display: flex; gap: 6px; background: rgba(15,23,42,.9); padding: 5px; border-radius: 999px; border: 1px solid rgba(56,189,248,.3); }
          .sw-btn { padding: 8px 15px; border-radius: 999px; font-size: 12.5px; font-weight: 600; text-decoration: none; color: #cbd5e1; }
          .sw-btn.active { background: #00e5ff; color: #04121f; }
          .btn { display: inline-flex; align-items: center; gap: 8px; padding: 9px 18px; border-radius: 999px; border: 1px solid rgba(56,189,248,.35); background: #00e5ff; color: #04101d; text-decoration: none; font-size: 13px; font-weight: 700; cursor: pointer; }
          .btn--ghost { background: rgba(15,23,42,.85); color: #e2e8f0; border-color: rgba(148,163,184,.28); }
          .sheet { max-width: 940px; margin: 0 auto 28px; background: #ffffff; border-radius: 22px; padding: 40px; box-shadow: 0 28px 70px rgba(0,0,0,.5); }
          .header { display: flex; justify-content: space-between; align-items: flex-start; padding-bottom: 22px; border-bottom: 2px solid #e2e8f0; margin-bottom: 22px; }
          .brand-tag { font-size: 11px; letter-spacing: 2px; text-transform: uppercase; color: #0284c7; font-weight: 700; margin-bottom: 5px; }
          .brand-title { font-size: 25px; font-weight: 700; color: #0f172a; }
          .badge { display: inline-block; padding: 5px 13px; border-radius: 999px; font-size: 12px; font-weight: 600; margin-top: 6px; background: #e0f2fe; color: #0369a1; }
          .grid { display: grid; grid-template-columns: 1fr 1fr; gap: 18px; margin-bottom: 22px; }
          .box { background: #f8fafc; border-radius: 14px; padding: 16px 20px; border: 1px solid #e2e8f0; }
          .box h3 { font-size: 11px; text-transform: uppercase; letter-spacing: 1.2px; color: #64748b; margin-bottom: 6px; }
          .box p { font-size: 13.5px; line-height: 1.6; color: #1e293b; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 22px; }
          th { text-align: left; font-size: 11.5px; text-transform: uppercase; letter-spacing: .8px; color: #475569; padding: 11px 12px; background: #f1f5f9; border-bottom: 1px solid #cbd5e1; }
          td { padding: 12px; font-size: 13.5px; border-bottom: 1px solid #e2e8f0; vertical-align: middle; }
          .thumb { width: 64px; height: 46px; object-fit: contain; background: #f8fafc; border-radius: 8px; border: 1px solid #e2e8f0; padding: 4px; }
          .num { text-align: right; font-variant-numeric: tabular-nums; white-space: nowrap; }
          .summary { display: flex; justify-content: flex-end; }
          .total-card { background: #0f172a; color: #fff; border-radius: 16px; padding: 18px 24px; min-width: 310px; }
          .total-row { display: flex; justify-content: space-between; font-size: 13px; color: #94a3b8; margin-bottom: 7px; }
          .total-final { display: flex; justify-content: space-between; font-size: 19px; font-weight: 700; color: #38bdf8; padding-top: 10px; border-top: 1px solid rgba(255,255,255,.15); }
          .footer-note { margin-top: 24px; padding-top: 14px; border-top: 1px dashed #cbd5e1; font-size: 12px; color: #64748b; display: flex; justify-content: space-between; }
          @media print { body { background: #fff; padding: 0; } .toolbar { display: none; } .sheet { box-shadow: none; border-radius: 0; padding: 14px; } }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <a class="btn btn--ghost" href="/Orders/Track">&#8592; Tra cứu BH</a>
          <div class="switcher">
            <a class="sw-btn active">1. Báo giá Khách lẻ</a>
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=doanhnghiep">2. Báo giá Doanh nghiệp (VAT)</a>
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=kythuat">3. Phiếu Xuất Kho Kỹ Thuật</a>
          </div>
          <button class="btn" onclick="window.print()">In / Xuất PDF</button>
        </div>

        <xsl:for-each select="DanhSachDonHang/DonHang[$MaDHChon = '' or @MaDH = $MaDHChon]">
          <section class="sheet">
            <div class="header">
              <div>
                <p class="brand-tag">BA ANH TÀI TECH · MẪU XSLT #1 (KHÁCH LẺ)</p>
                <h1 class="brand-title">Hóa Đơn Bán Lẻ &amp; Bảo Hành Điện Tử</h1>
                <p style="font-size:13px;color:#64748b;margin-top:4px;">48 Cao Thắng, Hải Châu, Đà Nẵng · Hotline: 0796 777 437</p>
              </div>
              <div style="text-align:right;">
                <p style="font-size:18px;font-weight:700;">Đơn hàng #<xsl:value-of select="@MaDH" /></p>
                <p style="font-size:13px;color:#64748b;margin-top:2px;">Ngày lập: <xsl:value-of select="@NgayLap" /></p>
                <span class="badge"><xsl:value-of select="@TrangThai" /></span>
              </div>
            </div>

            <div class="grid">
              <div class="box">
                <h3>Khách hàng mua lẻ</h3>
                <p><strong><xsl:value-of select="KhachHang/HoTen" /></strong></p>
                <p>SĐT kích hoạt BH: <xsl:value-of select="KhachHang/SoDienThoai" /></p>
                <p>Giao tới: <xsl:value-of select="KhachHang/DiaChi" /></p>
              </div>
              <div class="box">
                <h3>Cam kết bảo hành</h3>
                <p><strong>Bảo hành chính hãng 36 tháng</strong></p>
                <p>1 đổi 1 mới 100% trong 30 ngày đầu. Giá niêm yết đã bao gồm thuế GTGT (VAT).</p>
              </div>
            </div>

            <table>
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Ảnh</th>
                  <th>Mã SP</th>
                  <th>Tên Linh Kiện &amp; Serial Bảo Hành</th>
                  <th class="num">Đơn giá (Đã VAT)</th>
                  <th class="num">SL</th>
                  <th class="num">Thành tiền</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTietDonHang/DongDonHang">
                  <tr>
                    <td><xsl:value-of select="position()" /></td>
                    <td><img class="thumb" src="{@HinhAnh}" alt="{@TenLK}" /></td>
                    <td><strong><xsl:value-of select="@MaLK" /></strong></td>
                    <td>
                      <div style="font-weight:600;"><xsl:value-of select="@TenLK" /></div>
                      <div style="font-size:11.5px;color:#0284c7;margin-top:2px;">Serial BH: <xsl:value-of select="@Serial" /></div>
                    </td>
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
                  <span>Tổng số linh kiện:</span>
                  <span><xsl:value-of select="sum(ChiTietDonHang/DongDonHang/@SoLuong)" /> món</span>
                </div>
                <div class="total-row">
                  <span>Thuế GTGT (VAT):</span>
                  <span>Đã bao gồm</span>
                </div>
                <div class="total-final">
                  <span>Tổng thanh toán:</span>
                  <span><xsl:value-of select="format-number(TongTien, '#,##0')" /> ₫</span>
                </div>
              </div>
            </div>

            <div class="footer-note">
              <span>Tra cứu bảo hành trực tuyến bằng SĐT hoặc Serial tại website Ba Anh Tài Tech.</span>
              <span>Cảm ơn Quý khách đã đồng hành!</span>
            </div>
          </section>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
