using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

[RoleAuthorize("CUSTOMER", "STAFF", "MAIN")]
public class CartController : Controller
{
    private readonly XmlPcStoreService _service;

    public CartController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var items = HttpContext.Session.GetCart();
        var subTotal = items.Sum(x => x.ThanhTien);
        var appliedCode = HttpContext.Session.GetAppliedVoucher();
        decimal discount = 0m;
        string? voucherMsg = null;

        if (!string.IsNullOrWhiteSpace(appliedCode) && subTotal > 0)
        {
            var eval = _service.EvaluateVoucher(appliedCode, subTotal);
            if (eval.Valid)
            {
                discount = eval.Discount;
                voucherMsg = eval.Message;
            }
            else
            {
                voucherMsg = eval.Message;
                HttpContext.Session.SetAppliedVoucher(null);
                appliedCode = null;
            }
        }

        var currentAcc = _service.GetAccountByUsername(HttpContext.Session.GetCurrentUsername());

        var vm = new CartViewModel
        {
            Items = items,
            Vouchers = _service.GetAllVouchers(),
            AppliedVoucherCode = appliedCode,
            DiscountAmount = discount,
            VoucherMessage = voucherMsg,
            CurrentAccount = currentAcc
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Add(string maLk, int soLuong = 1, bool buyNow = false, string? returnUrl = null)
    {
        var item = _service.GetLinhKienById(maLk);
        if (item is null)
        {
            TempData["ToastError"] = $"Không tìm thấy sản phẩm {maLk}.";
            return Redirect(returnUrl ?? "/Products");
        }

        var cart = HttpContext.Session.GetCart();
        var existing = cart.FirstOrDefault(x => x.MaLK.Equals(item.MaLK, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            existing.SoLuong = Math.Min(item.SoLuongTon > 0 ? item.SoLuongTon : 20, Math.Max(1, existing.SoLuong + Math.Max(1, soLuong)));
        }
        else
        {
            cart.Add(new CartItemModel
            {
                MaLK = item.MaLK,
                TenLK = item.TenLK,
                Loai = item.Loai,
                DonGia = item.Gia,
                SoLuong = Math.Max(1, soLuong),
                HinhAnh = item.HinhAnh
            });
        }

        HttpContext.Session.SaveCart(cart);

        if (!buyNow && (Request.Headers.XRequestedWith == "XMLHttpRequest" ||
            Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase)))
        {
            return Json(new
            {
                ok = true,
                message = $"Đã thêm {item.TenLK} vào giỏ hàng!",
                cartCount = cart.Sum(x => x.SoLuong)
            });
        }

        TempData["ToastSuccess"] = $"Đã thêm {item.TenLK} vào giỏ hàng.";
        return Redirect(buyNow ? "/Cart" : (returnUrl ?? "/Cart"));
    }

    [HttpPost]
    public IActionResult AddBuild([FromForm] List<string> maLks)
    {
        if (maLks is null || maLks.Count == 0)
        {
            TempData["ToastError"] = "Vui lòng chọn ít nhất một linh kiện trong cấu hình.";
            return Redirect("/Builder");
        }

        var cart = HttpContext.Session.GetCart();
        var added = 0;

        foreach (var code in maLks.Where(c => !string.IsNullOrWhiteSpace(c)))
        {
            var lk = _service.GetLinhKienById(code);
            if (lk is null) continue;

            var existing = cart.FirstOrDefault(x => x.MaLK == lk.MaLK);
            if (existing is not null) existing.SoLuong += 1;
            else
            {
                cart.Add(new CartItemModel
                {
                    MaLK = lk.MaLK,
                    TenLK = lk.TenLK,
                    Loai = lk.Loai,
                    DonGia = lk.Gia,
                    SoLuong = 1,
                    HinhAnh = lk.HinhAnh
                });
            }
            added++;
        }

        HttpContext.Session.SaveCart(cart);
        TempData["ToastSuccess"] = $"Đã thêm trọn bộ cấu hình ({added} linh kiện) vào giỏ hàng!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult AddCombo(string maCombo)
    {
        var combo = _service.GetAllCombos()
            .FirstOrDefault(x => x.MaCombo.Equals(maCombo, StringComparison.OrdinalIgnoreCase));

        if (combo is null)
        {
            TempData["ToastError"] = "Không tìm thấy gói Combo PC yêu cầu.";
            return Redirect("/Deals");
        }

        var cart = HttpContext.Session.GetCart();
        foreach (var lk in combo.LinhKien)
        {
            var existing = cart.FirstOrDefault(x => x.MaLK == lk.MaLK);
            if (existing is not null) existing.SoLuong += 1;
            else
            {
                cart.Add(new CartItemModel
                {
                    MaLK = lk.MaLK,
                    TenLK = lk.TenLK,
                    Loai = lk.Loai,
                    DonGia = lk.Gia,
                    SoLuong = 1,
                    HinhAnh = lk.HinhAnh
                });
            }
        }

        HttpContext.Session.SaveCart(cart);
        HttpContext.Session.SetAppliedVoucher("BUILDPC5");
        TempData["ToastSuccess"] = $"Đã thêm trọn bộ \"{combo.TenCombo}\" vào giỏ hàng kèm mã ưu đãi cấu hình!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult ApplyVoucher(string voucherCode)
    {
        var cart = HttpContext.Session.GetCart();
        var subTotal = cart.Sum(x => x.ThanhTien);
        var eval = _service.EvaluateVoucher(voucherCode, subTotal);

        if (eval.Valid)
        {
            HttpContext.Session.SetAppliedVoucher(voucherCode);
            TempData["ToastSuccess"] = eval.Message;
        }
        else
        {
            TempData["ToastError"] = eval.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult RemoveVoucher()
    {
        HttpContext.Session.SetAppliedVoucher(null);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult UpdateQuantity(string maLk, int soLuong)
    {
        var cart = HttpContext.Session.GetCart();
        var existing = cart.FirstOrDefault(x => x.MaLK == maLk);
        if (existing is not null)
        {
            if (soLuong <= 0) cart.Remove(existing);
            else existing.SoLuong = soLuong;
            HttpContext.Session.SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(string maLk)
    {
        var cart = HttpContext.Session.GetCart();
        cart.RemoveAll(x => x.MaLK == maLk);
        HttpContext.Session.SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        HttpContext.Session.SaveCart(new List<CartItemModel>());
        HttpContext.Session.SetAppliedVoucher(null);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Checkout(string hoTen, string soDienThoai, string? email, string diaChi, string? ghiChu)
    {
        var cart = HttpContext.Session.GetCart();
        if (cart.Count == 0)
        {
            TempData["ToastError"] = "Giỏ hàng đang trống, vui lòng chọn sản phẩm trước khi thanh toán.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(soDienThoai) || string.IsNullOrWhiteSpace(diaChi))
        {
            TempData["ToastError"] = "Vui lòng điền đầy đủ Họ tên, Số điện thoại và Địa chỉ nhận hàng.";
            return RedirectToAction(nameof(Index));
        }

        var subTotal = cart.Sum(x => x.ThanhTien);
        var code = HttpContext.Session.GetAppliedVoucher();
        var eval = _service.EvaluateVoucher(code, subTotal);
        var discount = eval.Valid ? eval.Discount : 0m;

        var (ok, msg, maDh) = _service.CreateDonHang(hoTen, soDienThoai, email, diaChi, ghiChu, cart, discount, eval.Valid ? code : null);
        if (!ok)
        {
            TempData["ToastError"] = msg;
            return RedirectToAction(nameof(Index));
        }

        HttpContext.Session.SaveCart(new List<CartItemModel>());
        HttpContext.Session.SetAppliedVoucher(null);
        TempData["ToastSuccess"] = msg;
        return Redirect($"/Orders/Detail/{maDh}");
    }
}
