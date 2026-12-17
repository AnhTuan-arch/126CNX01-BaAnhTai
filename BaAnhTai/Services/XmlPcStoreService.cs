using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Xsl;
using BaAnhTai.Models;

namespace BaAnhTai.Services;

public class XmlPcStoreService
{
    private readonly string _appDataPath;
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly object FileLock = new();

    private static readonly string[] NewsFallbackImages =
    [
        "/images/real-parts/cpu-amd.jpg",
        "/images/real-parts/vga-rtx4080.jpg",
        "/images/real-parts/ram-dominator.jpg",
        "/images/real-parts/case-gaming.jpg",
        "/images/real-parts/ssd-990pro.jpg",
        "/images/real-parts/cooler-cpu.jpg"
    ];

    public XmlPcStoreService(IWebHostEnvironment env, IHttpClientFactory httpClientFactory)
    {
        _appDataPath = Path.Combine(env.ContentRootPath, "App_Data");
        _httpClientFactory = httpClientFactory;
        Directory.CreateDirectory(_appDataPath);
        EnsureDefaultAccountsSeeded();
    }

    public string GetAppDataFilePath(string fileName) => Path.Combine(_appDataPath, fileName);

    // =========================================================================
    // HỆ THỐNG TÀI KHOẢN SHA-256 & PHÂN QUYỀN 4 VAI TRÒ (Accounts.xml)
    // =========================================================================
    private void EnsureDefaultAccountsSeeded()
    {
        var path = GetAppDataFilePath("Accounts.xml");
        lock (FileLock)
        {
            if (File.Exists(path)) return;

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("Accounts",
                    BuildAccountElement(new AccountModel
                    {
                        Username = "main",
                        PasswordHash = PasswordHashHelper.ComputeSha256("Abc123"),
                        FullName = "Quản Trị Viên Chính (Main)",
                        Phone = "0796777437",
                        Email = "main@baanhtai.vn",
                        Address = "48 Cao Thắng, Hải Châu, Đà Nẵng",
                        Role = "MAIN",
                        IsLocked = false,
                        CreatedAt = "2026-12-01 08:00"
                    }),
                    BuildAccountElement(new AccountModel
                    {
                        Username = "nhanvien",
                        PasswordHash = PasswordHashHelper.ComputeSha256("Nv1234"),
                        FullName = "Trần Quốc Bảo (Nhân Viên)",
                        Phone = "0905668999",
                        Email = "nhanvien@baanhtai.vn",
                        Address = "122 Nguyễn Văn Linh, Thanh Khê, Đà Nẵng",
                        Role = "STAFF",
                        IsLocked = false,
                        CreatedAt = "2026-12-02 08:30"
                    }),
                    BuildAccountElement(new AccountModel
                    {
                        Username = "minhanh",
                        PasswordHash = PasswordHashHelper.ComputeSha256("1234"),
                        FullName = "Nguyễn Minh Anh",
                        Phone = "0905123888",
                        Email = "minhanh.customer@gmail.com",
                        Address = "48 Cao Thắng, Hải Châu, Đà Nẵng",
                        Role = "CUSTOMER",
                        IsLocked = false,
                        CreatedAt = "2026-12-05 14:15"
                    })
                )
            );
            doc.Save(path);
        }
    }

    public List<AccountModel> GetAllAccounts()
    {
        var path = GetAppDataFilePath("Accounts.xml");
        if (!File.Exists(path)) return new List<AccountModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return doc.Descendants("Account").Select(MapAccount).ToList();
        }
    }

    public AccountModel? GetAccountByUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username)) return null;
        return GetAllAccounts()
            .FirstOrDefault(a => a.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public (bool Ok, string Message, AccountModel? Account) AuthenticateAccount(
        string? username, string? rawPassword, string? selectedRole = null)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(rawPassword))
            return (false, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", null);

        var acc = GetAccountByUsername(username);
        var inputHash = PasswordHashHelper.ComputeSha256(rawPassword);

        if (acc is null || !string.Equals(acc.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase))
            return (false, "Tên đăng nhập hoặc mật khẩu không chính xác.", null);

        if (acc.IsLocked)
            return (false, "Tài khoản của bạn đang bị khóa. Vui lòng liên hệ Quản trị viên để được hỗ trợ.", null);

        if (!string.IsNullOrWhiteSpace(selectedRole) &&
            !acc.Role.Equals(selectedRole.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return (false, $"Tài khoản \"{acc.Username}\" thuộc nhóm {acc.RoleDisplayName}. Vui lòng chọn đúng vai trò đăng nhập!", null);
        }

        return (true, $"Đăng nhập thành công! Xin chào {acc.FullName}.", acc);
    }

    public (bool Ok, string Message, AccountModel? Account) RegisterCustomerAccount(
        string? username, string? rawPassword, string? confirmPassword,
        string? fullName, string? phone, string? email, string? address)
    {
        var u = (username ?? string.Empty).Trim();
        var fn = (fullName ?? string.Empty).Trim();
        var ph = Regex.Replace((phone ?? string.Empty).Trim(), @"[\s.-]", "");
        var em = (email ?? string.Empty).Trim();
        var ad = (address ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(u) || u.Length < 3 || !Regex.IsMatch(u, @"^[a-zA-Z0-9_.-]+$"))
            return (false, "Tên đăng nhập phải từ 3 ký tự trở lên và chỉ gồm chữ cái, chữ số hoặc dấu gạch dưới.", null);

        if (string.IsNullOrWhiteSpace(fn) || fn.Length < 2)
            return (false, "Vui lòng nhập đầy đủ họ và tên của bạn.", null);

        if (!Regex.IsMatch(ph, @"^0(3|5|7|8|9)[0-9]{8}$"))
            return (false, "Số điện thoại không hợp lệ (cần nhập đúng SĐT Việt Nam 10 số, bắt đầu bằng 03, 05, 07, 08 hoặc 09).", null);

        if (string.IsNullOrWhiteSpace(em))
        {
            em = $"{u.ToLowerInvariant()}@khachhang.baanhtai.vn";
        }
        else if (!Regex.IsMatch(em, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            return (false, "Địa chỉ Email không đúng định dạng.", null);
        }

        if (string.IsNullOrWhiteSpace(rawPassword) || rawPassword.Length < 4)
            return (false, "Mật khẩu cần có tối thiểu 4 ký tự.", null);

        if (!string.Equals(rawPassword, confirmPassword, StringComparison.Ordinal))
            return (false, "Mật khẩu nhập lại không khớp.", null);

        var path = GetAppDataFilePath("Accounts.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var existing = doc.Descendants("Account").Select(MapAccount).ToList();

            if (existing.Any(x => x.Username.Equals(u, StringComparison.OrdinalIgnoreCase)))
                return (false, $"Tên đăng nhập \"{u}\" đã được sử dụng. Vui lòng chọn tên khác.", null);

            if (existing.Any(x => Regex.Replace(x.Phone, @"[\s.-]", "") == ph))
                return (false, $"Số điện thoại \"{ph}\" đã được đăng ký cho một tài khoản khác.", null);

            if (existing.Any(x => x.Email.Equals(em, StringComparison.OrdinalIgnoreCase)))
                return (false, $"Email \"{em}\" đã được đăng ký cho một tài khoản khác.", null);

            var newAcc = new AccountModel
            {
                Username = u,
                PasswordHash = PasswordHashHelper.ComputeSha256(rawPassword),
                FullName = fn,
                Phone = ph,
                Email = em,
                Address = ad,
                Role = "CUSTOMER",
                IsLocked = false,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            doc.Root!.Add(BuildAccountElement(newAcc));
            doc.Save(path);
            return (true, $"Đăng ký tài khoản thành công! Chào mừng {newAcc.FullName}.", newAcc);
        }
    }

    public (bool Ok, string Message) ResetPasswordByContact(
        string? username, string? phoneOrEmail, string? newPassword, string? confirmPassword)
    {
        var u = (username ?? string.Empty).Trim();
        var contact = (phoneOrEmail ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(contact))
            return (false, "Vui lòng nhập Tên đăng nhập và Số điện thoại hoặc Email đã đăng ký.");

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 4)
            return (false, "Mật khẩu mới cần tối thiểu 4 ký tự.");

        if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            return (false, "Mật khẩu xác nhận không trùng khớp.");

        var path = GetAppDataFilePath("Accounts.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var node = doc.Descendants("Account")
                .FirstOrDefault(x => string.Equals((string?)x.Attribute("username"), u, StringComparison.OrdinalIgnoreCase));

            if (node is null)
                return (false, "Không tìm thấy tài khoản khớp thông tin xác minh.");

            var savedPhone = Regex.Replace((string?)node.Element("phone") ?? string.Empty, @"[\s.-]", "");
            var savedEmail = ((string?)node.Element("email") ?? string.Empty).Trim();
            var normContact = Regex.Replace(contact, @"[\s.-]", "");

            var matched = (!string.IsNullOrEmpty(savedPhone) && savedPhone.Equals(normContact, StringComparison.OrdinalIgnoreCase)) ||
                          (!string.IsNullOrEmpty(savedEmail) && savedEmail.Equals(contact, StringComparison.OrdinalIgnoreCase));

            if (!matched)
                return (false, "Số điện thoại hoặc Email xác minh không khớp với tài khoản này.");

            node.SetElementValue("password_hash", PasswordHashHelper.ComputeSha256(newPassword));
            doc.Save(path);
            return (true, "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập ngay bằng mật khẩu mới.");
        }
    }

    public (bool Ok, string Message) UpdateAccountProfile(
        string username, string fullName, string phone, string email, string address,
        string? currentPassword = null, string? newPassword = null)
    {
        var path = GetAppDataFilePath("Accounts.xml");
        var ph = Regex.Replace((phone ?? string.Empty).Trim(), @"[\s.-]", "");
        var em = (email ?? string.Empty).Trim();

        if (!Regex.IsMatch(ph, @"^0(3|5|7|8|9)[0-9]{8}$"))
            return (false, "Số điện thoại không đúng chuẩn 10 số Việt Nam.");

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var all = doc.Descendants("Account").ToList();
            var node = all.FirstOrDefault(x => string.Equals((string?)x.Attribute("username"), username, StringComparison.OrdinalIgnoreCase));
            if (node is null) return (false, "Không tìm thấy hồ sơ tài khoản.");

            if (all.Any(x => !string.Equals((string?)x.Attribute("username"), username, StringComparison.OrdinalIgnoreCase) &&
                             Regex.Replace((string?)x.Element("phone") ?? "", @"[\s.-]", "") == ph))
                return (false, "Số điện thoại này đã thuộc về một tài khoản khác.");

            if (all.Any(x => !string.Equals((string?)x.Attribute("username"), username, StringComparison.OrdinalIgnoreCase) &&
                             string.Equals((string?)x.Element("email"), em, StringComparison.OrdinalIgnoreCase)))
                return (false, "Email này đã thuộc về một tài khoản khác.");

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                var currentHash = (string?)node.Element("password_hash") ?? string.Empty;
                if (string.IsNullOrWhiteSpace(currentPassword) ||
                    !string.Equals(currentHash, PasswordHashHelper.ComputeSha256(currentPassword), StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Mật khẩu hiện tại không chính xác.");
                }
                if (newPassword.Length < 4)
                    return (false, "Mật khẩu mới cần tối thiểu 4 ký tự.");

                node.SetElementValue("password_hash", PasswordHashHelper.ComputeSha256(newPassword));
            }

            node.SetElementValue("full_name", (fullName ?? string.Empty).Trim());
            node.SetElementValue("phone", ph);
            node.SetElementValue("email", em);
            node.SetElementValue("address", (address ?? string.Empty).Trim());
            doc.Save(path);
            return (true, "Đã cập nhật hồ sơ cá nhân thành công.");
        }
    }

    public (bool Ok, string Message) ToggleAccountLock(string username, string actingUsername)
    {
        if (username.Equals(actingUsername, StringComparison.OrdinalIgnoreCase))
            return (false, "Không thể tự khóa tài khoản Quản trị đang đăng nhập.");

        var path = GetAppDataFilePath("Accounts.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var node = doc.Descendants("Account")
                .FirstOrDefault(x => string.Equals((string?)x.Attribute("username"), username, StringComparison.OrdinalIgnoreCase));
            if (node is null) return (false, "Không tìm thấy tài khoản.");

            var currentlyLocked = (bool?)node.Attribute("is_locked") ?? false;
            var nextState = !currentlyLocked;
            node.SetAttributeValue("is_locked", nextState ? "true" : "false");
            doc.Save(path);
            return (true, nextState
                ? $"Đã khóa tài khoản \"{username}\"."
                : $"Đã mở khóa hoạt động cho tài khoản \"{username}\".");
        }
    }

    private static AccountModel MapAccount(XElement el) => new()
    {
        Username = (string?)el.Attribute("username") ?? string.Empty,
        Role = ((string?)el.Attribute("role") ?? "CUSTOMER").ToUpperInvariant(),
        IsLocked = (bool?)el.Attribute("is_locked") ?? false,
        CreatedAt = (string?)el.Attribute("created_at") ?? string.Empty,
        PasswordHash = (string?)el.Element("password_hash") ?? string.Empty,
        FullName = (string?)el.Element("full_name") ?? string.Empty,
        Phone = (string?)el.Element("phone") ?? string.Empty,
        Email = (string?)el.Element("email") ?? string.Empty,
        Address = (string?)el.Element("address") ?? string.Empty
    };

    private static XElement BuildAccountElement(AccountModel a) =>
        new("Account",
            new XAttribute("username", a.Username),
            new XAttribute("role", a.Role.ToUpperInvariant()),
            new XAttribute("is_locked", a.IsLocked ? "true" : "false"),
            new XAttribute("created_at", string.IsNullOrWhiteSpace(a.CreatedAt) ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : a.CreatedAt),
            new XElement("password_hash", a.PasswordHash),
            new XElement("full_name", a.FullName),
            new XElement("phone", a.Phone),
            new XElement("email", a.Email),
            new XElement("address", a.Address)
        );

    // =========================================================================
    // HỒ SƠ BẢO HÀNH ĐIỆN TỬ 36 THÁNG (Warranties.xml)
    // =========================================================================
    public List<WarrantyModel> GetAllWarranties()
    {
        var path = GetAppDataFilePath("Warranties.xml");
        if (!File.Exists(path)) return new List<WarrantyModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return doc.Descendants("Warranty").Select(w => new WarrantyModel
            {
                SerialNumber = (string?)w.Attribute("serial_number") ?? string.Empty,
                OrderId = (string?)w.Attribute("order_id") ?? string.Empty,
                ProductId = (string?)w.Attribute("product_id") ?? string.Empty,
                Phone = (string?)w.Attribute("phone") ?? string.Empty,
                Status = (string?)w.Attribute("status") ?? "Đang hiệu lực",
                ProductName = (string?)w.Element("product_name") ?? string.Empty,
                CustomerName = (string?)w.Element("customer_name") ?? string.Empty,
                PurchaseDate = (string?)w.Element("purchase_date") ?? string.Empty,
                ExpiryDate = (string?)w.Element("expiry_date") ?? string.Empty,
                WarrantyMonths = (int?)w.Element("warranty_months") ?? 36,
                Note = (string?)w.Element("note") ?? string.Empty
            }).ToList();
        }
    }

    public List<WarrantyModel> LookupWarrantiesExact(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new List<WarrantyModel>();
        var raw = query.Trim();
        var clean = Regex.Replace(raw.TrimStart('#'), @"[\s.-]", "");

        return GetAllWarranties()
            .Where(w =>
                w.SerialNumber.Equals(raw, StringComparison.OrdinalIgnoreCase) ||
                Regex.Replace(w.SerialNumber, @"[\s.-]", "").Equals(clean, StringComparison.OrdinalIgnoreCase) ||
                w.OrderId.TrimStart('#').Equals(raw.TrimStart('#'), StringComparison.OrdinalIgnoreCase) ||
                Regex.Replace(w.Phone, @"[\s.-]", "").Equals(clean, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // =========================================================================
    // DANH MỤC & SẢN PHẨM (LinhKien.xml / Products.xml)
    // =========================================================================
    public XsdValidationResult ValidateXmlFile(string xmlFileName, string xsdFileName)
    {
        var xmlPath = GetAppDataFilePath(xmlFileName);
        var xsdPath = GetAppDataFilePath(xsdFileName);
        var result = new XsdValidationResult
        {
            IsValid = true,
            XmlFile = xmlFileName,
            SchemaFile = xsdFileName
        };

        if (!File.Exists(xmlPath) || !File.Exists(xsdPath))
        {
            result.IsValid = false;
            result.Errors.Add("Không tìm thấy tệp dữ liệu hoặc tệp cấu hình kiểm tra.");
            return result;
        }

        var schemas = new XmlSchemaSet();
        schemas.Add(string.Empty, xsdPath);

        var settings = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            Schemas = schemas
        };
        settings.ValidationEventHandler += (_, args) =>
        {
            result.IsValid = false;
            result.Errors.Add(args.Message);
        };

        lock (FileLock)
        {
            using var reader = XmlReader.Create(xmlPath, settings);
            while (reader.Read()) { }
        }

        return result;
    }

    private XsdValidationResult ValidateXDocumentInMemory(XDocument candidateDoc, string xsdFileName)
    {
        var xsdPath = GetAppDataFilePath(xsdFileName);
        var result = new XsdValidationResult { IsValid = true };
        var schemas = new XmlSchemaSet();
        schemas.Add(string.Empty, xsdPath);
        candidateDoc.Validate(schemas, (_, args) =>
        {
            result.IsValid = false;
            result.Errors.Add(args.Message);
        });
        return result;
    }

    public List<DanhMucModel> GetAllDanhMuc()
    {
        var path = GetAppDataFilePath("DanhMuc.xml");
        if (!File.Exists(path)) return new List<DanhMucModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return (from dm in doc.Descendants("DanhMuc")
                    orderby (int?)dm.Attribute("ThuTu") ?? 99
                    select new DanhMucModel
                    {
                        MaLoai = (string?)dm.Attribute("MaLoai") ?? string.Empty,
                        TenHienThi = (string?)dm.Attribute("TenHienThi") ?? string.Empty,
                        ThuTu = (int?)dm.Attribute("ThuTu") ?? 1,
                        BatBuocBuild = (bool?)dm.Attribute("BatBuocBuild") ?? false,
                        MoTa = (string?)dm.Element("MoTa") ?? string.Empty
                    }).ToList();
        }
    }

    public List<LinhKienModel> GetAllLinhKien()
    {
        var path = GetAppDataFilePath("LinhKien.xml");
        if (!File.Exists(path)) return new List<LinhKienModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return (from lk in doc.Descendants("LinhKien")
                    select MapLinhKien(lk)).ToList();
        }
    }

    public List<LinhKienModel> SearchAndFilterLinhKien(
        string? tuKhoa, string? loai, string? hang, string? sapXep, string? mucGia = null)
    {
        var danhSach = GetAllLinhKien().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(loai))
            danhSach = danhSach.Where(x => x.Loai.Equals(loai.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(hang))
            danhSach = danhSach.Where(x => x.HangSX.Equals(hang.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(mucGia))
        {
            danhSach = mucGia switch
            {
                "duoi-5m" => danhSach.Where(x => x.Gia < 5_000_000m),
                "5m-15m" => danhSach.Where(x => x.Gia >= 5_000_000m && x.Gia <= 15_000_000m),
                "15m-25m" => danhSach.Where(x => x.Gia > 15_000_000m && x.Gia <= 25_000_000m),
                "tren-25m" => danhSach.Where(x => x.Gia > 25_000_000m),
                _ => danhSach
            };
        }

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var kw = tuKhoa.Trim();
            danhSach = danhSach.Where(x =>
                x.TenLK.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.MaLK.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.HangSX.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.ThongSo.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        danhSach = sapXep switch
        {
            "gia-tang" => danhSach.OrderBy(x => x.Gia),
            "gia-giam" => danhSach.OrderByDescending(x => x.Gia),
            "ten-az" => danhSach.OrderBy(x => x.TenLK),
            "ton-kho" => danhSach.OrderByDescending(x => x.SoLuongTon),
            _ => danhSach.OrderByDescending(x => x.NoiBat).ThenBy(x => x.MaLK)
        };

        return danhSach.ToList();
    }

    public LinhKienModel? GetLinhKienById(string maLk)
    {
        if (string.IsNullOrWhiteSpace(maLk)) return null;
        var path = GetAppDataFilePath("LinhKien.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var node = doc.Descendants("LinhKien")
                .FirstOrDefault(x => string.Equals((string?)x.Attribute("MaLK"), maLk.Trim(), StringComparison.OrdinalIgnoreCase));
            return node is null ? null : MapLinhKien(node);
        }
    }

    public string SuggestNextMaLK()
    {
        var all = GetAllLinhKien();
        var maxNum = 0;
        foreach (var item in all)
        {
            if (item.MaLK.StartsWith("LK", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(item.MaLK[2..], out var n) && n > maxNum)
            {
                maxNum = n;
            }
        }
        return $"LK{(maxNum + 1):D3}";
    }

    public (bool Ok, string Message) AddOrInsertLinhKien(LinhKienModel model, string? insertBeforeMaLk = null)
    {
        var path = GetAppDataFilePath("LinhKien.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var root = doc.Element("CuaHangPC");
            if (root is null) return (false, "Dữ liệu cửa hàng chưa hợp lệ.");

            var newElem = BuildLinhKienElement(model);

            if (!string.IsNullOrWhiteSpace(insertBeforeMaLk))
            {
                var target = doc.Descendants("LinhKien")
                    .FirstOrDefault(x => string.Equals((string?)x.Attribute("MaLK"), insertBeforeMaLk.Trim(), StringComparison.OrdinalIgnoreCase));
                if (target is not null) target.AddBeforeSelf(newElem);
                else root.Add(newElem);
            }
            else
            {
                root.Add(newElem);
            }

            var validation = ValidateXDocumentInMemory(doc, "LinhKien.xsd");
            if (!validation.IsValid)
                return (false, "Thông tin sản phẩm chưa hợp lệ: " + string.Join(" | ", validation.Errors));

            doc.Save(path);
            doc.Save(GetAppDataFilePath("Products.xml"));
            return (true, $"Đã thêm sản phẩm {model.TenLK} ({model.MaLK}) thành công.");
        }
    }

    public (bool Ok, string Message) UpdateLinhKien(LinhKienModel model)
    {
        var path = GetAppDataFilePath("LinhKien.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var existing = doc.Descendants("LinhKien")
                .FirstOrDefault(x => string.Equals((string?)x.Attribute("MaLK"), model.MaLK.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existing is null)
                return (false, $"Không tìm thấy sản phẩm mã {model.MaLK}.");

            existing.SetAttributeValue("Loai", model.Loai.Trim());
            existing.SetAttributeValue("NoiBat", model.NoiBat ? "true" : "false");
            existing.SetElementValue("TenLK", model.TenLK.Trim());
            existing.SetElementValue("HangSX", model.HangSX.Trim());
            existing.SetElementValue("Gia", model.Gia.ToString(CultureInfo.InvariantCulture));
            existing.SetElementValue("SoLuongTon", model.SoLuongTon);
            existing.SetElementValue("BaoHanh", model.BaoHanh.Trim());
            existing.SetElementValue("ThongSo", model.ThongSo.Trim());
            existing.SetElementValue("HinhAnh", string.IsNullOrWhiteSpace(model.HinhAnh) ? "/images/real-parts/cpu-intel.jpg" : model.HinhAnh.Trim());

            var moTaElem = existing.Element("MoTa");
            if (moTaElem is not null) moTaElem.ReplaceNodes(new XCData(model.MoTa ?? string.Empty));
            else existing.Add(new XElement("MoTa", new XCData(model.MoTa ?? string.Empty)));

            var validation = ValidateXDocumentInMemory(doc, "LinhKien.xsd");
            if (!validation.IsValid)
                return (false, "Dữ liệu cập nhật chưa hợp lệ: " + string.Join(" | ", validation.Errors));

            doc.Save(path);
            doc.Save(GetAppDataFilePath("Products.xml"));
            return (true, $"Đã cập nhật thông tin sản phẩm {model.TenLK} thành công.");
        }
    }

    public (bool Ok, string Message) DeleteLinhKien(string maLk)
    {
        var path = GetAppDataFilePath("LinhKien.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var target = doc.Descendants("LinhKien")
                .FirstOrDefault(x => string.Equals((string?)x.Attribute("MaLK"), maLk.Trim(), StringComparison.OrdinalIgnoreCase));

            if (target is null) return (false, $"Không tìm thấy sản phẩm {maLk}.");

            target.Remove();
            doc.Save(path);
            doc.Save(GetAppDataFilePath("Products.xml"));
            return (true, $"Đã xóa sản phẩm mã {maLk} khỏi danh mục.");
        }
    }

    public string ExportFilteredXmlString(string? loai, bool chiConHang)
    {
        var path = GetAppDataFilePath("LinhKien.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var filteredNodes = from lk in doc.Descendants("LinhKien")
                                where (string.IsNullOrWhiteSpace(loai) || (string?)lk.Attribute("Loai") == loai)
                                   && (!chiConHang || ((int?)lk.Element("SoLuongTon") ?? 0) > 0)
                                select new XElement(lk);

            var exportDoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("CuaHangPC", filteredNodes)
            );

            using var sw = new Utf8StringWriter();
            exportDoc.Save(sw);
            return sw.ToString();
        }
    }

    // =========================================================================
    // ĐÁNH GIÁ SẢN PHẨM & BÌNH LUẬN KHÁCH HÀNG (DanhGia.xml / Reviews.xml)
    // =========================================================================
    public List<DanhGiaModel> GetAllReviews()
    {
        var path = GetAppDataFilePath("DanhGia.xml");
        if (!File.Exists(path)) return new List<DanhGiaModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return (from dg in doc.Descendants("DanhGia")
                    orderby (string?)dg.Attribute("Ngay") descending, (string?)dg.Attribute("MaDG") descending
                    select new DanhGiaModel
                    {
                        MaDG = (string?)dg.Attribute("MaDG") ?? string.Empty,
                        MaLK = (string?)dg.Attribute("MaLK") ?? string.Empty,
                        SoSao = Math.Clamp((int?)dg.Attribute("SoSao") ?? 5, 1, 5),
                        Ngay = (string?)dg.Attribute("Ngay") ?? string.Empty,
                        DaMua = (bool?)dg.Attribute("DaMua") ?? true,
                        HoTen = (string?)dg.Element("HoTen") ?? "Khách hàng",
                        TieuDe = (string?)dg.Element("TieuDe") ?? string.Empty,
                        NoiDung = (string?)dg.Element("NoiDung") ?? string.Empty
                    }).ToList();
        }
    }

    public List<DanhGiaModel> GetReviewsByMaLK(string maLk) =>
        GetAllReviews()
            .Where(x => x.MaLK.Equals(maLk, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public double GetAverageRating(string maLk)
    {
        var list = GetReviewsByMaLK(maLk);
        return list.Count == 0 ? 5.0 : Math.Round(list.Average(x => x.SoSao), 1);
    }

    public void AddReview(string maLk, string hoTen, int soSao, string tieuDe, string noiDung)
    {
        var path = GetAppDataFilePath("DanhGia.xml");
        lock (FileLock)
        {
            var doc = File.Exists(path)
                ? XDocument.Load(path)
                : new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement("DanhSachDanhGia"));

            var nextNum = doc.Descendants("DanhGia").Count() + 1;
            var elem = new XElement("DanhGia",
                new XAttribute("MaDG", $"DG{nextNum:D3}"),
                new XAttribute("MaLK", maLk.Trim().ToUpperInvariant()),
                new XAttribute("SoSao", Math.Clamp(soSao, 1, 5)),
                new XAttribute("Ngay", DateTime.Now.ToString("yyyy-MM-dd")),
                new XAttribute("DaMua", "true"),
                new XElement("HoTen", string.IsNullOrWhiteSpace(hoTen) ? "Khách hàng" : hoTen.Trim()),
                new XElement("TieuDe", string.IsNullOrWhiteSpace(tieuDe) ? "Sản phẩm chất lượng tốt" : tieuDe.Trim()),
                new XElement("NoiDung", (noiDung ?? string.Empty).Trim())
            );
            doc.Root!.Add(elem);
            doc.Save(path);
            doc.Save(GetAppDataFilePath("Reviews.xml"));
        }
    }

    // =========================================================================
    // KHUYẾN MÃI VOUCHER & COMBO PC LẮP SẴN
    // =========================================================================
    public List<KhuyenMaiModel> GetAllVouchers()
    {
        var path = GetAppDataFilePath("KhuyenMai.xml");
        if (!File.Exists(path)) return new List<KhuyenMaiModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return (from km in doc.Descendants("KhuyenMai")
                    select new KhuyenMaiModel
                    {
                        MaCode = (string?)km.Attribute("MaCode") ?? string.Empty,
                        LoaiGiam = (string?)km.Attribute("LoaiGiam") ?? "TienMat",
                        GiaTri = ParseDecimal((string?)km.Attribute("GiaTri")),
                        DonToiThieu = ParseDecimal((string?)km.Attribute("DonToiThieu")),
                        ToiDa = ParseDecimal((string?)km.Attribute("ToiDa")),
                        HanSuDung = (string?)km.Attribute("HanSuDung") ?? string.Empty,
                        TenKM = (string?)km.Element("TenKM") ?? string.Empty,
                        MoTa = (string?)km.Element("MoTa") ?? string.Empty
                    }).ToList();
        }
    }

    public (bool Valid, decimal Discount, string Message) EvaluateVoucher(string? code, decimal subTotal)
    {
        if (string.IsNullOrWhiteSpace(code)) return (false, 0m, string.Empty);

        var km = GetAllVouchers()
            .FirstOrDefault(x => x.MaCode.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

        if (km is null)
            return (false, 0m, $"Mã ưu đãi \"{code.ToUpperInvariant()}\" không tồn tại hoặc đã hết hạn.");

        if (subTotal < km.DonToiThieu)
            return (false, 0m, $"Mã {km.MaCode} áp dụng cho đơn hàng từ {km.DonToiThieu:N0} ₫ trở lên.");

        var discount = km.LoaiGiam.Equals("PhanTram", StringComparison.OrdinalIgnoreCase)
            ? Math.Min(km.ToiDa, Math.Round(subTotal * km.GiaTri / 100m, 0))
            : km.GiaTri;

        return (true, discount, $"Đã áp dụng mã {km.MaCode}: Giảm {discount:N0} ₫ ({km.TenKM}).");
    }

    public List<ComboPcModel> GetAllCombos()
    {
        var path = GetAppDataFilePath("ComboPC.xml");
        if (!File.Exists(path)) return new List<ComboPcModel>();

        var allParts = GetAllLinhKien().ToDictionary(x => x.MaLK, StringComparer.OrdinalIgnoreCase);

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var result = new List<ComboPcModel>();
            foreach (var cb in doc.Descendants("Combo"))
            {
                var codes = ((string?)cb.Element("DanhSachMaLK") ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                var parts = codes
                    .Where(c => allParts.ContainsKey(c))
                    .Select(c => allParts[c])
                    .ToList();

                result.Add(new ComboPcModel
                {
                    MaCombo = (string?)cb.Attribute("MaCombo") ?? string.Empty,
                    PhanKhuc = (string?)cb.Attribute("PhanKhuc") ?? string.Empty,
                    GiamGia = ParseDecimal((string?)cb.Attribute("GiamGia")),
                    HinhAnh = (string?)cb.Attribute("HinhAnh") ?? "/images/real-parts/hero-rig-1.jpg",
                    TenCombo = (string?)cb.Element("TenCombo") ?? string.Empty,
                    MoTaNgan = (string?)cb.Element("MoTaNgan") ?? string.Empty,
                    LinhKien = parts
                });
            }
            return result;
        }
    }

    // =========================================================================
    // ĐƠN HÀNG & TRA CỨU BẢO HÀNH ĐIỆN TỬ (DonHang.xml / Orders.xml + Warranties.xml)
    // =========================================================================
    public List<DonHangModel> GetAllDonHang()
    {
        var path = GetAppDataFilePath("DonHang.xml");
        if (!File.Exists(path)) return new List<DonHangModel>();

        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            return (from dh in doc.Descendants("DonHang")
                    orderby (string?)dh.Attribute("MaDH") descending
                    select new DonHangModel
                    {
                        MaDH = (string?)dh.Attribute("MaDH") ?? string.Empty,
                        NgayLap = (string?)dh.Attribute("NgayLap") ?? string.Empty,
                        TrangThai = (string?)dh.Attribute("TrangThai") ?? "Đang xử lý",
                        HoTen = (string?)dh.Element("KhachHang")?.Element("HoTen") ?? string.Empty,
                        SoDienThoai = (string?)dh.Element("KhachHang")?.Element("SoDienThoai") ?? string.Empty,
                        Email = (string?)dh.Element("KhachHang")?.Element("Email") ?? string.Empty,
                        DiaChi = (string?)dh.Element("KhachHang")?.Element("DiaChi") ?? string.Empty,
                        GhiChu = (string?)dh.Element("KhachHang")?.Element("GhiChu") ?? string.Empty,
                        TongTien = ParseDecimal((string?)dh.Element("TongTien")),
                        ChiTiet = dh.Descendants("DongDonHang").Select(ct => new DongDonHangModel
                        {
                            MaLK = (string?)ct.Attribute("MaLK") ?? string.Empty,
                            TenLK = (string?)ct.Attribute("TenLK") ?? string.Empty,
                            Loai = (string?)ct.Attribute("Loai") ?? string.Empty,
                            DonGia = ParseDecimal((string?)ct.Attribute("DonGia")),
                            SoLuong = (int?)ct.Attribute("SoLuong") ?? 1,
                            ThanhTien = ParseDecimal((string?)ct.Attribute("ThanhTien"))
                        }).ToList()
                    }).ToList();
        }
    }

    /// <summary>
    /// Tra cứu bảo hành & đơn hàng:
    /// - Nếu là Khách vãng lai (exactMatchOnly = true): bắt buộc khớp chính xác SĐT 10 số, Mã đơn hoặc Mã Serial (tuyệt đối không hiện danh sách chung).
    /// </summary>
    public List<DonHangModel> TrackOrders(string? query, bool exactMatchOnly = false)
    {
        if (string.IsNullOrWhiteSpace(query)) return new List<DonHangModel>();
        var raw = query.Trim();
        var clean = Regex.Replace(raw.TrimStart('#'), @"[\s.-]", "");

        // Nếu tra theo mã Serial Number, ánh xạ sang OrderId tương ứng
        var serialOrders = LookupWarrantiesExact(raw)
            .Select(w => w.OrderId.TrimStart('#'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (exactMatchOnly)
        {
            return GetAllDonHang()
                .Where(dh =>
                    dh.MaDH.TrimStart('#').Equals(raw.TrimStart('#'), StringComparison.OrdinalIgnoreCase) ||
                    Regex.Replace(dh.SoDienThoai, @"[\s.-]", "").Equals(clean, StringComparison.OrdinalIgnoreCase) ||
                    serialOrders.Contains(dh.MaDH.TrimStart('#')))
                .ToList();
        }

        return GetAllDonHang()
            .Where(dh =>
                dh.MaDH.TrimStart('#').Equals(raw.TrimStart('#'), StringComparison.OrdinalIgnoreCase) ||
                Regex.Replace(dh.SoDienThoai, @"[\s.-]", "").Contains(clean, StringComparison.OrdinalIgnoreCase) ||
                dh.HoTen.Contains(raw, StringComparison.OrdinalIgnoreCase) ||
                serialOrders.Contains(dh.MaDH.TrimStart('#')))
            .ToList();
    }

    public (bool Ok, string Message, string? MaDH) CreateDonHang(
        string hoTen, string soDienThoai, string? email, string diaChi, string? ghiChu,
        List<CartItemModel> items, decimal discountAmount = 0m, string? voucherCode = null)
    {
        if (items.Count == 0) return (false, "Giỏ hàng đang trống.", null);

        var dhPath = GetAppDataFilePath("DonHang.xml");
        var lkPath = GetAppDataFilePath("LinhKien.xml");
        var warPath = GetAppDataFilePath("Warranties.xml");

        lock (FileLock)
        {
            var dhDoc = File.Exists(dhPath)
                ? XDocument.Load(dhPath)
                : new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement("DanhSachDonHang"));

            var maxNum = 0;
            foreach (var elem in dhDoc.Descendants("DonHang"))
            {
                var code = (string?)elem.Attribute("MaDH") ?? string.Empty;
                if (code.StartsWith("DH", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(code[2..], out var n) && n > maxNum)
                {
                    maxNum = n;
                }
            }

            var newMaDh = $"DH{(maxNum + 1):D4}";
            var subTotal = items.Sum(i => i.ThanhTien);
            var finalTotal = Math.Max(0, subTotal - discountAmount);

            var fullNote = (ghiChu ?? string.Empty).Trim();
            if (discountAmount > 0 && !string.IsNullOrWhiteSpace(voucherCode))
            {
                var voucherNote = $"Áp mã {voucherCode}: -{discountAmount:N0} ₫";
                fullNote = string.IsNullOrEmpty(fullNote) ? voucherNote : $"{fullNote} ({voucherNote})";
            }

            var donHangElem = new XElement("DonHang",
                new XAttribute("MaDH", newMaDh),
                new XAttribute("NgayLap", DateTime.Now.ToString("yyyy-MM-dd HH:mm")),
                new XAttribute("TrangThai", "Đang xử lý"),
                new XElement("KhachHang",
                    new XElement("HoTen", hoTen.Trim()),
                    new XElement("SoDienThoai", soDienThoai.Trim()),
                    new XElement("Email", (email ?? string.Empty).Trim()),
                    new XElement("DiaChi", diaChi.Trim()),
                    new XElement("GhiChu", fullNote)
                ),
                new XElement("ChiTietDonHang",
                    items.Select(i => new XElement("DongDonHang",
                        new XAttribute("MaLK", i.MaLK),
                        new XAttribute("TenLK", i.TenLK),
                        new XAttribute("Loai", i.Loai),
                        new XAttribute("DonGia", i.DonGia.ToString(CultureInfo.InvariantCulture)),
                        new XAttribute("SoLuong", i.SoLuong),
                        new XAttribute("ThanhTien", i.ThanhTien.ToString(CultureInfo.InvariantCulture))
                    ))
                ),
                new XElement("TongTien", finalTotal.ToString(CultureInfo.InvariantCulture))
            );

            dhDoc.Root!.Add(donHangElem);

            var val = ValidateXDocumentInMemory(dhDoc, "DonHang.xsd");
            if (!val.IsValid)
                return (false, "Thông tin đơn hàng chưa hợp lệ: " + string.Join(" | ", val.Errors), null);

            dhDoc.Save(dhPath);
            dhDoc.Save(GetAppDataFilePath("Orders.xml"));

            // Trừ tồn kho
            if (File.Exists(lkPath))
            {
                var lkDoc = XDocument.Load(lkPath);
                foreach (var item in items)
                {
                    var node = lkDoc.Descendants("LinhKien")
                        .FirstOrDefault(x => (string?)x.Attribute("MaLK") == item.MaLK);
                    if (node is not null)
                    {
                        var currentStock = (int?)node.Element("SoLuongTon") ?? 0;
                        node.SetElementValue("SoLuongTon", Math.Max(0, currentStock - item.SoLuong));
                    }
                }
                lkDoc.Save(lkPath);
                lkDoc.Save(GetAppDataFilePath("Products.xml"));
            }

            // Tự động sinh Serial Number Bảo hành điện tử 36 tháng cho từng sản phẩm
            var warDoc = File.Exists(warPath)
                ? XDocument.Load(warPath)
                : new XDocument(new XDeclaration("1.0", "utf-8", "yes"), new XElement("Warranties"));

            var buyDate = DateTime.Now;
            var expDate = buyDate.AddMonths(36);
            var seq = 1;
            foreach (var item in items)
            {
                for (var q = 0; q < item.SoLuong; q++)
                {
                    var sn = $"SN-{item.MaLK}-{buyDate:yyyyMMdd}-{seq++:D2}";
                    warDoc.Root!.Add(new XElement("Warranty",
                        new XAttribute("serial_number", sn),
                        new XAttribute("order_id", newMaDh),
                        new XAttribute("product_id", item.MaLK),
                        new XAttribute("phone", soDienThoai.Trim()),
                        new XAttribute("status", "Đang hiệu lực"),
                        new XElement("product_name", item.TenLK),
                        new XElement("customer_name", hoTen.Trim()),
                        new XElement("purchase_date", buyDate.ToString("yyyy-MM-dd")),
                        new XElement("expiry_date", expDate.ToString("yyyy-MM-dd")),
                        new XElement("warranty_months", 36),
                        new XElement("note", "Bảo hành chính hãng 36 tháng (1 đổi 1 trong 30 ngày đầu)")
                    ));
                }
            }
            warDoc.Save(warPath);

            return (true, $"Đặt hàng thành công! Mã đơn hàng của bạn là {newMaDh}.", newMaDh);
        }
    }

    public (bool Ok, string Message) UpdateTrangThaiDonHang(string maDh, string trangThaiMoi)
    {
        var path = GetAppDataFilePath("DonHang.xml");
        lock (FileLock)
        {
            var doc = XDocument.Load(path);
            var dh = doc.Descendants("DonHang").FirstOrDefault(x => (string?)x.Attribute("MaDH") == maDh);
            if (dh is null) return (false, $"Không tìm thấy đơn hàng {maDh}.");

            dh.SetAttributeValue("TrangThai", trangThaiMoi);
            doc.Save(path);
            doc.Save(GetAppDataFilePath("Orders.xml"));
            return (true, $"Đã cập nhật trạng thái đơn hàng {maDh} sang \"{trangThaiMoi}\".");
        }
    }

    public DataSetSyncReport RunDataSetBackupAndSqlSync()
    {
        var report = new DataSetSyncReport();
        try
        {
            var backupDir = Path.Combine(_appDataPath, "Backups");
            Directory.CreateDirectory(backupDir);

            var ds = new DataSet("CuaHangLinhKienPC_DataSet");
            lock (FileLock)
            {
                ds.ReadXml(GetAppDataFilePath("LinhKien.xml"));
            }

            var backupXml = Path.Combine(backupDir, "LinhKien_DataSet_Backup.xml");
            ds.WriteXml(backupXml, XmlWriteMode.WriteSchema);

            var totalRows = 0;
            foreach (DataTable table in ds.Tables)
            {
                totalRows += table.Rows.Count;
                report.TableSummaries.Add($"Bảng [{table.TableName}]: {table.Rows.Count} bản ghi");
            }

            var sb = new StringBuilder();
            sb.AppendLine("-- KỊCH BẢN ĐỒNG BỘ CSDL SẢN PHẨM BA ANH TÀI TECH");
            sb.AppendLine($"-- Ngày tạo: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine("IF OBJECT_ID('dbo.LinhKien', 'U') IS NULL");
            sb.AppendLine("BEGIN");
            sb.AppendLine("    CREATE TABLE dbo.LinhKien (");
            sb.AppendLine("        MaLK VARCHAR(10) PRIMARY KEY, Loai NVARCHAR(30) NOT NULL, TenLK NVARCHAR(200) NOT NULL,");
            sb.AppendLine("        HangSX NVARCHAR(80) NOT NULL, Gia DECIMAL(18,0) NOT NULL, SoLuongTon INT NOT NULL,");
            sb.AppendLine("        BaoHanh NVARCHAR(50) NOT NULL, ThongSo NVARCHAR(300) NULL");
            sb.AppendLine("    );");
            sb.AppendLine("END;");

            if (ds.Tables.Contains("LinhKien"))
            {
                var tbl = ds.Tables["LinhKien"]!;
                foreach (DataRow row in tbl.Rows)
                {
                    string Esc(string col) => tbl.Columns.Contains(col)
                        ? (row[col]?.ToString() ?? string.Empty).Replace("'", "''")
                        : string.Empty;

                    var gia = decimal.TryParse(Esc("Gia"), NumberStyles.Any, CultureInfo.InvariantCulture, out var g) ? g : 0;
                    var sl = int.TryParse(Esc("SoLuongTon"), out var s) ? s : 0;

                    sb.AppendLine($"MERGE dbo.LinhKien AS T USING (SELECT '{Esc("MaLK")}' AS MaLK) AS S ON T.MaLK = S.MaLK");
                    sb.AppendLine($"WHEN MATCHED THEN UPDATE SET Loai=N'{Esc("Loai")}', TenLK=N'{Esc("TenLK")}', HangSX=N'{Esc("HangSX")}', Gia={gia}, SoLuongTon={sl}, BaoHanh=N'{Esc("BaoHanh")}', ThongSo=N'{Esc("ThongSo")}'");
                    sb.AppendLine($"WHEN NOT MATCHED THEN INSERT (MaLK, Loai, TenLK, HangSX, Gia, SoLuongTon, BaoHanh, ThongSo) VALUES ('{Esc("MaLK")}', N'{Esc("Loai")}', N'{Esc("TenLK")}', N'{Esc("HangSX")}', {gia}, {sl}, N'{Esc("BaoHanh")}', N'{Esc("ThongSo")}');");
                }
            }

            var sqlPath = Path.Combine(backupDir, "Sync_SQLServer.sql");
            File.WriteAllText(sqlPath, sb.ToString(), Encoding.UTF8);

            report.Success = true;
            report.TableCount = ds.Tables.Count;
            report.TotalRows = totalRows;
            report.BackupXmlRelativePath = "App_Data/Backups/LinhKien_DataSet_Backup.xml";
            report.SqlScriptRelativePath = "App_Data/Backups/Sync_SQLServer.sql";
            report.Message = $"Đã sao lưu toàn bộ {totalRows} sản phẩm và tạo kịch bản đồng bộ máy chủ dữ liệu thành công.";
        }
        catch (Exception ex)
        {
            report.Success = false;
            report.Message = "Lỗi sao lưu dữ liệu: " + ex.Message;
        }
        return report;
    }

    public static string GetWarehouseShelfCode(string? loai, string? maLk)
    {
        var rack = (loai ?? string.Empty).Trim() switch
        {
            "CPU" => "A1",
            "Mainboard" => "A2",
            "VGA" => "B1",
            "RAM" => "C1",
            "SSD" => "C2",
            "PSU" => "D1",
            "Cooler" => "D2",
            "Case" => "E1",
            _ => "A1"
        };
        var num = Regex.Match(maLk ?? "01", @"\d+").Value;
        var slot = num.Length >= 2 ? num[^2..] : "01";
        return $"Kệ {rack}-{slot}";
    }

    public string TransformInvoiceToHtml(string? maDh, string? mau = "le")
    {
        var xmlPath = GetAppDataFilePath("DonHang.xml");
        var templateFile = (mau ?? "le").Trim().ToLowerInvariant() switch
        {
            "doanhnghiep" or "vat" or "b2b" => "HoaDon_DoanhNghiep.xslt",
            "kythuat" or "kho" or "tech" => "PhieuXuatKho_KyThuat.xslt",
            _ => "HoaDon_KhachLe.xslt"
        };

        var xsltPath = GetAppDataFilePath(templateFile);
        if (!File.Exists(xsltPath))
            xsltPath = GetAppDataFilePath("HoaDon.xslt");

        var partsMap = GetAllLinhKien().ToDictionary(x => x.MaLK, StringComparer.OrdinalIgnoreCase);
        var warranties = GetAllWarranties();

        lock (FileLock)
        {
            var doc = XDocument.Load(xmlPath);
            foreach (var dh in doc.Descendants("DonHang"))
            {
                var orderId = (string?)dh.Attribute("MaDH") ?? string.Empty;
                foreach (var dong in dh.Descendants("DongDonHang"))
                {
                    var code = (string?)dong.Attribute("MaLK") ?? string.Empty;
                    partsMap.TryGetValue(code, out var part);
                    var img = part?.HinhAnh ?? "/images/real-parts/cpu-intel.jpg";
                    var ke = GetWarehouseShelfCode(part?.Loai, code);
                    var serials = warranties
                        .Where(w => w.OrderId.Equals(orderId, StringComparison.OrdinalIgnoreCase) &&
                                    w.ProductId.Equals(code, StringComparison.OrdinalIgnoreCase))
                        .Select(w => w.SerialNumber)
                        .ToList();
                    var serialText = serials.Count > 0 ? string.Join(", ", serials) : $"SN-{code}-36M";

                    dong.SetAttributeValue("HinhAnh", img);
                    dong.SetAttributeValue("ViTriKe", ke);
                    dong.SetAttributeValue("Serial", serialText);
                }
            }

            var args = new XsltArgumentList();
            if (!string.IsNullOrWhiteSpace(maDh))
                args.AddParam("MaDHChon", string.Empty, maDh.Trim());

            var transform = new XslCompiledTransform();
            transform.Load(xsltPath);
            using var sw = new Utf8StringWriter();
            using var xmlReader = doc.CreateReader();
            using var xmlWriter = XmlWriter.Create(sw, transform.OutputSettings);
            transform.Transform(xmlReader, args, xmlWriter);
            return sw.ToString();
        }
    }

    public string ExportBuildConfigXml(IEnumerable<string> maLkList, string? tenCauHinh = null)
    {
        var all = GetAllLinhKien().ToDictionary(x => x.MaLK, StringComparer.OrdinalIgnoreCase);
        var selected = maLkList
            .Where(c => !string.IsNullOrWhiteSpace(c) && all.ContainsKey(c.Trim()))
            .Select(c => all[c.Trim()])
            .ToList();

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement("CauHinhPC",
                new XAttribute("PhienBan", "1.0"),
                new XAttribute("NgayTao", DateTime.Now.ToString("yyyy-MM-dd HH:mm")),
                new XAttribute("TenCauHinh", string.IsNullOrWhiteSpace(tenCauHinh) ? "BaAnhTai Custom Rig" : tenCauHinh.Trim()),
                selected.Select(p => new XElement("ThanhPhan",
                    new XAttribute("Loai", p.Loai),
                    new XAttribute("MaLK", p.MaLK),
                    new XElement("TenLK", p.TenLK),
                    new XElement("GiaThamKhao", p.Gia.ToString(CultureInfo.InvariantCulture))
                ))
            )
        );

        using var sw = new Utf8StringWriter();
        doc.Save(sw);
        return sw.ToString();
    }

    public (bool Ok, string Message, List<object> Items, List<string> Warnings) ValidateAndImportBuildXml(string rawXml)
    {
        var items = new List<object>();
        var warnings = new List<string>();
        if (string.IsNullOrWhiteSpace(rawXml))
            return (false, "Nội dung tệp XML trống.", items, warnings);

        XDocument doc;
        try
        {
            doc = XDocument.Parse(rawXml);
        }
        catch (Exception ex)
        {
            return (false, $"Tệp XML sai cú pháp: {ex.Message}", items, warnings);
        }

        var xsdPath = GetAppDataFilePath("BuildConfig.xsd");
        if (File.Exists(xsdPath))
        {
            var schemas = new XmlSchemaSet();
            schemas.Add(string.Empty, xsdPath);
            var xsdErrors = new List<string>();
            doc.Validate(schemas, (_, e) => xsdErrors.Add(e.Message));
            if (xsdErrors.Count > 0)
            {
                return (false, "Kiểm định XSD (BuildConfig.xsd) thất bại: " + string.Join(" | ", xsdErrors.Take(2)), items, warnings);
            }
        }

        var catalog = GetAllLinhKien().ToDictionary(x => x.MaLK, StringComparer.OrdinalIgnoreCase);
        foreach (var node in doc.Descendants("ThanhPhan"))
        {
            var loai = (string?)node.Attribute("Loai") ?? string.Empty;
            var maLk = ((string?)node.Attribute("MaLK") ?? string.Empty).Trim().ToUpperInvariant();
            var oldPrice = ParseDecimal((string?)node.Element("GiaThamKhao"));

            if (!catalog.TryGetValue(maLk, out var livePart))
            {
                warnings.Add($"Mã {maLk} ({loai}) không còn trong danh mục cửa hàng.");
                continue;
            }

            if (livePart.SoLuongTon <= 0)
            {
                warnings.Add($"CẢNH BÁO ĐỎ: [{livePart.MaLK}] {livePart.TenLK} hiện đã HẾT HÀNG trong kho!");
            }
            else if (oldPrice > 0 && oldPrice != livePart.Gia)
            {
                warnings.Add($"Đã cập nhật giá mới cho {livePart.TenLK}: {oldPrice:N0} ₫ → {livePart.Gia:N0} ₫.");
            }

            items.Add(new
            {
                loai = livePart.Loai,
                maLk = livePart.MaLK,
                tenLk = livePart.TenLK,
                gia = livePart.Gia,
                soLuongTon = livePart.SoLuongTon,
                hetHang = livePart.SoLuongTon <= 0
            });
        }

        return (true, $"Kiểm định XSD hợp lệ! Đã nạp {items.Count} linh kiện theo giá kho mới nhất.", items, warnings);
    }

    public (bool Ok, string Message, int MatchCount, string ResultXml) EvaluateLiveXPath(string? sourceFile, string? xpath)
    {
        if (string.IsNullOrWhiteSpace(xpath))
            return (false, "Vui lòng nhập biểu thức truy vấn XPath.", 0, string.Empty);

        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LinhKien.xml", "DonHang.xml", "DanhMuc.xml", "Warranties.xml", "KhuyenMai.xml"
        };
        var file = string.IsNullOrWhiteSpace(sourceFile) || !allowed.Contains(sourceFile.Trim())
            ? "LinhKien.xml"
            : sourceFile.Trim();

        var path = GetAppDataFilePath(file);
        if (!File.Exists(path))
            return (false, $"Không tìm thấy tệp {file}.", 0, string.Empty);

        try
        {
            var xmlDoc = new XmlDocument();
            lock (FileLock)
            {
                xmlDoc.Load(path);
            }

            var nav = xmlDoc.CreateNavigator()!;
            var eval = nav.Evaluate(xpath.Trim());

            if (eval is System.Xml.XPath.XPathNodeIterator iter)
            {
                var sb = new StringBuilder();
                var count = 0;
                while (iter.MoveNext())
                {
                    count++;
                    if (count <= 25 && iter.Current is not null)
                    {
                        sb.AppendLine(iter.Current.OuterXml);
                    }
                }
                if (count == 0)
                    return (true, "Truy vấn hợp lệ nhưng không có nút XML nào khớp điều kiện.", 0, "<!-- 0 node matched -->");

                return (true, $"Tìm thấy {count} nút XML khớp biểu thức XPath trên {file}.", count, sb.ToString().Trim());
            }

            var scalarText = Convert.ToString(eval, CultureInfo.InvariantCulture) ?? string.Empty;
            return (true, $"Kết quả hàm XPath trên {file}: {scalarText}", 1, scalarText);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi cú pháp XPath: {ex.Message}", 0, string.Empty);
        }
    }

    public (bool Ok, string Message) RestoreLinhKienFromDataSetBackup()
    {
        var backupXml = Path.Combine(_appDataPath, "Backups", "LinhKien_DataSet_Backup.xml");
        if (!File.Exists(backupXml))
            return (false, "Chưa có tệp sao lưu DataSet (LinhKien_DataSet_Backup.xml). Hãy bấm Sao lưu trước!");

        try
        {
            var ds = new DataSet();
            ds.ReadXml(backupXml);
            if (!ds.Tables.Contains("LinhKien") || ds.Tables["LinhKien"]!.Rows.Count == 0)
                return (false, "Tệp sao lưu DataSet không chứa bảng LinhKien hợp lệ.");

            var tbl = ds.Tables["LinhKien"]!;
            var restoredList = new List<LinhKienModel>();
            foreach (DataRow row in tbl.Rows)
            {
                string Val(string c) => tbl.Columns.Contains(c) ? (row[c]?.ToString() ?? string.Empty) : string.Empty;
                restoredList.Add(new LinhKienModel
                {
                    MaLK = Val("MaLK"),
                    Loai = Val("Loai"),
                    NoiBat = string.Equals(Val("NoiBat"), "true", StringComparison.OrdinalIgnoreCase),
                    TenLK = Val("TenLK"),
                    HangSX = Val("HangSX"),
                    Gia = ParseDecimal(Val("Gia")),
                    SoLuongTon = int.TryParse(Val("SoLuongTon"), out var sl) ? sl : 0,
                    BaoHanh = string.IsNullOrWhiteSpace(Val("BaoHanh")) ? "36 tháng" : Val("BaoHanh"),
                    ThongSo = Val("ThongSo"),
                    HinhAnh = string.IsNullOrWhiteSpace(Val("HinhAnh")) ? "/images/real-parts/cpu-intel.jpg" : Val("HinhAnh"),
                    MoTa = Val("MoTa")
                });
            }

            var newDoc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("CuaHangPC", restoredList.Select(BuildLinhKienElement))
            );

            var validation = ValidateXDocumentInMemory(newDoc, "LinhKien.xsd");
            if (!validation.IsValid)
                return (false, "Phục hồi thất bại do không khớp LinhKien.xsd: " + string.Join("; ", validation.Errors));

            lock (FileLock)
            {
                newDoc.Save(GetAppDataFilePath("LinhKien.xml"));
                newDoc.Save(GetAppDataFilePath("Products.xml"));
            }

            return (true, $"Đã phục hồi 2 chiều (DataSet.ReadXml → LinhKien.xml) thành công {restoredList.Count} linh kiện!");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi phục hồi DataSet: {ex.Message}");
        }
    }

    public void LogAiConsultMessage(string userPrompt, string aiReply, string? suggestedCodes, string engineMode)
    {
        var path = GetAppDataFilePath("AiConsultMessages.xml");
        lock (FileLock)
        {
            var doc = File.Exists(path)
                ? XDocument.Load(path)
                : new XDocument(new XDeclaration("1.0", "utf-8", "yes"), new XElement("AiConsultMessages"));

            doc.Root!.Add(new XElement("ConsultSession",
                new XAttribute("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                new XAttribute("engine", engineMode),
                new XElement("Prompt", userPrompt),
                new XElement("Reply", aiReply),
                new XElement("SuggestedCodes", suggestedCodes ?? string.Empty)
            ));

            // Giữ tối đa 60 bản ghi gần nhất cho nhẹ file
            var allNodes = doc.Root.Elements("ConsultSession").ToList();
            if (allNodes.Count > 60)
            {
                foreach (var old in allNodes.Take(allNodes.Count - 60)) old.Remove();
            }
            doc.Save(path);
        }
    }

    public string TransformPriceQuoteToHtml(string? loai)
    {
        var xmlPath = GetAppDataFilePath("LinhKien.xml");
        var xsltPath = GetAppDataFilePath("BaoGia.xslt");
        var args = new XsltArgumentList();
        if (!string.IsNullOrWhiteSpace(loai))
            args.AddParam("LoaiLoc", string.Empty, loai.Trim());
        return RunXsltTransform(xmlPath, xsltPath, args);
    }

    private static string RunXsltTransform(string xmlPath, string xsltPath, XsltArgumentList args)
    {
        lock (FileLock)
        {
            var transform = new XslCompiledTransform();
            transform.Load(xsltPath);
            using var sw = new Utf8StringWriter();
            using var xmlWriter = XmlWriter.Create(sw, transform.OutputSettings);
            transform.Transform(xmlPath, args, xmlWriter);
            return sw.ToString();
        }
    }

    public string ReadRawXml(string fileName)
    {
        var path = GetAppDataFilePath(fileName);
        if (!File.Exists(path)) return string.Empty;
        lock (FileLock)
        {
            return File.ReadAllText(path, Encoding.UTF8);
        }
    }

    public async Task<List<RssTinTucModel>> GetTechNewsRssAsync(int maxItems = 6)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(2.0);
            var xmlContent = await client.GetStringAsync("https://vnexpress.net/rss/khoa-hoc-cong-nghe.rss");
            var parsed = ParseRssItems(XDocument.Parse(xmlContent), "Tin Công Nghệ Mới");
            if (parsed.Count > 0) return parsed.Take(maxItems).ToList();
        }
        catch
        {
            // Fallback offline
        }

        var cachePath = GetAppDataFilePath("TinTucCongNghe_Cache.xml");
        if (!File.Exists(cachePath)) return new List<RssTinTucModel>();
        var doc = XDocument.Load(cachePath);
        return ParseRssItems(doc, "Chuyên Đề Phần Cứng").Take(maxItems).ToList();
    }

    private static List<RssTinTucModel> ParseRssItems(XDocument doc, string sourceLabel)
    {
        var idx = 0;
        var list = new List<RssTinTucModel>();
        foreach (var item in doc.Descendants("item"))
        {
            var rawDesc = (string?)item.Element("description") ?? string.Empty;
            var imgMatch = Regex.Match(rawDesc, "src=[\"']([^\"']+)[\"']", RegexOptions.IgnoreCase);
            var cleanDesc = Regex.Replace(rawDesc, "<.*?>", string.Empty).Trim();

            list.Add(new RssTinTucModel
            {
                Title = (string?)item.Element("title") ?? string.Empty,
                Link = (string?)item.Element("link") ?? "#",
                PubDate = (string?)item.Element("pubDate") ?? string.Empty,
                Description = cleanDesc.Length > 185 ? cleanDesc[..185] + "..." : cleanDesc,
                Source = sourceLabel,
                ImageUrl = imgMatch.Success ? imgMatch.Groups[1].Value : NewsFallbackImages[idx % NewsFallbackImages.Length]
            });
            idx++;
        }
        return list;
    }

    public string GenerateStoreRssFeedXml(string baseUrl)
    {
        var items = GetAllLinhKien();
        var rss = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement("rss",
                new XAttribute("version", "2.0"),
                new XElement("channel",
                    new XElement("title", "Ba Anh Tài Tech — Danh Mục Linh Kiện PC Mới"),
                    new XElement("link", baseUrl),
                    new XElement("description", "Cập nhật sản phẩm linh kiện máy tính chính hãng mới nhất"),
                    new XElement("language", "vi-VN"),
                    items.Select(lk => new XElement("item",
                        new XElement("guid", lk.MaLK),
                        new XElement("title", $"[{lk.Loai}] {lk.TenLK} — {lk.Gia:N0} ₫"),
                        new XElement("link", $"{baseUrl}/Products/Detail/{lk.MaLK}"),
                        new XElement("category", lk.Loai),
                        new XElement("description", $"{lk.HangSX} | {lk.ThongSo} | Bảo hành {lk.BaoHanh}")
                    ))
                )
            )
        );
        using var sw = new Utf8StringWriter();
        rss.Save(sw);
        return sw.ToString();
    }

    private static LinhKienModel MapLinhKien(XElement lk) => new()
    {
        MaLK = (string?)lk.Attribute("MaLK") ?? string.Empty,
        Loai = (string?)lk.Attribute("Loai") ?? "CPU",
        NoiBat = (bool?)lk.Attribute("NoiBat") ?? false,
        TenLK = (string?)lk.Element("TenLK") ?? string.Empty,
        HangSX = (string?)lk.Element("HangSX") ?? string.Empty,
        Gia = ParseDecimal((string?)lk.Element("Gia")),
        SoLuongTon = (int?)lk.Element("SoLuongTon") ?? 0,
        BaoHanh = (string?)lk.Element("BaoHanh") ?? "36 tháng",
        ThongSo = (string?)lk.Element("ThongSo") ?? string.Empty,
        HinhAnh = (string?)lk.Element("HinhAnh") ?? "/images/real-parts/cpu-intel.jpg",
        MoTa = (string?)lk.Element("MoTa") ?? string.Empty
    };

    private static XElement BuildLinhKienElement(LinhKienModel m) =>
        new("LinhKien",
            new XAttribute("MaLK", (m.MaLK ?? string.Empty).Trim().ToUpperInvariant()),
            new XAttribute("Loai", (m.Loai ?? "CPU").Trim()),
            new XAttribute("NoiBat", m.NoiBat ? "true" : "false"),
            new XElement("TenLK", (m.TenLK ?? string.Empty).Trim()),
            new XElement("HangSX", (m.HangSX ?? string.Empty).Trim()),
            new XElement("Gia", m.Gia.ToString(CultureInfo.InvariantCulture)),
            new XElement("SoLuongTon", m.SoLuongTon),
            new XElement("BaoHanh", (m.BaoHanh ?? "36 tháng").Trim()),
            new XElement("ThongSo", (m.ThongSo ?? string.Empty).Trim()),
            new XElement("HinhAnh", string.IsNullOrWhiteSpace(m.HinhAnh) ? "/images/real-parts/cpu-intel.jpg" : m.HinhAnh.Trim()),
            new XElement("MoTa", new XCData((m.MoTa ?? string.Empty).Trim()))
        );

    private static decimal ParseDecimal(string? raw) =>
        decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0m;

    private sealed class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
