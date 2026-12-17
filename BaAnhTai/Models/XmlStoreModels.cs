namespace BaAnhTai.Models;

public class AccountModel
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Role { get; set; } = "CUSTOMER"; // CUSTOMER | STAFF | MAIN
    public bool IsLocked { get; set; }
    public string CreatedAt { get; set; } = string.Empty;

    public string RoleDisplayName => Role.ToUpperInvariant() switch
    {
        "MAIN" => "Quản trị viên (MAIN)",
        "STAFF" => "Nhân viên (STAFF)",
        "CUSTOMER" => "Khách hàng",
        _ => "Khách vãng lai"
    };
}

public class WarrantyModel
{
    public string SerialNumber { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PurchaseDate { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; } = 36;
    public string Status { get; set; } = "Đang hiệu lực";
    public string Note { get; set; } = string.Empty;
}

public class LinhKienModel
{
    public string MaLK { get; set; } = string.Empty;
    public string Loai { get; set; } = "CPU";
    public bool NoiBat { get; set; }
    public string TenLK { get; set; } = string.Empty;
    public string HangSX { get; set; } = string.Empty;
    public decimal Gia { get; set; }
    public int SoLuongTon { get; set; }
    public string BaoHanh { get; set; } = "36 tháng";
    public string ThongSo { get; set; } = string.Empty;
    public string HinhAnh { get; set; } = "/images/real-parts/cpu-intel.jpg";
    public string MoTa { get; set; } = string.Empty;

