using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BaAnhTai.Models;

namespace BaAnhTai.Services;

public static class PasswordHashHelper
{
    public static string ComputeSha256(string rawPassword)
    {
        var bytes = Encoding.UTF8.GetBytes(rawPassword ?? string.Empty);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

public static class SessionCartExtensions
{
    private const string CartKey = "BA_ANH_TAI_CART";
    private const string CompareKey = "BA_ANH_TAI_COMPARE";
    private const string VoucherKey = "BA_ANH_TAI_VOUCHER";

    // RBAC 4-Role Session Keys
    public const string AuthUserKey = "BA_ANH_TAI_AUTH_USER";
    public const string AuthNameKey = "BA_ANH_TAI_AUTH_NAME";
    public const string AuthRoleKey = "BA_ANH_TAI_AUTH_ROLE";
    public const string AuthPhoneKey = "BA_ANH_TAI_AUTH_PHONE";
    public const string AuthEmailKey = "BA_ANH_TAI_AUTH_EMAIL";

    public static List<CartItemModel> GetCart(this ISession session)
    {
        var json = session.GetString(CartKey);
        if (string.IsNullOrWhiteSpace(json)) return new List<CartItemModel>();
        return JsonSerializer.Deserialize<List<CartItemModel>>(json) ?? new List<CartItemModel>();
    }

    public static void SaveCart(this ISession session, List<CartItemModel> cart)
    {
        session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }

    public static int GetCartTotalQuantity(this ISession session) =>
        session.GetCart().Sum(x => x.SoLuong);

    public static List<string> GetCompareIds(this ISession session)
    {
        var json = session.GetString(CompareKey);
        if (string.IsNullOrWhiteSpace(json)) return new List<string>();
        return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
    }

    public static void SaveCompareIds(this ISession session, List<string> ids)
    {
        session.SetString(CompareKey, JsonSerializer.Serialize(ids.Distinct(StringComparer.OrdinalIgnoreCase).Take(3).ToList()));
    }

    public static string? GetAppliedVoucher(this ISession session) => session.GetString(VoucherKey);

    public static void SetAppliedVoucher(this ISession session, string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            session.Remove(VoucherKey);
        else
            session.SetString(VoucherKey, code.Trim().ToUpperInvariant());
    }

    // ── Auth & Role Helpers (GUEST / CUSTOMER / STAFF / MAIN) ────────────────
    public static bool IsLoggedIn(this ISession session) =>
        !string.IsNullOrWhiteSpace(session.GetString(AuthUserKey));

    public static string GetCurrentRole(this ISession session)
    {
        var role = session.GetString(AuthRoleKey);
        return string.IsNullOrWhiteSpace(role) ? "GUEST" : role.ToUpperInvariant();
    }

    public static string GetCurrentUsername(this ISession session) =>
        session.GetString(AuthUserKey) ?? string.Empty;

    public static string GetCurrentFullName(this ISession session) =>
        session.GetString(AuthNameKey) ?? "Khách vãng lai";

    public static string GetCurrentPhone(this ISession session) =>
        session.GetString(AuthPhoneKey) ?? string.Empty;

    public static void SetAuthAccount(this ISession session, AccountModel account)
    {
        session.SetString(AuthUserKey, account.Username);
        session.SetString(AuthNameKey, account.FullName);
        session.SetString(AuthRoleKey, account.Role.ToUpperInvariant());
        session.SetString(AuthPhoneKey, account.Phone ?? string.Empty);
        session.SetString(AuthEmailKey, account.Email ?? string.Empty);
    }

    public static void ClearAuthAccount(this ISession session)
    {
        session.Remove(AuthUserKey);
        session.Remove(AuthNameKey);
        session.Remove(AuthRoleKey);
        session.Remove(AuthPhoneKey);
        session.Remove(AuthEmailKey);
    }
}
