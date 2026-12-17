using System.Text;
using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

[RoleAuthorize("CUSTOMER", "STAFF", "MAIN")]
public class BuilderController : Controller
{
    private readonly XmlPcStoreService _service;

    public BuilderController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult ExportXml([FromForm] string codes, [FromForm] string? buildName = null)
    {
        var codeList = (codes ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var xml = _service.ExportBuildConfigXml(codeList, buildName);
        return File(Encoding.UTF8.GetBytes(xml), "application/xml", "CauHinhPC_BaAnhTai.xml");
    }

    [HttpPost]
    public async Task<IActionResult> ImportXml(IFormFile? xmlFile, [FromForm] string? rawXml = null)
    {
        var content = rawXml;
        if (xmlFile is not null && xmlFile.Length > 0)
        {
            using var reader = new StreamReader(xmlFile.OpenReadStream(), Encoding.UTF8);
            content = await reader.ReadToEndAsync();
        }

        var (ok, message, items, warnings) = _service.ValidateAndImportBuildXml(content ?? string.Empty);
        return Json(new { ok, message, items, warnings });
    }
}

public class CompareController : Controller
{
    private readonly XmlPcStoreService _service;

    public CompareController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index(
        string? add = null,
        string? tuKhoa = null,
        string? loai = null,
        string? hang = null,
        string? mucGia = null,
        string? sapXep = null)
    {
        var all = _service.GetAllLinhKien();
        var danhMuc = _service.GetAllDanhMuc();
        var ids = HttpContext.Session.GetCompareIds();

        // Lọc lại các mã còn hợp lệ và đảm bảo cùng loại với phần tử đầu tiên
        var validSelected = new List<LinhKienModel>();
        foreach (var id in ids)
        {
            var found = all.FirstOrDefault(x => x.MaLK.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (found is null) continue;
            if (validSelected.Count == 0 || validSelected[0].Loai.Equals(found.Loai, StringComparison.OrdinalIgnoreCase))
            {
                validSelected.Add(found);
            }
        }

        // Nếu người dùng truyền ?add=LKxxx trên URL
        if (!string.IsNullOrWhiteSpace(add))
        {
            var itemToAdd = all.FirstOrDefault(x => x.MaLK.Equals(add.Trim(), StringComparison.OrdinalIgnoreCase));
            if (itemToAdd is not null)
            {
                if (validSelected.Count > 0 && !validSelected[0].Loai.Equals(itemToAdd.Loai, StringComparison.OrdinalIgnoreCase))
                {
                    var curCatName = danhMuc.FirstOrDefault(d => d.MaLoai == validSelected[0].Loai)?.TenHienThi ?? validSelected[0].Loai;
                    TempData["ToastError"] = $"Chỉ có thể so sánh các linh kiện cùng loại! Bạn đang so sánh nhóm {curCatName} — hãy bấm \"Xóa bảng so sánh\" nếu muốn đổi sang nhóm khác.";
                }
                else if (!validSelected.Any(x => x.MaLK.Equals(itemToAdd.MaLK, StringComparison.OrdinalIgnoreCase)))
                {
                    if (validSelected.Count >= 3) validSelected.RemoveAt(0);
                    validSelected.Add(itemToAdd);
                    TempData["ToastSuccess"] = $"Đã thêm {itemToAdd.TenLK} vào bảng so sánh ({validSelected.Count}/3).";
                }
            }
        }

        // Lưu lại đúng danh sách thực tế (KHÔNG tự nạp dữ liệu mẫu!)
        HttpContext.Session.SaveCompareIds(validSelected.Select(x => x.MaLK).ToList());

        var lockedCat = validSelected.Count > 0 ? validSelected[0].Loai : null;
        var lockedCatName = lockedCat is not null
            ? (danhMuc.FirstOrDefault(d => d.MaLoai.Equals(lockedCat, StringComparison.OrdinalIgnoreCase))?.TenHienThi ?? lockedCat)
            : null;

        // Nếu đang có sản phẩm trong bảng so sánh và người dùng chưa chọn bộ lọc loại khác, ưu tiên lọc đúng nhóm cùng loại
        var effectiveLoai = !string.IsNullOrWhiteSpace(loai) ? loai : lockedCat;
        var filtered = _service.SearchAndFilterLinhKien(tuKhoa, effectiveLoai, hang, sapXep, mucGia);
        var brands = all.Select(x => x.HangSX).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
        var ratings = validSelected.ToDictionary(x => x.MaLK, x => _service.GetAverageRating(x.MaLK));

        return View(new CompareViewModel
        {
            DanhSachSoSanh = validSelected,
            DanhSachGoiYLoc = filtered,
            TatCaLinhKien = all,
            DanhMuc = danhMuc,
            CacHangSX = brands,
            DiemDanhGia = ratings,
            LockedCategory = lockedCat,
            LockedCategoryName = lockedCatName,
            TuKhoa = tuKhoa,
            LoaiLoc = effectiveLoai,
            HangLoc = hang,
            MucGia = mucGia,
            SapXep = sapXep
        });
    }

    [HttpPost]
    public IActionResult Add(string maLk, string? returnUrl = null)
    {
        var all = _service.GetAllLinhKien();
        var target = all.FirstOrDefault(x => x.MaLK.Equals((maLk ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));
        var ids = HttpContext.Session.GetCompareIds();
        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest" ||
                     Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

        if (target is null)
        {
            if (isAjax) return Json(new { ok = false, compareCount = ids.Count, message = "Không tìm thấy linh kiện cần so sánh." });
            TempData["ToastError"] = "Không tìm thấy linh kiện cần so sánh.";
            return Redirect(returnUrl ?? "/Compare");
        }

        var currentItems = ids
            .Select(id => all.FirstOrDefault(x => x.MaLK.Equals(id, StringComparison.OrdinalIgnoreCase)))
            .Where(x => x is not null)
            .Cast<LinhKienModel>()
            .ToList();

        // Ràng buộc chỉ cho phép so sánh các linh kiện CÙNG LOẠI
        if (currentItems.Count > 0 && !currentItems[0].Loai.Equals(target.Loai, StringComparison.OrdinalIgnoreCase))
        {
            var errMsg = $"Chỉ được so sánh linh kiện cùng loại! Bảng so sánh đang có nhóm [{currentItems[0].Loai}], không thể thêm [{target.Loai}]. Hãy vào trang So sánh bấm Xóa tất cả nếu muốn đổi nhóm.";
            if (isAjax)
            {
                return Json(new { ok = false, compareCount = currentItems.Count, message = errMsg });
            }
            TempData["ToastError"] = errMsg;
            return Redirect(returnUrl ?? "/Compare");
        }

        if (!currentItems.Any(x => x.MaLK.Equals(target.MaLK, StringComparison.OrdinalIgnoreCase)))
        {
            if (currentItems.Count >= 3) currentItems.RemoveAt(0);
            currentItems.Add(target);
            HttpContext.Session.SaveCompareIds(currentItems.Select(x => x.MaLK).ToList());
        }

        if (isAjax)
        {
            return Json(new
            {
                ok = true,
                compareCount = currentItems.Count,
                message = $"Đã đưa [{target.Loai}] {target.TenLK} vào bảng So sánh ({currentItems.Count}/3)!"
            });
        }

        return Redirect(returnUrl ?? "/Compare");
    }

    [HttpPost]
    public IActionResult Remove(string maLk)
    {
        var ids = HttpContext.Session.GetCompareIds();
        ids.RemoveAll(x => x.Equals(maLk, StringComparison.OrdinalIgnoreCase));
        HttpContext.Session.SaveCompareIds(ids);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        HttpContext.Session.SaveCompareIds(new List<string>());
        TempData["ToastSuccess"] = "Đã xóa sạch bảng so sánh. Bạn có thể chọn nhóm linh kiện mới!";
        return RedirectToAction(nameof(Index));
    }
}

public class DealsController : Controller
{
    private readonly XmlPcStoreService _service;

    public DealsController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new DealsViewModel
        {
            DanhSachCombo = _service.GetAllCombos(),
            DanhSachVoucher = _service.GetAllVouchers()
        };
        return View(vm);
    }
}

public class NewsController : Controller
{
    private readonly XmlPcStoreService _service;

