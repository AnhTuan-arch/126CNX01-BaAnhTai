using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

public class AccountController : Controller
{
    private readonly XmlPcStoreService _service;

    public AccountController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Login(string tab = "login", string role = "CUSTOMER", string? returnUrl = null)
    {
        ViewBag.ActiveTab = tab;
        ViewBag.SelectedRole = role.ToUpperInvariant();
        ViewBag.ReturnUrl = NormalizeReturnUrl(returnUrl);
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password, string selectedRole = "CUSTOMER", string? returnUrl = null)
    {
        var safeReturn = NormalizeReturnUrl(returnUrl);
        var (ok, msg, acc) = _service.AuthenticateAccount(username, password, selectedRole);
        if (!ok || acc is null)
        {
            TempData["AuthError"] = msg;
            ViewBag.ActiveTab = "login";
            ViewBag.SelectedRole = selectedRole.ToUpperInvariant();
            ViewBag.ReturnUrl = safeReturn;
            ViewBag.EnteredUsername = username;
            return View();
        }

        HttpContext.Session.SetAuthAccount(acc);
        TempData["ToastSuccess"] = msg;

        if (!string.IsNullOrWhiteSpace(safeReturn) && safeReturn != "/" && !safeReturn.StartsWith("/Account", StringComparison.OrdinalIgnoreCase))
        {
            return Redirect(safeReturn);
        }

        return acc.Role.ToUpperInvariant() switch
        {
            "MAIN" => Redirect("/Admin"),
            "STAFF" => Redirect("/Staff"),
            _ => Redirect("/Products")
        };
    }

    [HttpPost]
    public IActionResult Register(
        string username, string password, string confirmPassword,
        string fullName, string phone, string? email = null, string? address = null, string? returnUrl = null)
    {
        var safeReturn = NormalizeReturnUrl(returnUrl);
        var (ok, msg, acc) = _service.RegisterCustomerAccount(username, password, confirmPassword, fullName, phone, email, address);
        if (!ok || acc is null)
        {
            TempData["AuthError"] = msg;
            ViewBag.ActiveTab = "register";
            ViewBag.SelectedRole = "CUSTOMER";
            ViewBag.ReturnUrl = safeReturn;
            ViewBag.RegUsername = username;
            ViewBag.RegFullName = fullName;
            ViewBag.RegPhone = phone;
            ViewBag.RegEmail = email;
            ViewBag.RegAddress = address;
            return View("Login");
        }

        HttpContext.Session.SetAuthAccount(acc);
        TempData["ToastSuccess"] = msg;
        return Redirect(!string.IsNullOrWhiteSpace(safeReturn) ? safeReturn : "/Products");
    }

    [HttpPost]
    public IActionResult ForgotPassword(
        string username, string phoneOrEmail, string newPassword, string confirmPassword, string? returnUrl = null)
    {
        var safeReturn = NormalizeReturnUrl(returnUrl);
        var (ok, msg) = _service.ResetPasswordByContact(username, phoneOrEmail, newPassword, confirmPassword);
        if (!ok)
        {
            TempData["AuthError"] = msg;
            ViewBag.ActiveTab = "forgot";
            ViewBag.ReturnUrl = safeReturn;
            return View("Login");
        }

        TempData["AuthSuccess"] = msg;
        ViewBag.ActiveTab = "login";
        ViewBag.ReturnUrl = safeReturn;
        ViewBag.EnteredUsername = username;
        return View("Login");
    }

    [HttpPost]
    public IActionResult BrowseAsGuest()
    {
        HttpContext.Session.ClearAuthAccount();
        TempData["ToastSuccess"] = "Bạn đang xem cửa hàng với tư cách Khách vãng lai.";
        return Redirect("/Products");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.ClearAuthAccount();
        TempData["ToastSuccess"] = "Đã đăng xuất tài khoản.";
        return Redirect("/");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private static string? NormalizeReturnUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        return url.StartsWith('/') && !url.StartsWith("//") ? url : null;
    }
}
