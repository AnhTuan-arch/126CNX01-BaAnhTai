using System;

namespace QLLinhKienPC.Core
{
    public static class PhienDangNhap
    {
        public static string TenDangNhap { get; set; } = "";
        public static int Quyen { get; set; } = 0; // 1: Quản lý (Admin), 2: Nhân viên, 3: Khách hàng
        public static string MaNV { get; set; } = "";
        public static string MaKH { get; set; } = "";
        public static string HoTen { get; set; } = "";

        public static bool LaAdmin => Quyen == 1;
        public static bool LaNhanVien => Quyen == 2;
        public static bool LaKhachHang => Quyen == 3;

        public static string TenQuyen
        {
            get
            {
                if (Quyen == 1) return "Quản lý (Admin)";
                if (Quyen == 2) return "Nhân viên cửa hàng";
                if (Quyen == 3) return "Khách hàng";
                return "Chưa đăng nhập";
            }
        }

        public static void DangXuat()
        {
            TenDangNhap = "";
            Quyen = 0;
            MaNV = "";
            MaKH = "";
            HoTen = "";
        }
    }
}
