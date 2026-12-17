using System.Diagnostics;
using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

public class HomeController : Controller
{
    private readonly XmlPcStoreService _service;

    public HomeController(XmlPcStoreService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var allItems = _service.GetAllLinhKien();
        var combos = _service.GetAllCombos();
        var news = await _service.GetTechNewsRssAsync(3);

        var vm = new HomeViewModel
        {
            LinhKienNoiBat = allItems.Where(x => x.NoiBat).Take(6).ToList(),
            LinhKienMoi = allItems.Take(8).ToList(),
            DanhMuc = _service.GetAllDanhMuc(),
            ComboNoiBat = combos,
            TinTucMoi = news,
            TongSoLinhKienKho = allItems.Count,
            TongSoCombo = combos.Count
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult BaoGiaXslt(string? loai)
    {
        var html = _service.TransformPriceQuoteToHtml(loai);
        return Content(html, "text/html; charset=utf-8");
    }

    [HttpGet]
    public IActionResult HoaDonXslt(string? maDh, string? mau = "le")
    {
        var html = _service.TransformInvoiceToHtml(maDh, mau);
        return Content(html, "text/html; charset=utf-8");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
