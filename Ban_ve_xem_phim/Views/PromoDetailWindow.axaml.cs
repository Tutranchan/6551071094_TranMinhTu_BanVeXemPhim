using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class PromoDetailWindow : Window
{
    public bool BookRequested { get; private set; }

    public PromoDetailWindow()
    {
        InitializeComponent();
    }

    public PromoDetailWindow(Promotion promo) : this()
    {
        var detail = GetDetails(promo);

        TxtBadge.Text = detail.Badge;
        TxtTitle.Text = promo.Name;
        TxtSubtitle.Text = promo.Text;
        TxtCode.Text = detail.Code;
        TxtPrice.Text = detail.PriceHighlight;
        ListItems.ItemsSource = detail.Items;
        TxtValid.Text = promo.Valid;
        TxtCondition.Text = detail.Condition;

        BtnCloseTop.Click += (_, _) => Close();
        BtnClose.Click += (_, _) => Close();
        BtnBookNow.Click += (_, _) =>
        {
            BookRequested = true;
            Close();
        };

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) Close();
        };
    }

    private sealed record ComboDetail(string Badge, string Code, string PriceHighlight, string[] Items, string Condition);

    private static ComboDetail GetDetails(Promotion promo)
    {
        var name = promo.Name.ToLowerInvariant();
        if (name.Contains("combo") || name.Contains("bắp"))
        {
            return new ComboDetail(
                "COMBO BẮP NƯỚC",
                "COMBO20",
                "79.000đ (Gốc 99.000đ)",
                new[]
                {
                    "01 Bắp rang bơ cỡ lớn (64oz) — tự chọn vị Phô mai, Caramel hoặc Bơ mặn",
                    "02 Nước ngọt cỡ vừa (22oz) — Coca-Cola, Sprite hoặc Fanta",
                    "Giảm trực tiếp 20% khi đặt kèm vé xem phim bất kỳ trên CineTix",
                    "Nhận combo nhanh tại quầy Bắp Nước ưu tiên bằng mã QR vé"
                },
                "Áp dụng cho tất cả suất chiếu 2D, 3D và IMAX. Không giới hạn số lượng combo trên mỗi hóa đơn."
            );
        }

        if (name.Contains("thứ tư") || name.Contains("wed"))
        {
            return new ComboDetail(
                "ƯU ĐÃI THỨ TƯ",
                "WED60",
                "Đồng giá 60.000đ / vé",
                new[]
                {
                    "Đồng giá 60.000đ cho mọi ghế Thường và ghế VIP tại các phòng chiếu 2D",
                    "Áp dụng cho toàn bộ khung giờ chiếu trong ngày Thứ Tư hàng tuần",
                    "Tiết kiệm đến 35% so với giá vé ngày thường",
                    "Hỗ trợ tích điểm thành viên CineTix bình thường"
                },
                "Không áp dụng cho các ngày Lễ, Tết và suất chiếu đặc biệt. Mỗi tài khoản tối đa 6 vé/tuần."
            );
        }

        if (name.Contains("thành viên") || name.Contains("new"))
        {
            return new ComboDetail(
                "QUÀ THÀNH VIÊN MỚI",
                "NEWMEM",
                "Tặng 01 vé 2D miễn phí",
                new[]
                {
                    "Tặng ngay 01 vé xem phim 2D miễn phí cho khách hàng đăng ký mới",
                    "Cộng thêm 100 điểm thưởng khởi đầu vào ví thành viên CineTix",
                    "Ưu tiên đặt trước vé sớm cho các phim bom tấn sắp chiếu",
                    "Miễn phí nâng hạng ghế VIP trong lần đặt vé đầu tiên"
                },
                "Chỉ áp dụng 01 lần cho tài khoản đăng ký mới và xác thực số điện thoại thành công."
            );
        }

        return new ComboDetail(
            "ƯU ĐÃI CINETIX",
            ExtractCode(promo.Valid),
            promo.Text,
            new[]
            {
                $"Áp dụng ưu đãi: {promo.Text}",
                "Sử dụng trực tiếp khi đặt vé Online trên ứng dụng CineTix",
                "Có thể kết hợp tích điểm thành viên cho mọi giao dịch"
            },
            "Vui lòng kiểm tra thời hạn sử dụng trước khi thanh toán tại bước chọn ghế."
        );
    }

    private static string ExtractCode(string valid)
    {
        var idx = valid.IndexOf("Mã:", StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return "CINETIX";
        var rest = valid[(idx + 3)..].Trim();
        var space = rest.IndexOf(' ');
        return space > 0 ? rest[..space] : rest;
    }
}
