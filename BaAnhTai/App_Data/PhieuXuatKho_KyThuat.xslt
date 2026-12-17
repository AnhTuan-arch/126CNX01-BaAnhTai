<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:param name="MaDHChon" select="''" />

  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Phiếu Xuất Kho &amp; Lắp Ráp Kỹ Thuật (XSLT) — Ba Anh Tài Tech</title>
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
          .sheet { max-width: 940px; margin: 0 auto 28px; background: #ffffff; border-radius: 16px; padding: 38px; border-left: 8px solid #0f172a; box-shadow: 0 28px 70px rgba(0,0,0,.5); }
          .tech-banner { display: flex; justify-content: space-between; align-items: flex-start; padding-bottom: 18px; border-bottom: 2px dashed #94a3b8; margin-bottom: 18px; }
          .confidential-pill { display: inline-block; padding: 4px 12px; border-radius: 6px; background: #fef3c7; color: #92400e; font-size: 11.5px; font-weight: 700; text-transform: uppercase; margin-top: 6px; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 22px; }
          th, td { border: 1px solid #cbd5e1; padding: 11px 12px; font-size: 13px; }
          th { background: #0f172a; color: #fff; text-transform: uppercase; font-size: 11px; letter-spacing: .8px; text-align: left; }
          .rack-tag { display: inline-block; padding: 3px 9px; border-radius: 6px; background: #e0f2fe; color: #0369a1; font-weight: 700; font-size: 12px; }
          .chk-box { display: inline-block; width: 18px; height: 18px; border: 2px solid #475569; border-radius: 4px; vertical-align: middle; }
          .checklist-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 10px 20px; background: #f8fafc; padding: 18px 20px; border-radius: 12px; border: 1px solid #cbd5e1; margin-bottom: 24px; font-size: 13px; }
          .signs { display: grid; grid-template-columns: 1fr 1fr 1fr; text-align: center; gap: 18px; padding-bottom: 52px; font-size: 13px; }
          @media print { body { background: #fff; padding: 0; } .toolbar { display: none; } .sheet { box-shadow: none; } }
        </style>
      </head>
      <body>
        <div class="toolbar">
          <a class="btn btn--ghost" href="/Orders/Track">&#8592; Tra cứu BH</a>
          <div class="switcher">
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=le">1. Báo giá Khách lẻ</a>
            <a class="sw-btn" href="/Home/HoaDonXslt?maDh={$MaDHChon}&amp;mau=doanhnghiep">2. Báo giá Doanh nghiệp (VAT)</a>
            <a class="sw-btn active">3. Phiếu Xuất Kho Kỹ Thuật</a>
          </div>
          <button class="btn" onclick="window.print()">In Phiếu Kỹ Thuật</button>
        </div>

        <xsl:for-each select="DanhSachDonHang/DonHang[$MaDHChon = '' or @MaDH = $MaDHChon]">
          <section class="sheet">
            <div class="tech-banner">
              <div>
                <div style="font-size:11.5px;font-weight:700;letter-spacing:1.5px;color:#475569;">LƯU HÀNH NỘI BỘ KHO &amp; PHÒNG LẮP RÁP STUDIO</div>
                <h1 style="font-size:23px;font-weight:800;margin-top:4px;">PHIẾU XUẤT KHO &amp; CHECKLIST LẮP RÁP KỸ THUẬT</h1>
                <span class="confidential-pill">Chứng từ kỹ thuật — Đã ẩn toàn bộ giá tiền</span>
              </div>
              <div style="text-align:right;">
                <div style="font-size:19px;font-weight:800;">LỆNH XUẤT #<xsl:value-of select="@MaDH" /></div>
                <div style="font-size:12.5px;color:#475569;margin-top:3px;">Thời gian tạo: <xsl:value-of select="@NgayLap" /></div>
                <div style="font-size:12.5px;color:#0284c7;font-weight:600;margin-top:2px;">Tổng xuất: <xsl:value-of select="sum(ChiTietDonHang/DongDonHang/@SoLuong)" /> thiết bị</div>
              </div>
            </div>

            <div style="margin-bottom:16px;font-size:13.5px;line-height:1.65;background:#f1f5f9;padding:12px 16px;border-radius:10px;">
              <strong>Khách nhận bàn giao:</strong>&#160;<xsl:value-of select="KhachHang/HoTen" /> (SĐT: <xsl:value-of select="KhachHang/SoDienThoai" />)
              <br />
              <strong>Địa chỉ giao lắp:</strong>&#160;<xsl:value-of select="KhachHang/DiaChi" />
              <xsl:if test="string-length(KhachHang/GhiChu) &gt; 0">
                <br /><strong>Yêu cầu kỹ thuật từ khách:</strong>&#160;<xsl:value-of select="KhachHang/GhiChu" />
              </xsl:if>
            </div>

            <table>
              <thead>
                <tr>
                  <th style="width:42px;">STT</th>
                  <th style="width:105px;">Vị Trí Kệ Kho</th>
                  <th style="width:76px;">Mã SKU</th>
                  <th>Tên Linh Kiện Xuất Lắp</th>
                  <th style="width:190px;">Mã Serial Quét Xuất (S/N)</th>
                  <th style="width:46px;text-align:center;">SL</th>
                  <th style="width:72px;text-align:center;">Đã Soạn</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ChiTietDonHang/DongDonHang">
                  <tr>
                    <td style="text-align:center;"><xsl:value-of select="position()" /></td>
                    <td><span class="rack-tag"><xsl:value-of select="@ViTriKe" /></span></td>
                    <td><strong><xsl:value-of select="@MaLK" /></strong></td>
                    <td><strong><xsl:value-of select="@TenLK" /></strong></td>
                    <td style="font-family:Consolas,monospace;font-size:12.5px;"><xsl:value-of select="@Serial" /></td>
                    <td style="text-align:center;font-weight:700;"><xsl:value-of select="@SoLuong" /></td>
                    <td style="text-align:center;"><span class="chk-box"></span></td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>

            <div style="font-size:12px;font-weight:700;text-transform:uppercase;letter-spacing:1px;color:#334155;margin-bottom:8px;">
              Quy Trình Kiểm Định Kỹ Thuật Bắt Buộc (QC 6 Bước Trước Khi Xuất Xưởng)
            </div>
            <div class="checklist-grid">
              <div><span class="chk-box"></span>&#160; 1. Đối chiếu đúng mã Serial &amp; dán tem niêm phong BH 36 tháng</div>
              <div><span class="chk-box"></span>&#160; 2. Bôi keo tản nhiệt MX-6 &amp; gỡ seal nilon đế tản nhiệt CPU</div>
              <div><span class="chk-box"></span>&#160; 3. Đi dây nguồn gọn chuẩn Studio, cắm chặt chốt 12VHPWR VGA</div>
              <div><span class="chk-box"></span>&#160; 4. Cập nhật BIOS mới nhất &amp; bật cấu hình RAM XMP / EXPO</div>
              <div><span class="chk-box"></span>&#160; 5. Stress-test Cinebench R23 &amp; FurMark 20 phút (Nhiệt độ &lt; 82°C)</div>
              <div><span class="chk-box"></span>&#160; 6. Đóng gói toàn bộ vỏ hộp phụ kiện đi kèm trả lại cho khách</div>
            </div>

            <div class="signs">
              <div>
                <strong>Thủ kho xuất hàng</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký xác nhận đủ Serial)</div>
              </div>
              <div>
                <strong>Kỹ thuật viên lắp ráp &amp; QC</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký sau khi Burn-in)</div>
              </div>
              <div>
                <strong>Nhân viên giao nhận</strong>
                <div style="font-size:11.5px;color:#64748b;">(Ký nhận bàn giao)</div>
              </div>
            </div>
          </section>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
