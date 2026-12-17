using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BaAnhTai.Services;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class RoleAuthorizeAttribute : TypeFilterAttribute
{
    public RoleAuthorizeAttribute(params string[] allowedRoles)
        : base(typeof(RoleAuthorizeFilter))
    {
        Arguments = new object[] { allowedRoles };
    }
}

public sealed class RoleAuthorizeFilter : IActionFilter
{
    private readonly string[] _allowedRoles;
    private readonly XmlPcStoreService _service;

    public RoleAuthorizeFilter(string[] allowedRoles, XmlPcStoreService service)
    {
        _allowedRoles = allowedRoles;
        _service = service;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var session = http.Session;
        var isAjax = http.Request.Headers.XRequestedWith == "XMLHttpRequest" ||
                     http.Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

        if (!session.IsLoggedIn())
        {
            var returnUrl = http.Request.Method.Equals("GET", StringComparison.OrdinalIgnoreCase)
                ? $"{http.Request.Path}{http.Request.QueryString}"
                : (http.Request.Headers.Referer.FirstOrDefault() ?? "/");

            if (isAjax)
            {
                context.Result = new JsonResult(new
                {
                    ok = false,
                    requireLogin = true,
                    message = "Vui lòng đăng nhập tài khoản để mua sắm và sử dụng tính năng này!",
                    loginUrl = $"/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}"
                });
                return;
            }

            if (context.Controller is Controller ctrl)
            {
                ctrl.TempData["AuthError"] = "Vui lòng đăng nhập tài khoản để sử dụng tính năng này.";
            }

            context.Result = new RedirectResult($"/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}");
            return;
        }

        // Kiểm tra thời gian thực xem tài khoản có bị khóa bởi Admin không
        var username = session.GetCurrentUsername();
        var liveAccount = _service.GetAccountByUsername(username);
        if (liveAccount is null || liveAccount.IsLocked)
        {
            session.ClearAuthAccount();
            if (isAjax)
            {
                context.Result = new JsonResult(new
                {
                    ok = false,
                    requireLogin = true,
                    message = "Tài khoản của bạn đã bị khóa hoặc hết hiệu lực.",
                    loginUrl = "/Account/Login"
                });
                return;
            }

            if (context.Controller is Controller c2)
            {
                c2.TempData["AuthError"] = "Tài khoản của bạn đã bị tạm khóa. Vui lòng liên hệ Quản trị viên.";
            }
            context.Result = new RedirectResult("/Account/Login");
            return;
        }

        var currentRole = liveAccount.Role.ToUpperInvariant();
        if (_allowedRoles.Length > 0 && !_allowedRoles.Any(r => r.Equals(currentRole, StringComparison.OrdinalIgnoreCase)))
        {
            if (isAjax)
            {
                context.Result = new JsonResult(new
                {
                    ok = false,
                    forbidden = true,
                    message = "Vai trò tài khoản hiện tại của bạn không có quyền thực hiện thao tác này."
                });
                return;
            }

            context.Result = new RedirectResult("/Account/AccessDenied");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
