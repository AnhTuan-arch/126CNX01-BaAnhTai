using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaAnhTai.Models;
using BaAnhTai.Services;
using Microsoft.AspNetCore.Mvc;

namespace BaAnhTai.Controllers;

[Route("api/ai")]
public class AiChatController : Controller
{
    private readonly XmlPcStoreService _service;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public AiChatController(XmlPcStoreService service, IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _service = service;
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public sealed class ChatRequest
    {
        public string? Message { get; set; }
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest? req)
    {
        var prompt = (req?.Message ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Json(new { ok = false, reply = "Bạn hãy nhập câu hỏi, tên linh kiện hoặc ngân sách cần tư vấn nhé!" });
        }

        var catalog = _service.GetAllLinhKien();
        var inStock = catalog.Where(x => x.SoLuongTon > 0).ToList();

        // 1. Xử lý tức thì các câu chào hỏi, hỏi thông tin liên hệ, bảo hành, voucher để trả lời chuẩn xác 100%
        var direct = TryHandleConversationalOrInfoIntent(prompt, inStock);
        if (direct.Handled)
        {
            _service.LogAiConsultMessage(prompt, direct.Reply, string.Join(",", direct.Codes), "SmartIntentAI");
            return Json(new { ok = true, reply = direct.Reply, suggestedCodes = direct.Codes });
        }

        // 2. Nếu là yêu cầu Build cấu hình / Tìm linh kiện kỹ thuật: ưu tiên tính toán cấu hình chuẩn tương thích & đúng ngân sách trước
        var localSmart = BuildPrecisionHardwareResponse(prompt, inStock);

        // Thử kết hợp mô hình Cloud AI nếu kết nối mạng khả dụng
        var apiKey = _config["AiAssistant:ApiKey"]?.Trim();
        var modelName = _config["AiAssistant:Model"]?.Trim() ?? "gemini-2.0-flash";
        string? cloudReply = null;

        if (!string.IsNullOrWhiteSpace(apiKey) && !localSmart.ForceDeterministicBuild)
        {
            cloudReply = await TryCallCloudAiAsync(apiKey, modelName, prompt, inStock);
        }

        string finalReply;
        List<string> suggestedCodes;
        string engineMode;

        if (!string.IsNullOrWhiteSpace(cloudReply))
        {
            finalReply = cloudReply;
            suggestedCodes = ExtractMentionedCodes(cloudReply, inStock);
            if (suggestedCodes.Count == 0 && localSmart.Codes.Count > 0)
            {
                suggestedCodes = localSmart.Codes;
            }
            engineMode = "CloudAI";
        }
        else
        {
            finalReply = localSmart.Reply;
            suggestedCodes = localSmart.Codes;
            engineMode = "PrecisionInventoryAI";
        }

        _service.LogAiConsultMessage(prompt, finalReply, string.Join(",", suggestedCodes), engineMode);

        return Json(new
        {
            ok = true,
            reply = finalReply,
            suggestedCodes
        });
    }

    private (bool Handled, string Reply, List<string> Codes) TryHandleConversationalOrInfoIntent(
        string prompt, List<LinhKienModel> inStock)
    {
        var lower = prompt.ToLowerInvariant().Trim();
        var hasHardwareOrBudgetWord = Regex.IsMatch(lower,
            @"(build|cấu hình|dàn|bộ pc|lắp|máy|cpu|vga|card|main|ram|ssd|ổ cứng|nguồn|psu|case|vỏ|tản|intel|amd|rtx|rx\s*\d|ryzen|core\s*i|core\s*ultra|ddr4|ddr5|am4|am5|lga|\d+\s*(triệu|tr\b|củ|k\b)|gaming|đồ họa|render|văn phòng|lập trình|stream|so sánh)");

        // Câu chào hỏi xã giao ("chào", "hi", "hello", "alo", "shop ơi"...) -> KHÔNG tự ý đổ cấu hình 8 món!
        if (!hasHardwareOrBudgetWord && Regex.IsMatch(lower, @"^(xin\s*chào|chào|hi\b|hello\b|hey\b|alo\b|shop\s*ơi|ad\s*ơi|bạn\s*ơi|có\s*ai|ê\b|ok\b|cảm\s*ơn|thank)"))
        {
            if (lower.Contains("cảm ơn") || lower.Contains("thank"))
            {
                return (true,
                    "Rất vui được hỗ trợ bạn! Nếu cần điều chỉnh ngân sách, đổi linh kiện hoặc gặp trực tiếp kỹ thuật viên qua Zalo/SMS 0853 094 839, bạn cứ nhắn mình bất cứ lúc nào nhé!",
                    new List<string>());
            }

            return (true,
                $"Chào bạn! Mình là Trợ lý AI Kỹ Thuật của Ba Anh Tài Tech (kho hiện sẵn {inStock.Count} mã linh kiện chính hãng).\n" +
                "Bạn muốn mình hỗ trợ mục nào hôm nay?\n" +
                "• Lên cấu hình trọn bộ đúng ngân sách (VD: \"Build PC Gaming 15 triệu\", \"Máy đồ họa 30 triệu\")\n" +
                "• Tìm lẻ linh kiện (VD: \"Card màn hình dưới 10 triệu\", \"CPU Intel tầm 5 triệu\")\n" +
                "• Tư vấn nâng cấp & kiểm tra tương thích Socket / RAM / Nguồn",
                new List<string>());
        }

        // Hỏi thông tin liên hệ / Zalo / SĐT / Showroom / Founders
        if (Regex.IsMatch(lower, @"(liên hệ|số điện thoại|sdt|sđt|hotline|zalo|messenger|địa chỉ|showroom|cửa hàng ở đâu|founder|sáng lập|chủ shop)"))
        {
            return (true,
                "Thông tin liên hệ chính thức của Ba Anh Tài Tech:\n" +
                "• Hotline / Zalo / SMS trực tiếp nhân viên: 0853 094 839\n" +
                "• Đội ngũ sáng lập (Co-Founders): Nguyễn Nhuận Trị – Phan Minh Anh Tuấn – Nguyễn Tiến Hoàng\n" +
                "• Showroom chính: 48 Cao Thắng, Quận Hải Châu, TP. Đà Nẵng (Mở cửa 08:00 – 21:30)\n" +
                "• Bạn cũng có thể vào mục [Hồ Sơ] trên thanh menu để bấm chuyển thẳng qua Zalo hoặc SMS nhân viên 1 chạm!",
                new List<string>());
        }

        // Hỏi chính sách bảo hành / đổi trả
        if (!hasHardwareOrBudgetWord && Regex.IsMatch(lower, @"(bảo hành|đổi trả|1 đổi 1|chính sách|trả góp)"))
        {
            return (true,
                "Chính sách hậu mãi tại Ba Anh Tài Tech:\n" +
                "• Bảo hành điện tử chính hãng từ 24 – 120 tháng (mặc định 36 tháng cho CPU, Mainboard, VGA, RAM), tự cấp mã Serial ngay khi đặt hàng.\n" +
                "• Lỗi 1 đổi 1 mới 100% trong 30 ngày đầu từ nhà sản xuất.\n" +
                "• Miễn phí lắp ráp đi dây chuẩn Studio, cập nhật BIOS và hỗ trợ kỹ thuật qua Zalo/SMS 0853 094 839.",
                new List<string>());
        }

        // Hỏi mã giảm giá / Voucher
        if (Regex.IsMatch(lower, @"(voucher|mã giảm|khuyến mãi|mã ưu đãi|code giảm)"))
        {
            var vouchers = _service.GetAllVouchers();
            var sb = new StringBuilder("Các mã Voucher đang mở áp dụng trực tiếp tại Giỏ hàng:\n");
            foreach (var v in vouchers)
            {
                sb.AppendLine($"• {v.MaCode}: {v.TenKM} (Đơn từ {v.DonToiThieu:N0}đ)");
            }
            sb.Append("Bạn chỉ cần bấm nút [Giỏ hàng] ở góc phải trên màn hình để chọn áp mã 1 chạm!");
            return (true, sb.ToString(), new List<string>());
        }

        return (false, string.Empty, new List<string>());
    }

    private static (string Reply, List<string> Codes, bool ForceDeterministicBuild) BuildPrecisionHardwareResponse(
        string prompt, List<LinhKienModel> inStock)
    {
        var lower = prompt.ToLowerInvariant();

        // 1. Câu hỏi so sánh trực tiếp 9800X3D vs 265K (hoặc AMD vs Intel)
        if ((lower.Contains("9800x3d") && lower.Contains("265k")) ||
            (lower.Contains("so sánh") && lower.Contains("cpu")))
        {
            return (
                "Đối chiếu 2 vi xử lý cao cấp đang sẵn kho:\n" +
                "• [LK002] AMD Ryzen 7 9800X3D (13.690.000đ · Socket AM5): Mạnh số 1 cho Gaming FPS cao nhờ 104MB 3D V-Cache, đi cùng Main B650 [LK006] rất kinh tế.\n" +
                "• [LK001] Intel Core Ultra 7 265K (11.490.000đ · Socket LGA1851): Sở hữu 20 nhân / 20 luồng + NPU AI, vượt trội khi làm đồ họa, dựng phim Premiere/Blender đa nhiệm và tiết kiệm hơn 2,2 triệu!\n" +
                "Nếu bạn thiên về Chơi game hãy chọn 9800X3D, còn vừa Làm việc nặng vừa Game thì 265K tối ưu P/P hơn.",
                new List<string>(),
                true
            );
        }

        var parsedBudget = ParseVietnameseBudget(lower);
        var wantsFullBuild = Regex.IsMatch(lower,
            @"(build|cấu hình|dàn|bộ\s*pc|lắp\s*máy|máy\s*tính|pc\s*gaming|máy\s*đồ\s*họa|máy\s*văn\s*phòng|lập\s*trình|render|stream)");

        // Nhận diện nếu khách chỉ hỏi TÌM LẺ 1 nhóm linh kiện (VD: "tìm card màn hình dưới 10 triệu", "có ssd 1tb nào rẻ không")
        var singleCat = DetectSingleCategoryQuery(lower);
        if (!wantsFullBuild && singleCat is not null)
        {
            var candidates = inStock.Where(x => x.Loai.Equals(singleCat, StringComparison.OrdinalIgnoreCase)).ToList();

            if (lower.Contains("intel")) candidates = candidates.Where(x => x.HangSX.Equals("Intel", StringComparison.OrdinalIgnoreCase) || x.ThongSo.Contains("LGA", StringComparison.OrdinalIgnoreCase)).ToList();
            if (lower.Contains("amd") || lower.Contains("ryzen") || lower.Contains("radeon")) candidates = candidates.Where(x => x.HangSX.Equals("AMD", StringComparison.OrdinalIgnoreCase) || x.TenLK.Contains("Radeon", StringComparison.OrdinalIgnoreCase) || x.ThongSo.Contains("AM", StringComparison.OrdinalIgnoreCase)).ToList();
            if (lower.Contains("ddr4")) candidates = candidates.Where(x => x.ThongSo.Contains("DDR4", StringComparison.OrdinalIgnoreCase)).ToList();
            if (lower.Contains("ddr5")) candidates = candidates.Where(x => x.ThongSo.Contains("DDR5", StringComparison.OrdinalIgnoreCase)).ToList();

            if (parsedBudget.HasValue)
            {
                var underCap = candidates.Where(x => x.Gia <= parsedBudget.Value * 1.12m).OrderByDescending(x => x.Gia).ToList();
                if (underCap.Count > 0) candidates = underCap;
                else candidates = candidates.OrderBy(x => Math.Abs(x.Gia - parsedBudget.Value)).ToList();
            }
            else if (lower.Contains("rẻ") || lower.Contains("tiết kiệm") || lower.Contains("phổ thông"))
            {
                candidates = candidates.OrderBy(x => x.Gia).ToList();
            }
            else if (lower.Contains("mạnh nhất") || lower.Contains("cao cấp") || lower.Contains("flagship"))
            {
                candidates = candidates.OrderByDescending(x => x.Gia).ToList();
            }
            else
            {
                candidates = candidates.OrderBy(x => x.Gia).ToList();
            }

            var top = candidates.Take(4).ToList();
            if (top.Count > 0)
            {
                var sb = new StringBuilder($"Gợi ý các mẫu {singleCat} phù hợp nhất đang sẵn hàng tại kho:\n");
                foreach (var item in top)
                {
                    sb.AppendLine($"• [{item.MaLK}] {item.TenLK} — {item.Gia:N0} ₫ (Sẵn {item.SoLuongTon} SP · {item.ThongSo})");
                }
                sb.Append("Bạn có thể mở mục [Linh Kiện] hoặc [So Sánh] để xem chi tiết từng mẫu nhé!");
                return (sb.ToString(), new List<string>(), true);
            }
        }

        // Nếu người dùng nhập câu hỏi chung chung chưa rõ ý định và không có ngân sách -> hỏi lại nhẹ nhàng thay vì tự bịa cấu hình!
        if (!wantsFullBuild && !parsedBudget.HasValue)
        {
            return (
                "Để mình tư vấn chính xác nhất với nhu cầu của bạn, bạn cho mình biết thêm nhé:\n" +
                "1. Ngân sách dự kiến của bạn khoảng bao nhiêu triệu (VD: 12 triệu, 20 triệu, 35 triệu)?\n" +
                "2. Bạn dùng máy chủ yếu để Chơi game (Full HD / 2K / 4K), Làm đồ họa 3D / Dựng phim, hay Lập trình / Văn phòng?",
                new List<string>(),
                false
            );
        }

        // 2. THUẬT TOÁN TỐI ƯU CẤU HÌNH 8 LINH KIỆN ĐỒNG BỘ SOCKET/RAM/PSU KHỚP SÁT NGÂN SÁCH
        var isWorkstation = Regex.IsMatch(lower, @"(đồ họa|render|3d|dựng phim|premiere|blender|kiến trúc|ai\b)");
        var isOfficeOrCode = Regex.IsMatch(lower, @"(văn phòng|học tập|kế toán|lập trình|code|sinh viên)");
        var preferIntel = lower.Contains("intel") || lower.Contains("core i") || lower.Contains("core ultra");
        var preferAmd = lower.Contains("amd") || lower.Contains("ryzen");

        decimal targetBudget = parsedBudget ?? (isOfficeOrCode ? 13_500_000m : (isWorkstation ? 38_000_000m : 25_000_000m));

        var bestBuild = OptimizeCompatibleEightPartBuild(inStock, targetBudget, isWorkstation, isOfficeOrCode, preferIntel, preferAmd);
        var total = bestBuild.Sum(x => x.Gia);
        var codes = bestBuild.Select(x => x.MaLK).ToList();

        var purposeLabel = isWorkstation ? "Đồ họa & Render đa nhiệm"
            : (isOfficeOrCode ? "Lập trình & Văn phòng mượt mà" : "Chiến Game tối ưu FPS");

        var replySb = new StringBuilder();
        if (parsedBudget.HasValue && parsedBudget.Value < total * 0.90m)
        {
            replySb.AppendLine($"Với mức ngân sách {parsedBudget.Value:N0}đ, dưới đây là cấu hình đầy đủ 8 linh kiện rời chính hãng tiết kiệm nhất đang sẵn kho ({total:N0} ₫):");
        }
        else
        {
            replySb.AppendLine($"Đề xuất cấu hình {purposeLabel} chuẩn tương thích 100% theo ngân sách ~{targetBudget:N0} ₫:");
        }

        foreach (var p in bestBuild)
        {
            replySb.AppendLine($"• {p.Loai}: [{p.MaLK}] {p.TenLK} — {p.Gia:N0} ₫");
        }

        replySb.AppendLine($"Tổng cộng: {total:N0} ₫ (Tất cả đều sẵn hàng & bảo hành chính hãng 36 tháng).");
        replySb.Append("Bạn bấm nút bên dưới để nạp thẳng đủ 8 linh kiện này sang trang Build PC nhé!");

        return (replySb.ToString(), codes, true);
    }

    private static List<LinhKienModel> OptimizeCompatibleEightPartBuild(
        List<LinhKienModel> inStock,
        decimal targetBudget,
        bool isWorkstation,
        bool isOffice,
        bool preferIntel,
        bool preferAmd)
    {
        // Định nghĩa các nền tảng đồng bộ (Platform) hợp lệ 100%
        var platforms = new[]
        {
            new { Socket = "LGA1700", Ram = "DDR4", Vendor = "Intel" },
            new { Socket = "AM4",     Ram = "DDR4", Vendor = "AMD"   },
            new { Socket = "AM5",     Ram = "DDR5", Vendor = "AMD"   },
            new { Socket = "LGA1700", Ram = "DDR5", Vendor = "Intel" },
            new { Socket = "LGA1851", Ram = "DDR5", Vendor = "Intel" }
        };

        // Tỷ trọng phân bổ ngân sách hợp lý cho từng mục đích sử dụng
        double wCpu = isWorkstation ? 0.25 : (isOffice ? 0.22 : 0.21);
        double wVga = isWorkstation ? 0.36 : (isOffice ? 0.34 : 0.42);
        double wMain = 0.12;
        double wRam = isWorkstation ? 0.09 : 0.07;
        double wSsd = 0.06;
        double wPsu = 0.055;
        double wCase = 0.04;
        double wCooler = 0.035;

        List<LinhKienModel>? bestCandidate = null;
        decimal bestScore = decimal.MaxValue;

        foreach (var pf in platforms)
        {
            if (preferIntel && pf.Vendor != "Intel") continue;
            if (preferAmd && pf.Vendor != "AMD") continue;

            var cpus = inStock.Where(x => x.Loai == "CPU" &&
                x.ThongSo.Contains(pf.Socket, StringComparison.OrdinalIgnoreCase) &&
                (x.ThongSo.Contains(pf.Ram, StringComparison.OrdinalIgnoreCase) || x.ThongSo.Contains("DDR4/DDR5", StringComparison.OrdinalIgnoreCase))).ToList();

            var mains = inStock.Where(x => x.Loai == "Mainboard" &&
                x.ThongSo.Contains(pf.Socket, StringComparison.OrdinalIgnoreCase) &&
                x.ThongSo.Contains(pf.Ram, StringComparison.OrdinalIgnoreCase)).ToList();

            var rams = inStock.Where(x => x.Loai == "RAM" &&
                x.ThongSo.Contains(pf.Ram, StringComparison.OrdinalIgnoreCase)).ToList();

            var vgas = inStock.Where(x => x.Loai == "VGA").ToList();
            var ssds = inStock.Where(x => x.Loai == "SSD").ToList();
            var psus = inStock.Where(x => x.Loai == "PSU").ToList();
            var cases = inStock.Where(x => x.Loai == "Case").ToList();
            var coolers = inStock.Where(x => x.Loai == "Cooler").ToList();

            if (cpus.Count == 0 || mains.Count == 0 || rams.Count == 0 || vgas.Count == 0 ||
                ssds.Count == 0 || psus.Count == 0 || cases.Count == 0 || coolers.Count == 0)
                continue;

            LinhKienModel Closest(List<LinhKienModel> list, decimal idealCap)
            {
                var under = list.Where(x => x.Gia <= idealCap * 1.12m).OrderByDescending(x => x.Gia).FirstOrDefault();
                return under ?? list.OrderBy(x => x.Gia).First();
            }

            var cpu = Closest(cpus, targetBudget * (decimal)wCpu);
            var main = Closest(mains, targetBudget * (decimal)wMain);
            var vga = Closest(vgas, targetBudget * (decimal)wVga);
            var ram = Closest(rams, targetBudget * (decimal)wRam);
            var ssd = Closest(ssds, targetBudget * (decimal)wSsd);

            // Ràng buộc Tản nhiệt đủ TDP cho CPU
            int cpuTdp = ParseIntRegex(cpu.ThongSo, @"TDP\s*(\d+)\s*W", 105);
            var validCoolers = coolers.Where(c => ParseIntRegex(c.ThongSo, @"Giải nhiệt tối đa\s*(\d+)\s*W", 220) >= cpuTdp).ToList();
            if (validCoolers.Count == 0) validCoolers = coolers;
            var cooler = Closest(validCoolers, targetBudget * (decimal)wCooler);

            // Ràng buộc Vỏ Case vừa Mainboard ATX/Micro-ATX, chiều dài VGA & Rad tản nước
            bool isMainAtx = main.ThongSo.Contains("Chuẩn ATX", StringComparison.OrdinalIgnoreCase);
            int gpuLen = ParseIntRegex(vga.ThongSo, @"Dài\s*(\d+)\s*mm", 260);
            int coolerRad = ParseIntRegex(cooler.ThongSo, @"Rad\s*(\d+)\s*mm", 0);

            var validCases = cases.Where(c =>
                (!isMainAtx || !c.ThongSo.Contains("Chỉ hỗ trợ Micro-ATX", StringComparison.OrdinalIgnoreCase)) &&
                ParseIntRegex(c.ThongSo, @"VGA tối đa\s*(\d+)\s*mm", 350) >= gpuLen &&
                (coolerRad == 0 || ParseIntRegex(c.ThongSo, @"Rad\s*(\d+)\s*mm", 240) >= coolerRad)
            ).ToList();
            if (validCases.Count == 0) validCases = cases.Where(c => !c.ThongSo.Contains("Chỉ hỗ trợ Micro-ATX", StringComparison.OrdinalIgnoreCase)).ToList();
            var pcCase = Closest(validCases, targetBudget * (decimal)wCase);

            // Ràng buộc Nguồn PSU đủ công suất thực cho CPU + VGA
            int vgaTdp = ParseIntRegex(vga.ThongSo, @"TDP\s*(\d+)\s*W", 165);
            int vgaRecPsu = ParseIntRegex(vga.ThongSo, @"Nguồn đề xuất\s*(\d+)\s*W", 550);
            int reqPsuW = Math.Max(vgaRecPsu, cpuTdp + vgaTdp + 150);
            var validPsus = psus.Where(p => ParseIntRegex(p.ThongSo, @"Công suất\s*(\d+)\s*W", 650) >= reqPsuW).ToList();
            if (validPsus.Count == 0) validPsus = psus.OrderByDescending(p => p.Gia).Take(1).ToList();
            var psu = Closest(validPsus, Math.Max(targetBudget * (decimal)wPsu, validPsus.Min(x => x.Gia)));

            var build = new List<LinhKienModel> { cpu, main, vga, ram, ssd, psu, pcCase, cooler };

            // Nếu tổng vượt quá ngân sách mục tiêu (> 104%), tự động hạ bậc VGA / CPU / SSD / RAM hợp lý trong cùng Platform
            for (int step = 0; step < 6 && build.Sum(x => x.Gia) > targetBudget * 1.04m; step++)
            {
                bool downgraded = false;
                // Thử hạ bậc món đang chiếm vượt tỷ trọng nhiều nhất
                var cheaperVga = vgas.Where(x => x.Gia < vga.Gia).OrderByDescending(x => x.Gia).FirstOrDefault();
                var cheaperCpu = cpus.Where(x => x.Gia < cpu.Gia).OrderByDescending(x => x.Gia).FirstOrDefault();
                var cheaperMain = mains.Where(x => x.Gia < main.Gia).OrderByDescending(x => x.Gia).FirstOrDefault();
                var cheaperRam = rams.Where(x => x.Gia < ram.Gia).OrderByDescending(x => x.Gia).FirstOrDefault();
                var cheaperSsd = ssds.Where(x => x.Gia < ssd.Gia).OrderByDescending(x => x.Gia).FirstOrDefault();

                if (cheaperMain is not null && main.Gia > targetBudget * 0.15m) { main = cheaperMain; downgraded = true; }
                else if (cheaperRam is not null && ram.Gia > targetBudget * 0.09m) { ram = cheaperRam; downgraded = true; }
                else if (cheaperSsd is not null && ssd.Gia > targetBudget * 0.08m) { ssd = cheaperSsd; downgraded = true; }
                else if (cheaperCpu is not null && cpu.Gia > vga.Gia * 0.72m) { cpu = cheaperCpu; downgraded = true; }
                else if (cheaperVga is not null) { vga = cheaperVga; downgraded = true; }
                else if (cheaperCpu is not null) { cpu = cheaperCpu; downgraded = true; }

                if (!downgraded) break;

                // Tính lại PSU vừa đủ sau khi hạ CPU/VGA để tiết kiệm thêm cho khách
                cpuTdp = ParseIntRegex(cpu.ThongSo, @"TDP\s*(\d+)\s*W", 65);
                vgaTdp = ParseIntRegex(vga.ThongSo, @"TDP\s*(\d+)\s*W", 115);
                vgaRecPsu = ParseIntRegex(vga.ThongSo, @"Nguồn đề xuất\s*(\d+)\s*W", 550);
                reqPsuW = Math.Max(vgaRecPsu, cpuTdp + vgaTdp + 140);
                var fitPsus = psus.Where(p => ParseIntRegex(p.ThongSo, @"Công suất\s*(\d+)\s*W", 550) >= reqPsuW).OrderBy(p => p.Gia).ToList();
                if (fitPsus.Count > 0 && fitPsus[0].Gia < psu.Gia) psu = fitPsus[0];

                build = new List<LinhKienModel> { cpu, main, vga, ram, ssd, psu, pcCase, cooler };
            }

            // Ngược lại, nếu tổng còn dư nhiều dưới 85% ngân sách, ưu tiên nâng VGA hoặc CPU mạnh hơn!
            for (int step = 0; step < 4 && build.Sum(x => x.Gia) < targetBudget * 0.85m; step++)
            {
                var curSum = build.Sum(x => x.Gia);
                var remain = targetBudget - curSum;
                var betterVga = vgas.Where(x => x.Gia > vga.Gia && (x.Gia - vga.Gia) <= remain * 1.05m).OrderByDescending(x => x.Gia).FirstOrDefault();
                if (betterVga is not null)
                {
                    int bRecPsu = ParseIntRegex(betterVga.ThongSo, @"Nguồn đề xuất\s*(\d+)\s*W", 650);
                    int bLen = ParseIntRegex(betterVga.ThongSo, @"Dài\s*(\d+)\s*mm", 300);
                    if (ParseIntRegex(pcCase.ThongSo, @"VGA tối đa\s*(\d+)\s*mm", 350) >= bLen)
                    {
                        vga = betterVga;
                        if (ParseIntRegex(psu.ThongSo, @"Công suất\s*(\d+)\s*W", 650) < bRecPsu)
                        {
                            var upPsu = psus.Where(p => ParseIntRegex(p.ThongSo, @"Công suất\s*(\d+)\s*W", 750) >= bRecPsu).OrderBy(p => p.Gia).FirstOrDefault();
                            if (upPsu is not null) psu = upPsu;
                        }
                        build = new List<LinhKienModel> { cpu, main, vga, ram, ssd, psu, pcCase, cooler };
                        continue;
                    }
                }

                var betterCpu = cpus.Where(x => x.Gia > cpu.Gia && (x.Gia - cpu.Gia) <= remain * 1.05m).OrderByDescending(x => x.Gia).FirstOrDefault();
                if (betterCpu is not null)
                {
                    cpu = betterCpu;
                    build = new List<LinhKienModel> { cpu, main, vga, ram, ssd, psu, pcCase, cooler };
                    continue;
                }
                break;
            }

            var sum = build.Sum(x => x.Gia);
            // Phạt nặng nếu vượt ngân sách quá 6% để luôn tôn trọng túi tiền của khách
            var diffPenalty = sum > targetBudget * 1.05m
                ? (sum - targetBudget) * 2.6m
                : Math.Abs(targetBudget - sum);

            if (diffPenalty < bestScore)
            {
                bestScore = diffPenalty;
                bestCandidate = build;
            }
        }

        if (bestCandidate is not null) return bestCandidate;

        // Fallback an toàn nếu người dùng lọc hãng không khớp
        return OptimizeCompatibleEightPartBuild(inStock, targetBudget, isWorkstation, isOffice, false, false);
    }

    private static string? DetectSingleCategoryQuery(string lower)
    {
        if (Regex.IsMatch(lower, @"(card\s*màn\s*hình|card\s*đồ\s*họa|\bvga\b|\bgpu\b|\brtx\b|\bradeon\b)")) return "VGA";
        if (Regex.IsMatch(lower, @"(\bcpu\b|vi\s*xử\s*lý|\bchip\b)")) return "CPU";
        if (Regex.IsMatch(lower, @"(\bmain\b|mainboard|bo\s*mạch)")) return "Mainboard";
        if (Regex.IsMatch(lower, @"(\bram\b|bộ\s*nhớ\s*trong)")) return "RAM";
        if (Regex.IsMatch(lower, @"(\bssd\b|ổ\s*cứng|\bnvme\b)")) return "SSD";
        if (Regex.IsMatch(lower, @"(\bpsu\b|bộ\s*nguồn|nguồn\s*máy\s*tính|nguồn\s*\d+w)")) return "PSU";
        if (Regex.IsMatch(lower, @"(\bcase\b|vỏ\s*máy|vỏ\s*thùng)")) return "Case";
        if (Regex.IsMatch(lower, @"(tản\s*nhiệt|\bcooler\b|\baio\b)")) return "Cooler";
        return null;
    }

    private static decimal? ParseVietnameseBudget(string lower)
    {
        var mTr = Regex.Match(lower, @"(\d+(?:[.,]\d+)?)\s*(triệu|tr\b|củ|m\b)");
        if (mTr.Success && decimal.TryParse(mTr.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var trVal))
        {
            if (trVal >= 1m && trVal <= 300m) return trVal * 1_000_000m;
        }

        var mRaw = Regex.Match(lower, @"\b(\d{7,9})\b");
        if (mRaw.Success && decimal.TryParse(mRaw.Groups[1].Value, out var vndVal) && vndVal >= 1_000_000m)
        {
            return vndVal;
        }

        return null;
    }

    private static int ParseIntRegex(string input, string pattern, int fallback)
    {
        var m = Regex.Match(input ?? string.Empty, pattern, RegexOptions.IgnoreCase);
        return m.Success && int.TryParse(m.Groups[1].Value, out var val) ? val : fallback;
    }

    private async Task<string?> TryCallCloudAiAsync(string apiKey, string model, string userPrompt, List<LinhKienModel> inStock)
    {
        var catalogSummary = string.Join("\n", inStock.Take(50).Select(p =>
            $"- [{p.MaLK}] ({p.Loai}) {p.TenLK} | {p.Gia:N0}đ | {p.ThongSo}"));

        var systemPrompt =
            "Bạn là Trợ lý AI Kỹ thuật của cửa hàng máy tính Ba Anh Tài Tech (Hotline/Zalo: 0853094839). " +
            "Nếu khách chỉ chào hỏi hoặc hỏi thông tin, hãy đáp lại thân thiện ngắn gọn, KHÔNG tự ý liệt kê cấu hình 8 món. " +
            "Khi khách cần tư vấn linh kiện hoặc build PC, chỉ chọn mã [LKxxx] có trong kho dưới đây, đảm bảo 100% đúng Socket CPU-Mainboard, đúng chuẩn RAM DDR4/DDR5 và tổng tiền bám sát ngân sách khách yêu cầu:\n" +
            catalogSummary;

        var payload = JsonSerializer.Serialize(new
        {
            systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = userPrompt } } }
            },
            generationConfig = new { temperature = 0.3, maxOutputTokens = 400 }
        });

        var endpoints = apiKey.StartsWith("AQ.", StringComparison.OrdinalIgnoreCase)
            ? new[]
            {
                $"https://aiplatform.googleapis.com/v1/publishers/google/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}",
                $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}"
            }
            : new[]
            {
                $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}"
            };

        foreach (var url in endpoints)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(3.5);
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var resp = await client.PostAsync(url, content);
                if (!resp.IsSuccessStatusCode) continue;

                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("candidates", out var cands) &&
                    cands.GetArrayLength() > 0 &&
                    cands[0].TryGetProperty("content", out var cObj) &&
                    cObj.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var txtEl))
                {
                    var text = txtEl.GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(text)) return text;
                }
            }
            catch
            {
                // Chuyển tiếp sang PrecisionInventoryAI nội bộ
            }
        }

        return null;
    }

    private static List<string> ExtractMentionedCodes(string text, List<LinhKienModel> inStock)
    {
        var valid = inStock.Select(x => x.MaLK).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return Regex.Matches(text, @"LK\d{3}", RegexOptions.IgnoreCase)
            .Select(m => m.Value.ToUpperInvariant())
            .Where(valid.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