    public List<string> TachThongSo() =>
        (ThongSo ?? string.Empty)
            .Split('·', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
}

public class DanhMucModel
{
    public string MaLoai { get; set; } = string.Empty;
    public string TenHienThi { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public bool BatBuocBuild { get; set; }
    public string MoTa { get; set; } = string.Empty;
}

public class CartItemModel
{
    public string MaLK { get; set; } = string.Empty;
    public string TenLK { get; set; } = string.Empty;
    public string Loai { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public string HinhAnh { get; set; } = string.Empty;
    public decimal ThanhTien => DonGia * SoLuong;
}

public class DongDonHangModel
{
    public string MaLK { get; set; } = string.Empty;
    public string TenLK { get; set; } = string.Empty;
    public string Loai { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public decimal ThanhTien { get; set; }
}

public class DonHangModel
{
    public string MaDH { get; set; } = string.Empty;
    public string NgayLap { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "Đang xử lý";
    public string HoTen { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string GhiChu { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public List<DongDonHangModel> ChiTiet { get; set; } = new();
}

public class DanhGiaModel
{
    public string MaDG { get; set; } = string.Empty;
    public string MaLK { get; set; } = string.Empty;
    public int SoSao { get; set; } = 5;
    public string Ngay { get; set; } = string.Empty;
    public bool DaMua { get; set; } = true;
    public string HoTen { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
}

public class KhuyenMaiModel
{
    public string MaCode { get; set; } = string.Empty;
    public string LoaiGiam { get; set; } = "TienMat";
    public decimal GiaTri { get; set; }
    public decimal DonToiThieu { get; set; }
    public decimal ToiDa { get; set; }
    public string HanSuDung { get; set; } = string.Empty;
    public string TenKM { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
}

public class ComboPcModel
{
    public string MaCombo { get; set; } = string.Empty;
    public string PhanKhuc { get; set; } = string.Empty;
    public string TenCombo { get; set; } = string.Empty;
    public string MoTaNgan { get; set; } = string.Empty;
    public decimal GiamGia { get; set; }
    public string HinhAnh { get; set; } = string.Empty;
    public List<LinhKienModel> LinhKien { get; set; } = new();
    public decimal GiaGoc => LinhKien.Sum(x => x.Gia);
    public decimal GiaCombo => Math.Max(0, GiaGoc - GiamGia);
}

public class TaiKhoanModel
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class RssTinTucModel
{
    public string Title { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public string PubDate { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Source { get; set; } = "Tin Công Nghệ";
    public string ImageUrl { get; set; } = "/images/real-parts/vga-rtx4080.jpg";
}

public class XsdValidationResult
{
    public bool IsValid { get; set; }
    public string XmlFile { get; set; } = string.Empty;
    public string SchemaFile { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();
    public string CheckedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
}

public class DomInspectionStats
{
    public int TotalElements { get; set; }
    public int TotalAttributes { get; set; }
    public int TotalCDataNodes { get; set; }
    public int TotalComments { get; set; }
    public string RootName { get; set; } = string.Empty;
}

public class DataSetSyncReport
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TableCount { get; set; }
    public int TotalRows { get; set; }
    public List<string> TableSummaries { get; set; } = new();
    public string BackupXmlRelativePath { get; set; } = string.Empty;
    public string SqlScriptRelativePath { get; set; } = string.Empty;
}

public class HomeViewModel
{
    public List<LinhKienModel> LinhKienNoiBat { get; set; } = new();
    public List<LinhKienModel> LinhKienMoi { get; set; } = new();
    public List<DanhMucModel> DanhMuc { get; set; } = new();
    public List<ComboPcModel> ComboNoiBat { get; set; } = new();
    public List<RssTinTucModel> TinTucMoi { get; set; } = new();
    public int TongSoLinhKienKho { get; set; }
    public int TongSoCombo { get; set; }
}

public class ProductCatalogViewModel
{
    public List<LinhKienModel> DanhSachLinhKien { get; set; } = new();
    public List<DanhMucModel> DanhMuc { get; set; } = new();
    public List<string> CacHangSX { get; set; } = new();
    public string? TuKhoa { get; set; }
    public string? LoaiDangChon { get; set; }
    public string? HangDangChon { get; set; }
    public string? MucGia { get; set; }
    public string? SapXep { get; set; }
    public int TongSoKho { get; set; }
}

public class ProductDetailViewModel
{
    public LinhKienModel SanPham { get; set; } = new();
    public string TenDanhMuc { get; set; } = string.Empty;
    public List<string> GalleryImages { get; set; } = new();
    public List<DanhGiaModel> DanhSachDanhGia { get; set; } = new();
    public double DiemTrungBinh { get; set; }
    public List<LinhKienModel> SanPhamCungLoai { get; set; } = new();
    public List<LinhKienModel> GoiYMuaKem { get; set; } = new();
}

public class CompareViewModel
{
    public List<LinhKienModel> DanhSachSoSanh { get; set; } = new();
    public List<LinhKienModel> DanhSachGoiYLoc { get; set; } = new();
    public List<LinhKienModel> TatCaLinhKien { get; set; } = new();
    public List<DanhMucModel> DanhMuc { get; set; } = new();
    public List<string> CacHangSX { get; set; } = new();
    public Dictionary<string, double> DiemDanhGia { get; set; } = new();
    public string? LockedCategory { get; set; }
    public string? LockedCategoryName { get; set; }
    public string? TuKhoa { get; set; }
    public string? LoaiLoc { get; set; }
    public string? HangLoc { get; set; }
    public string? MucGia { get; set; }
    public string? SapXep { get; set; }
}

public class OrderDetailViewModel
{
    public DonHangModel DonHang { get; set; } = new();
    public List<WarrantyModel> Serials { get; set; } = new();
    public Dictionary<string, string> ProductImages { get; set; } = new();
}

public class DealsViewModel
{
    public List<ComboPcModel> DanhSachCombo { get; set; } = new();
    public List<KhuyenMaiModel> DanhSachVoucher { get; set; } = new();
}

public class OrderTrackViewModel
{
    public string? TuKhoa { get; set; }
    public bool DaTraCuu { get; set; }
    public bool IsGuest { get; set; }
    public List<DonHangModel> KetQua { get; set; } = new();
    public List<WarrantyModel> KetQuaBaoHanh { get; set; } = new();
}

public class CartViewModel
{
    public List<CartItemModel> Items { get; set; } = new();
    public List<KhuyenMaiModel> Vouchers { get; set; } = new();
    public string? AppliedVoucherCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public string? VoucherMessage { get; set; }
    public AccountModel? CurrentAccount { get; set; }
    public decimal SubTotal => Items.Sum(x => x.ThanhTien);
    public decimal FinalTotal => Math.Max(0, SubTotal - DiscountAmount);
}

public class CustomerPortalViewModel
{
    public AccountModel Account { get; set; } = new();
    public List<DonHangModel> MyOrders { get; set; } = new();
    public List<WarrantyModel> MyWarranties { get; set; } = new();
    public List<DanhGiaModel> MyReviews { get; set; } = new();
}

public class StaffPortalViewModel
{
    public AccountModel StaffAccount { get; set; } = new();
    public List<DonHangModel> OnlineOrders { get; set; } = new();
    public List<LinhKienModel> OutOfStockItems { get; set; } = new();
    public List<LinhKienModel> LowStockItems { get; set; } = new();
    public List<WarrantyModel> RecentWarranties { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public List<LinhKienModel> DanhSachLinhKien { get; set; } = new();
    public List<DanhMucModel> DanhMuc { get; set; } = new();
    public List<DonHangModel> DanhSachDonHang { get; set; } = new();
    public List<DanhGiaModel> DanhSachDanhGia { get; set; } = new();
    public List<KhuyenMaiModel> DanhSachVoucher { get; set; } = new();
    public List<AccountModel> DanhSachTaiKhoan { get; set; } = new();
    public DataSetSyncReport? BaoCaoSaoLuu { get; set; }
    public decimal TongDoanhThu => DanhSachDonHang.Sum(x => x.TongTien);
    public int TongTonKho => DanhSachLinhKien.Sum(x => x.SoLuongTon);
    public string CurrentAdminName { get; set; } = string.Empty;
}
