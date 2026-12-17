# CONTEXT.md — Hệ Thống Thương Mại Điện Tử 3D Quản Lý & Bán Linh Kiện PC (Ba Anh Tài Tech)

> Tài liệu ngữ cảnh đồng bộ cho cả nhóm trên GitHub / Visual Studio. Toàn bộ giao diện khách hàng & quản trị sử dụng ngôn ngữ thương mại điện tử chuyên nghiệp (không lộ thuật ngữ bài học), trong khi tầng dữ liệu hậu trường cài đặt trọn vẹn 7 chương học phần Công nghệ XML.

---

## 1. Hệ Thống Đa Trang (Tất Cả Đều Có Chuyển Động 3D & Đổi 3 Tông Màu Trực Tiếp)
1. **Trang chủ 3D (`/`)** — `HomeController.Index` / `Views/Home/Index.cshtml`: Cảnh 3D Công nghệ đổi màu trực tiếp (*Cyber Cyan*, *Holo Violet*, *Emerald Tech*) + nút Kim loại lỏng WebGL2 + Sản phẩm Flagship + Combo nổi bật + Điểm tin mới.
2. **Cửa hàng Linh kiện (`/Products`)** — `ProductsController.Index`: Tìm kiếm, lọc theo Nhóm hàng, Thương hiệu, Mức giá, Sắp xếp + Xuất bảng báo giá in ấn.
3. **Chi tiết Linh kiện (`/Products/Detail/{id}`)**: Ảnh chụp phần cứng thật đa góc nhìn, bảng thông số tách dòng, Mua ngay / Thêm vào giỏ / Đưa vào Build PC / So sánh, và hệ thống **Đánh giá sao & Nhận xét thực tế** (`App_Data/DanhGia.xml`).
4. **Xây dựng cấu hình PC (`/Builder`)**: Chọn 8 khe linh kiện kèm ảnh thật, tự động kiểm tra tương thích Socket CPU ↔ Mainboard (`LGA1851` / `AM5`), đo công suất nguồn ước tính (W) và đặt mua trọn bộ 1 chạm.
5. **So sánh Linh kiện (`/Compare`)**: Đối chiếu trực quan tối đa 3 sản phẩm cạnh nhau.
6. **Combo PC & Kho Mã Giảm Giá (`/Deals`)**: Các bộ PC dựng sẵn (`App_Data/ComboPC.xml`) và kho Voucher (`App_Data/KhuyenMai.xml`) sao chép 1 chạm.
7. **Bản tin Công nghệ (`/News`)**: Trang tin tức phần cứng & bán dẫn riêng biệt.
8. **Tra cứu Đơn hàng & Bảo hành điện tử (`/Orders/Track`)**: Tra cứu theo SĐT hoặc Mã đơn hàng (`DH0001`), thanh tiến trình 4 bước và in phiếu bảo hành/hóa đơn.
9. **Giỏ hàng & Áp mã Voucher (`/Cart`)**: Tăng/giảm số lượng, nhập mã giảm giá tính tiền trực tiếp và đặt hàng.
10. **Quản trị Cửa hàng (`/Admin`)**: Tài khoản mặc định `admin` / `123456` — Thống kê doanh thu, CRUD linh kiện, quản lý tiến trình đơn hàng và sao lưu hệ thống.

---

## 2. Bản Đồ Công Nghệ XML Hậu Trường (Phục Vụ Báo Cáo Đồ Án)
- **XML & XSD Schema:** `App_Data/LinhKien.xml`, `LinhKien.xsd`, `DonHang.xml`, `DonHang.xsd`, `DanhMuc.xml`, `DanhGia.xml`, `KhuyenMai.xml`, `ComboPC.xml`.
- **DOM & XPath (`XmlDocument`):** Xác thực tài khoản quản trị trên `App_Data/TaiKhoan.xml`.
- **ADO.NET `DataSet`:** Sao lưu `ds.ReadXml()` / `ds.WriteXml(..., XmlWriteMode.WriteSchema)` và sinh kịch bản `Sync_SQLServer.sql`.
- **LINQ to XML (`XDocument`):** Toàn bộ truy vấn lọc đa tiêu chí, `Add()`, `AddBeforeSelf()`, `SetElementValue()`, `SetAttributeValue()`, `Remove()`, và trích xuất tệp mới `/xml/export`.
- **XSLT 1.0 (`XslCompiledTransform`):** `App_Data/HoaDon.xslt` (`/Home/HoaDonXslt`) & `App_Data/BaoGia.xslt` (`/Home/BaoGiaXslt`).
- **JavaScript `XMLHttpRequest` + `DOMParser`:** Tải `/xml/linh-kien.xml` vận hành trang `/Builder`.
- **RSS 2.0:** Đọc RSS tin công nghệ (kèm dự phòng offline `TinTucCongNghe_Cache.xml`) và phát hành `/xml/rss`.
