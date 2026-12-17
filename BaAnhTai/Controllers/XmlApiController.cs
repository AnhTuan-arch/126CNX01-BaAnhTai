using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

[Route("xml")]
public class XmlApiController : Controller
{
    private readonly XmlPcStoreService _xmlService;

    public XmlApiController(XmlPcStoreService xmlService)
    {
        _xmlService = xmlService;
    }

    [HttpGet("linh-kien.xml")]
    public IActionResult GetRawLinhKienXml()
    {
        var xml = _xmlService.ReadRawXml("LinhKien.xml");
        return Content(xml, "application/xml; charset=utf-8");
    }

    [HttpGet("danh-muc.xml")]
    public IActionResult GetRawDanhMucXml()
    {
        var xml = _xmlService.ReadRawXml("DanhMuc.xml");
        return Content(xml, "application/xml; charset=utf-8");
    }

    [HttpGet("don-hang.xml")]
    public IActionResult GetRawDonHangXml()
    {
        var xml = _xmlService.ReadRawXml("DonHang.xml");
        return Content(xml, "application/xml; charset=utf-8");
    }

    [HttpGet("export")]
    public IActionResult ExportFilteredXml(string? loai, bool chiConHang = true)
    {
        var xml = _xmlService.ExportFilteredXmlString(loai, chiConHang);
        var fileName = string.IsNullOrWhiteSpace(loai)
            ? "LinhKien_TrichXuat_LINQ.xml"
            : $"LinhKien_{loai}_LINQ.xml";
        return File(Encoding.UTF8.GetBytes(xml), "application/xml", fileName);
    }

