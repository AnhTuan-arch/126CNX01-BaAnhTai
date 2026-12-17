using System.Text.Json;
using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

public class AdminController : Controller
{
    private readonly XmlPcStoreService _service;

    public AdminController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Login() => Redirect("/Account/Login?role=MAIN&returnUrl=/Admin");

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.ClearAuthAccount();
        return Redirect("/Account/Login?role=MAIN");
    }

    [HttpGet]
    [RoleAuthorize("MAIN")]
    public IActionResult Index(string? editMaLk = null)
    {
        DataSetSyncReport? report = null;
        if (TempData["DataSetReportJson"] is string reportJson)
        {
            report = JsonSerializer.Deserialize<DataSetSyncReport>(reportJson);
        }

        var vm = new AdminDashboardViewModel
        {
            DanhSachLinhKien = _service.GetAllLinhKien(),
            DanhMuc = _service.GetAllDanhMuc(),
            DanhSachDonHang = _service.GetAllDonHang(),
            DanhSachDanhGia = _service.GetAllReviews(),
            DanhSachVoucher = _service.GetAllVouchers(),
            DanhSachTaiKhoan = _service.GetAllAccounts(),
            BaoCaoSaoLuu = report,
            CurrentAdminName = HttpContext.Session.GetCurrentFullName()
        };

        ViewBag.SuggestedMaLK = _service.SuggestNextMaLK();
        ViewBag.EditItem = !string.IsNullOrWhiteSpace(editMaLk) ? _service.GetLinhKienById(editMaLk) : null;
        return View(vm);
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult SaveLinhKien(LinhKienModel model, string mode = "add", string? insertBeforeMaLk = null)
    {
        var result = mode == "update"
            ? _service.UpdateLinhKien(model)
            : _service.AddOrInsertLinhKien(model, insertBeforeMaLk);

        if (result.Ok) TempData["AdminMessage"] = result.Message;
        else TempData["AdminError"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult DeleteLinhKien(string maLk)
    {
        var (ok, msg) = _service.DeleteLinhKien(maLk);
        if (ok) TempData["AdminMessage"] = msg;
        else TempData["AdminError"] = msg;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult UpdateOrderStatus(string maDh, string trangThai)
    {
        var (ok, msg) = _service.UpdateTrangThaiDonHang(maDh, trangThai);
        if (ok) TempData["AdminMessage"] = msg;
        else TempData["AdminError"] = msg;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult ToggleAccountLock(string username)
    {
        var acting = HttpContext.Session.GetCurrentUsername();
        var (ok, msg) = _service.ToggleAccountLock(username, acting);
        if (ok) TempData["AdminMessage"] = msg;
        else TempData["AdminError"] = msg;

        return Redirect("/Admin#accounts");
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult SyncDataSet()
    {
        var report = _service.RunDataSetBackupAndSqlSync();
        TempData["DataSetReportJson"] = JsonSerializer.Serialize(report);
        if (report.Success) TempData["AdminMessage"] = report.Message;
        else TempData["AdminError"] = report.Message;

        return Redirect("/Admin#xml-inspector");
    }

    [HttpPost]
    [RoleAuthorize("MAIN")]
    public IActionResult RestoreDataSet()
    {
        var (ok, msg) = _service.RestoreLinhKienFromDataSetBackup();
        if (ok) TempData["AdminMessage"] = msg;
        else TempData["AdminError"] = msg;

        return Redirect("/Admin#xml-inspector");
    }
}