    public NewsController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var articles = await _service.GetTechNewsRssAsync(6);
        return View(articles);
    }
}

public class OrdersController : Controller
{
    private readonly XmlPcStoreService _service;

    public OrdersController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Detail(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return RedirectToAction(nameof(Track));

        var order = _service.GetAllDonHang()
            .FirstOrDefault(x => x.MaDH.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

        if (order is null)
        {
            TempData["ToastError"] = $"Không tìm thấy đơn hàng mã {id}.";
            return RedirectToAction(nameof(Track));
        }

        var serials = _service.GetAllWarranties()
            .Where(w => w.OrderId.Equals(order.MaDH, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var images = _service.GetAllLinhKien()
            .ToDictionary(x => x.MaLK, x => x.HinhAnh, StringComparer.OrdinalIgnoreCase);

        return View(new OrderDetailViewModel
        {
            DonHang = order,
            Serials = serials,
            ProductImages = images
        });
    }

    [HttpGet]
    public IActionResult Track(string? q)
    {
        var isGuest = !HttpContext.Session.IsLoggedIn();
        var role = HttpContext.Session.GetCurrentRole();
        var hasQuery = !string.IsNullOrWhiteSpace(q);

        List<DonHangModel> orders;
        List<WarrantyModel> warranties;

        if (isGuest)
        {
            orders = hasQuery ? _service.TrackOrders(q, exactMatchOnly: true) : new List<DonHangModel>();
            warranties = hasQuery ? _service.LookupWarrantiesExact(q) : new List<WarrantyModel>();
        }
        else if (hasQuery)
        {
            orders = _service.TrackOrders(q, exactMatchOnly: false);
            warranties = _service.LookupWarrantiesExact(q);
        }
        else if (role == "CUSTOMER")
        {
            var myPhone = HttpContext.Session.GetCurrentPhone();
            orders = !string.IsNullOrWhiteSpace(myPhone)
                ? _service.TrackOrders(myPhone, exactMatchOnly: true)
                : new List<DonHangModel>();
            warranties = !string.IsNullOrWhiteSpace(myPhone)
                ? _service.LookupWarrantiesExact(myPhone)
                : new List<WarrantyModel>();
        }
        else
        {
            orders = _service.GetAllDonHang().Take(5).ToList();
            warranties = _service.GetAllWarranties().Take(6).ToList();
        }

        return View(new OrderTrackViewModel
        {
            TuKhoa = q,
            DaTraCuu = hasQuery,
            IsGuest = isGuest,
            KetQua = orders,
            KetQuaBaoHanh = warranties
        });
    }
}

[RoleAuthorize("CUSTOMER", "STAFF", "MAIN")]
public class CustomerController : Controller
{
    private readonly XmlPcStoreService _service;

    public CustomerController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var username = HttpContext.Session.GetCurrentUsername();
        var acc = _service.GetAccountByUsername(username);
        if (acc is null) return Redirect("/Account/Login");

        var myOrders = !string.IsNullOrWhiteSpace(acc.Phone)
            ? _service.TrackOrders(acc.Phone, exactMatchOnly: true)
            : new List<DonHangModel>();

        var myWarranties = !string.IsNullOrWhiteSpace(acc.Phone)
            ? _service.LookupWarrantiesExact(acc.Phone)
            : new List<WarrantyModel>();

        var myReviews = _service.GetAllReviews()
            .Where(r => r.HoTen.Equals(acc.FullName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return View(new CustomerPortalViewModel
        {
            Account = acc,
            MyOrders = myOrders,
            MyWarranties = myWarranties,
            MyReviews = myReviews
        });
    }

    [HttpPost]
    public IActionResult UpdateProfile(
        string fullName, string phone, string email, string address,
        string? currentPassword, string? newPassword)
    {
        var username = HttpContext.Session.GetCurrentUsername();
        var (ok, msg) = _service.UpdateAccountProfile(username, fullName, phone, email, address, currentPassword, newPassword);
        if (ok)
        {
            var updated = _service.GetAccountByUsername(username);
            if (updated is not null) HttpContext.Session.SetAuthAccount(updated);
            TempData["ToastSuccess"] = msg;
        }
        else
        {
            TempData["ToastError"] = msg;
        }

        return RedirectToAction(nameof(Index));
    }
}

[RoleAuthorize("STAFF", "MAIN")]
public class StaffController : Controller
{
    private readonly XmlPcStoreService _service;

    public StaffController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var username = HttpContext.Session.GetCurrentUsername();
        var acc = _service.GetAccountByUsername(username) ?? new AccountModel { Username = username, Role = "STAFF" };
        var allParts = _service.GetAllLinhKien();

        return View(new StaffPortalViewModel
        {
            StaffAccount = acc,
            OnlineOrders = _service.GetAllDonHang(),
            OutOfStockItems = allParts.Where(x => x.SoLuongTon <= 0).ToList(),
            LowStockItems = allParts.Where(x => x.SoLuongTon > 0 && x.SoLuongTon < 10).OrderBy(x => x.SoLuongTon).ToList(),
            RecentWarranties = _service.GetAllWarranties()
        });
    }

    [HttpPost]
    public IActionResult UpdateOrderStatus(string maDh, string trangThai)
    {
        var (ok, msg) = _service.UpdateTrangThaiDonHang(maDh, trangThai);
        if (ok) TempData["ToastSuccess"] = msg;
        else TempData["ToastError"] = msg;
        return RedirectToAction(nameof(Index));
    }
}