    // Luồng RSS 2.0 chuẩn tự phát của cửa hàng (/rss/san-pham-moi.xml & /xml/rss)
    [HttpGet("rss")]
    [HttpGet("/rss/san-pham-moi.xml")]
    public IActionResult StoreRssFeed()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var rssXml = _xmlService.GenerateStoreRssFeedXml(baseUrl);
        return Content(rssXml, "application/rss+xml; charset=utf-8");
    }

    // Public XML API (Mini Web Service chia sẻ dữ liệu đa nền tảng): /api/xml/products?category=VGA
    [HttpGet("/api/xml/products")]
    public IActionResult PublicProductsXmlApi([FromQuery] string? category = null, [FromQuery] bool inStockOnly = false)
    {
        var xml = _xmlService.ExportFilteredXmlString(category, inStockOnly);
        return Content(xml, "application/xml; charset=utf-8");
    }

    // Góc XML Inspector & XPath Live (giữ tương thích API nội bộ)
    [HttpPost("/api/xml/xpath")]
    [RoleAuthorize("MAIN")]
    public IActionResult EvaluateXPath([FromForm] string? sourceFile, [FromForm] string? xpath)
    {
        var (ok, message, count, resultXml) = _xmlService.EvaluateLiveXPath(sourceFile, xpath);
        return Json(new { ok, message, count, resultXml });
    }

    // Tìm kiếm & Lọc nhanh bằng từ ngữ phổ thông dễ hiểu cho trang Quản Trị (/Admin)
    [HttpPost("/api/admin/quick-search")]
    [RoleAuthorize("MAIN")]
    public IActionResult QuickSearchPlainLanguage([FromForm] string? scope, [FromForm] string? keyword)
    {
        var sc = (scope ?? "products").Trim().ToLowerInvariant();
        var rawKw = (keyword ?? string.Empty).Trim();
        var lower = rawKw.ToLowerInvariant();

        if (sc == "orders")
        {
            var orders = _xmlService.GetAllDonHang();
            if (!string.IsNullOrWhiteSpace(lower) && lower != "tất cả" && lower != "xem đơn hàng")
            {
                orders = orders.Where(o =>
                    o.MaDH.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.HoTen.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.SoDienThoai.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.DiaChi.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.TrangThai.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.NgayLap.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    o.ChiTiet.Any(c => c.TenLK.Contains(rawKw, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            return Json(new
            {
                ok = true,
                scope = "orders",
                count = orders.Count,
                message = string.IsNullOrWhiteSpace(rawKw)
                    ? $"Đang hiển thị toàn bộ {orders.Count} đơn đặt hàng."
                    : $"Tìm thấy {orders.Count} đơn đặt hàng phù hợp với \"{rawKw}\".",
                rows = orders.Take(30).Select(o => new
                {
                    maDh = o.MaDH,
                    ngayLap = o.NgayLap,
                    hoTen = o.HoTen,
                    sdt = o.SoDienThoai,
                    trangThai = o.TrangThai,
                    tongTien = o.TongTien
                })
            });
        }

        if (sc == "warranties")
        {
            var list = _xmlService.GetAllWarranties();
            if (!string.IsNullOrWhiteSpace(lower) && lower != "tất cả")
            {
                list = list.Where(w =>
                    w.SerialNumber.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    w.ProductName.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    w.CustomerName.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    w.Phone.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    w.OrderId.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    w.Status.Contains(rawKw, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return Json(new
            {
                ok = true,
                scope = "warranties",
                count = list.Count,
                message = string.IsNullOrWhiteSpace(rawKw)
                    ? $"Đang hiển thị {list.Count} phiếu bảo hành điện tử."
                    : $"Tìm thấy {list.Count} phiếu bảo hành phù hợp với \"{rawKw}\".",
                rows = list.Take(30).Select(w => new
                {
                    serial = w.SerialNumber,
                    tenSp = w.ProductName,
                    khachHang = $"{w.CustomerName} ({w.Phone})",
                    hetHan = w.ExpiryDate,
                    trangThai = w.Status
                })
            });
        }

        if (sc == "vouchers")
        {
            var vouchers = _xmlService.GetAllVouchers();
            if (!string.IsNullOrWhiteSpace(lower) && lower != "tất cả")
            {
                vouchers = vouchers.Where(v =>
                    v.MaCode.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    v.TenKM.Contains(rawKw, StringComparison.OrdinalIgnoreCase) ||
                    v.MoTa.Contains(rawKw, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return Json(new
            {
                ok = true,
                scope = "vouchers",
                count = vouchers.Count,
                message = $"Tìm thấy {vouchers.Count} chương trình mã giảm giá phù hợp.",
                rows = vouchers.Select(v => new
                {
                    maCode = v.MaCode,
                    tenKm = v.TenKM,
                    donToiThieu = v.DonToiThieu,
                    hanSuDung = v.HanSuDung
                })
            });
        }

        // Mặc định: Tìm kiếm bằng ngôn ngữ tự nhiên phổ thông trên Kho Sản Phẩm
        var products = _xmlService.GetAllLinhKien().AsEnumerable();
        var cleaned = lower;

        var categoryAliases = new (string Pattern, string CatCode, string Label)[]
        {
            (@"(card\s*màn\s*hình|card\s*đồ\s*họa|\bvga\b)", "VGA", "Card màn hình"),
            (@"(chip\s*vi\s*xử\s*lý|chip\s*xử\s*lý|vi\s*xử\s*lý|\bchip\b|\bcpu\b)", "CPU", "Chip vi xử lý"),
            (@"(bo\s*mạch\s*chủ|bo\s*mạch|\bmainboard\b|\bmain\b)", "Mainboard", "Bo mạch chủ"),
            (@"(bộ\s*nhớ\s*ram|bộ\s*nhớ\s*trong|\bram\b)", "RAM", "Bộ nhớ RAM"),
            (@"(ổ\s*cứng\s*ssd|ổ\s*cứng|\bssd\b)", "SSD", "Ổ cứng"),
            (@"(nguồn\s*máy\s*tính|bộ\s*nguồn|\bpsu\b)", "PSU", "Nguồn máy tính"),
            (@"(vỏ\s*thùng\s*máy|vỏ\s*máy|vỏ\s*case|\bcase\b)", "Case", "Vỏ máy"),
            (@"(quạt\s*tản\s*nhiệt|tản\s*nhiệt|\bcooler\b)", "Cooler", "Tản nhiệt")
        };

        foreach (var (pattern, catCode, _) in categoryAliases)
        {
            if (Regex.IsMatch(cleaned, pattern, RegexOptions.IgnoreCase))
            {
                products = products.Where(p => p.Loai.Equals(catCode, StringComparison.OrdinalIgnoreCase));
                cleaned = Regex.Replace(cleaned, pattern, " ", RegexOptions.IgnoreCase);
                break;
            }
        }

        // Lọc tồn kho bằng từ ngữ thông thường
        if (Regex.IsMatch(cleaned, @"(sắp\s*hết\s*hàng|sắp\s*hết\s*kho|sắp\s*hết|ít\s*hàng|tồn\s*dưới\s*\d+|dưới\s*8)"))
        {
            products = products.Where(p => p.SoLuongTon < 8);
            cleaned = Regex.Replace(cleaned, @"(sắp\s*hết\s*hàng|sắp\s*hết\s*kho|sắp\s*hết|ít\s*hàng|tồn\s*dưới\s*\d+|dưới\s*8)", " ");
        }
        else if (Regex.IsMatch(cleaned, @"hết\s*hàng"))
        {
            products = products.Where(p => p.SoLuongTon <= 0);
            cleaned = Regex.Replace(cleaned, @"hết\s*hàng", " ");
        }
        else if (Regex.IsMatch(cleaned, @"(còn\s*hàng|sẵn\s*hàng)"))
        {
            products = products.Where(p => p.SoLuongTon > 0);
            cleaned = Regex.Replace(cleaned, @"(còn\s*hàng|sẵn\s*hàng)", " ");
        }

        // Lọc mức giá bằng tiếng Việt tự nhiên: "từ 5 đến 15 triệu", "trên 15 triệu", "dưới 10 triệu"
        var mRange = Regex.Match(cleaned, @"từ\s*(\d+(?:[.,]\d+)?)\s*(?:triệu|tr)?\s*(?:đến|tới|-)\s*(\d+(?:[.,]\d+)?)\s*(triệu|tr)");
        if (mRange.Success &&
            decimal.TryParse(mRange.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var minM) &&
            decimal.TryParse(mRange.Groups[2].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var maxM))
        {
            products = products.Where(p => p.Gia >= minM * 1_000_000m && p.Gia <= maxM * 1_000_000m);
            cleaned = cleaned.Replace(mRange.Value, " ");
        }
        else
        {
            var mOver = Regex.Match(cleaned, @"(?:giá\s*)?(?:trên|lớn\s*hơn|hơn|>)\s*(\d+(?:[.,]\d+)?)\s*(triệu|tr)");
            if (mOver.Success && decimal.TryParse(mOver.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var overM))
            {
                products = products.Where(p => p.Gia > overM * 1_000_000m);
                cleaned = cleaned.Replace(mOver.Value, " ");
            }

            var mUnder = Regex.Match(cleaned, @"(?:giá\s*)?(?:dưới|nhỏ\s*hơn|thấp\s*hơn|<)\s*(\d+(?:[.,]\d+)?)\s*(triệu|tr)");
            if (mUnder.Success && decimal.TryParse(mUnder.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var underM))
            {
                products = products.Where(p => p.Gia < underM * 1_000_000m);
                cleaned = cleaned.Replace(mUnder.Value, " ");
            }
        }

        cleaned = Regex.Replace(cleaned, @"\b(sản\s*phẩm|linh\s*kiện|tất\s*cả|xem|tìm|lọc|có|giá)\b", " ").Trim();
        if (!string.IsNullOrWhiteSpace(cleaned))
        {
            var tokens = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var tk in tokens)
            {
                var term = tk;
                products = products.Where(p =>
                    p.TenLK.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.HangSX.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.MaLK.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.ThongSo.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.MoTa.Contains(term, StringComparison.OrdinalIgnoreCase));
            }
        }

        var matched = products.ToList();
        return Json(new
        {
            ok = true,
            scope = "products",
            count = matched.Count,
            message = string.IsNullOrWhiteSpace(rawKw)
                ? $"Đang hiển thị toàn bộ {matched.Count} sản phẩm trong kho."
                : $"Tìm thấy {matched.Count} sản phẩm phù hợp với từ khóa \"{rawKw}\".",
            rows = matched.Take(35).Select(p => new
            {
                maLk = p.MaLK,
                loai = p.Loai,
                tenLk = p.TenLK,
                hangSx = p.HangSX,
                gia = p.Gia,
                tonKho = p.SoLuongTon,
                hinhAnh = p.HinhAnh
            })
        });
    }

    [HttpGet("backup-sql")]
    public IActionResult DownloadSqlSyncScript()
    {
        var path = _xmlService.GetAppDataFilePath(Path.Combine("Backups", "Sync_SQLServer.sql"));
        if (!System.IO.File.Exists(path))
        {
            _xmlService.RunDataSetBackupAndSqlSync();
        }
        var bytes = System.IO.File.ReadAllBytes(path);
        return File(bytes, "text/plain; charset=utf-8", "Sync_SQLServer.sql");
    }

    [HttpGet("backup-dataset")]
    public IActionResult DownloadDataSetBackupXml()
    {
        var path = _xmlService.GetAppDataFilePath(Path.Combine("Backups", "LinhKien_DataSet_Backup.xml"));
        if (!System.IO.File.Exists(path))
        {
            _xmlService.RunDataSetBackupAndSqlSync();
        }
        var bytes = System.IO.File.ReadAllBytes(path);
        return File(bytes, "application/xml; charset=utf-8", "LinhKien_DataSet_Backup.xml");
    }
}
