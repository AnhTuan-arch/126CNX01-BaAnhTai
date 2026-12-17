using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

public class ProductsController : Controller
{
    private readonly XmlPcStoreService _service;

    public ProductsController(XmlPcStoreService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index(string? tuKhoa, string? loai, string? hang, string? mucGia, string? sapXep)
    {
        var all = _service.GetAllLinhKien();
        var filtered = _service.SearchAndFilterLinhKien(tuKhoa, loai, hang, sapXep, mucGia);

        var vm = new ProductCatalogViewModel
        {
            DanhSachLinhKien = filtered,
            DanhMuc = _service.GetAllDanhMuc(),
            CacHangSX = all.Select(x => x.HangSX).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList(),
            TuKhoa = tuKhoa,
            LoaiDangChon = loai,
            HangDangChon = hang,
            MucGia = mucGia,
            SapXep = sapXep,
            TongSoKho = all.Count
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Detail(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return RedirectToAction(nameof(Index));

        var item = _service.GetLinhKienById(id);
        if (item is null) return RedirectToAction(nameof(Index));

        var all = _service.GetAllLinhKien();
        var danhMuc = _service.GetAllDanhMuc()
            .FirstOrDefault(x => x.MaLoai.Equals(item.Loai, StringComparison.OrdinalIgnoreCase));

        var sameCat = all
            .Where(x => x.Loai.Equals(item.Loai, StringComparison.OrdinalIgnoreCase) && x.MaLK != item.MaLK)
            .Take(3)
            .ToList();

        var crossSell = all
            .Where(x => !x.Loai.Equals(item.Loai, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(x => x.NoiBat)
            .Take(4)
            .ToList();

        var gallery = new List<string> { item.HinhAnh };
        foreach (var rel in sameCat.Select(x => x.HinhAnh))
        {
            if (!gallery.Contains(rel)) gallery.Add(rel);
        }
        if (!gallery.Contains("/images/real-parts/hero-rig-1.jpg"))
            gallery.Add("/images/real-parts/hero-rig-1.jpg");
        if (!gallery.Contains("/images/real-parts/combo-workstation.jpg"))
            gallery.Add("/images/real-parts/combo-workstation.jpg");

        var reviews = _service.GetReviewsByMaLK(item.MaLK);

        var vm = new ProductDetailViewModel
        {
            SanPham = item,
            TenDanhMuc = danhMuc?.TenHienThi ?? item.Loai,
            GalleryImages = gallery.Take(4).ToList(),
            DanhSachDanhGia = reviews,
            DiemTrungBinh = _service.GetAverageRating(item.MaLK),
            SanPhamCungLoai = sameCat,
            GoiYMuaKem = crossSell
        };

        return View(vm);
    }

    [HttpPost]
    [RoleAuthorize("CUSTOMER", "STAFF", "MAIN")]
    public IActionResult AddReview(string maLk, string? hoTen, int soSao, string tieuDe, string noiDung)
    {
        if (string.IsNullOrWhiteSpace(maLk)) return RedirectToAction(nameof(Index));

        var authorName = string.IsNullOrWhiteSpace(hoTen)
            ? HttpContext.Session.GetCurrentFullName()
            : hoTen;

        _service.AddReview(maLk, authorName, soSao, tieuDe, noiDung);
        TempData["ToastSuccess"] = "Cảm ơn bạn đã gửi đánh giá sản phẩm!";
        return Redirect($"/Products/Detail/{maLk}#reviews");
    }
}
