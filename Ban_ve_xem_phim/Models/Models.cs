using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Ban_ve_xem_phim.Models;

public static class Tone
{
    public static (string Fg, string Bg) Of(string status) => status switch
    {
        "Đã thanh toán" or "Đang chiếu" or "Hoạt động" or "Đang chạy" or "Mở" or "Vàng" or "Đang mở bán" or "P" => ("#34D399", "#0F2E27"),
        "Chờ thanh toán" or "Sắp chiếu" or "Sắp diễn ra" or "Bảo trì" or "T13" or "Ca sáng" => ("#FBBF24", "#33290F"),
        "Đã hủy" or "Đã khóa" or "Hết hạn" or "T18" or "Ngừng chiếu" => ("#F87171", "#3A1B22"),
        "T16" => ("#FB923C", "#3A2412"),
        "Đã sử dụng" or "Bạc" or "K" => ("#A5B4FC", "#1E2347"),
        "Tắt" or "Thường" or "Nháp" => ("#9AA6C0", "#1E2740"),
        _ => ("#38BDF8", "#0F2A44"),
    };
}

public abstract class Badged
{
    [NotMapped] public abstract string BadgeText { get; }
    [NotMapped] public string Fg => Tone.Of(BadgeText).Fg;
    [NotMapped] public string Bg => Tone.Of(BadgeText).Bg;
}

public class Movie : Badged
{
    [Key] public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Duration { get; set; }
    public string Age { get; set; } = "";
    public string Release { get; set; } = "";
    public string Status { get; set; } = "Đang chiếu";
    public double Rating { get; set; } = 8.4;
    public string Poster { get; set; } = "avares://Ban_ve_xem_phim/Assets/Posters/dune2.jpg";
    public string Synopsis { get; set; } = "";
    public string Director { get; set; } = "";
    public string Cast { get; set; } = "";

    [NotMapped] public Avalonia.Media.Imaging.Bitmap? PosterImage => LoadAsset(Poster);
    [NotMapped] public bool HasNoPoster => PosterImage is null;
    [NotMapped] public override string BadgeText => Status;
    [NotMapped] public string GenreDuration => $"{Genre} - {Duration} phút";
    [NotMapped] public string AgeFg => Tone.Of(Age).Fg;
    [NotMapped] public string AgeBg => Tone.Of(Age).Bg;
    [NotMapped] public string StatusFg => Fg;
    [NotMapped] public string StatusBg => Bg;
    [NotMapped] public string DurationText => $"{Duration} phút";
    [NotMapped] public string RatingText => Rating.ToString("0.0");
    public override string ToString() => Title;

    public static Avalonia.Media.Imaging.Bitmap? LoadAsset(string uri)
    {
        if (string.IsNullOrWhiteSpace(uri)) return null;
        try
        {
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri(uri));
            return new Avalonia.Media.Imaging.Bitmap(stream);
        }
        catch { return null; }
    }
}

public class Staff : Badged
{
    [Key] public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "12345678";
    public string Code { get; set; } = "";
    public string Role { get; set; } = "";
    public string Shift { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Status { get; set; } = "Hoạt động";

    [NotMapped] public override string BadgeText => Status;
    [NotMapped] public string Initial => string.IsNullOrWhiteSpace(Name) ? "?" : Name.Split(' ').Last()[..1];
}

/// <summary>
/// Một đơn vé (1 lần thanh toán, có thể gồm nhiều ghế của cùng 1 suất chiếu).
/// Các ghế trong <see cref="Seats"/> sẽ bị KHÓA cho suất <see cref="ShowtimeId"/>
/// cho tới khi vé bị hủy (Status = "Đã hủy").
/// </summary>
public class Ticket : Badged
{
    [Key] public int Id { get; set; }
    public string Code { get; set; } = "";
    public int ShowtimeId { get; set; }
    public string Movie { get; set; } = "";
    public string Room { get; set; } = "";
    public DateTime ShowDate { get; set; } = DateTime.Today;
    public string Show { get; set; } = "";          // "19:30 - Phòng 02"
    public string Seats { get; set; } = "";         // "D5, D6, J1-2"
    public string SeatDetail { get; set; } = "";    // "D5 (VIP), J1-2 (Ghế đôi)"
    public string Customer { get; set; } = "";
    public string Phone { get; set; } = "";
    public long TicketAmount { get; set; }          // Tiền vé (đã gồm phụ thu ngày lễ)
    public long HolidaySurcharge { get; set; }      // Phần phụ thu ngày lễ (để báo cáo)
    public string HolidayName { get; set; } = "";
    public long FoodAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long TotalAmount { get; set; }
    public int SeatCount { get; set; }              // Số người (ghế đôi = 2)
    public string Channel { get; set; } = "";
    public string Status { get; set; } = "";
    public string PaymentMethod { get; set; } = "Tiền mặt";
    public string Cashier { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [NotMapped] public override string BadgeText => Status;
    [NotMapped] public string Price => Navigator.Money(TotalAmount);
    [NotMapped] public string ShowFull => $"{Show} - {ShowDate:dd/MM/yyyy}";
    /// <summary>Vé còn hiệu lực => ghế đang bị khóa.</summary>
    [NotMapped] public bool HoldsSeats => Status != TicketStatus.Cancelled;
    [NotMapped] public IEnumerable<string> SeatLabels =>
        Seats.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public static class TicketStatus
{
    public const string Paid = "Đã thanh toán";
    public const string Pending = "Chờ thanh toán";
    public const string Used = "Đã sử dụng";
    public const string Cancelled = "Đã hủy";
}

/// <summary>Ngày lễ: suất chiếu rơi vào ngày này được cộng thêm SurchargePercent % giá vé.</summary>
public class Holiday
{
    [Key] public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Name { get; set; } = "";
    public int SurchargePercent { get; set; } = 20;

    [NotMapped] public string DateText => Date.ToString("dd/MM/yyyy");
    [NotMapped] public string DayOfWeekText => Date.ToString("dddd", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"));
    [NotMapped] public string SurchargeText => $"+{SurchargePercent}%";
    [NotMapped] public bool IsPast => Date.Date < DateTime.Today;
}

public class Customer : Badged
{
    [Key] public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Password { get; set; } = "12345678";
    public string Tier { get; set; } = "Thường";
    public string Points { get; set; } = "0";
    public string Spend { get; set; } = "0đ";
    public string Joined { get; set; } = "";
    public string Tickets { get; set; } = "0";

    [NotMapped] public override string BadgeText => Tier;
    [NotMapped] public string TierLong => $"Thành viên {Tier}";
}

public class Promo : Badged
{
    [Key] public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Status { get; set; } = "";
    public string Code { get; set; } = "";
    public string Desc { get; set; } = "";
    public string Period { get; set; } = "";

    [NotMapped] public override string BadgeText => Status;
}

public class Room : Badged
{
    [Key] public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Seats { get; set; }
    public string Status { get; set; } = "Mở";

    [NotMapped] public override string BadgeText => Status;
    [NotMapped] public string Info => $"{Type} - {Seats} ghế";
    [NotMapped] public string FullName => $"{Name} - {Type}";
}

public class RoomSeat
{
    [Key] public int Id { get; set; }
    public int RoomId { get; set; }
    public int Row { get; set; }
    public int Col { get; set; }
    public string Label { get; set; } = "";
    public SeatType Type { get; set; }
}

public class Showtime
{
    [Key] public int Id { get; set; }
    public int RoomId { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Today;
    public int StartMinutes { get; set; }
    public int EndMinutes { get; set; }
    public int CleanMinutes { get; set; } = 15;
    public string Format { get; set; } = "2D phụ đề";
    // Giá theo loại ghế (giá ngày thường, chưa gồm phụ thu lễ)
    public long NormalPrice { get; set; } = 90_000;
    public long VipPrice { get; set; } = 110_000;
    public long CouplePrice { get; set; } = 200_000;   // giá cho 1 ghế đôi (2 người)
    public bool IsOpen { get; set; } = true;

    [NotMapped] public DateTime StartAt => Date.Date.AddMinutes(StartMinutes);
    [NotMapped] public string StartText => $"{StartMinutes / 60 % 24:00}:{StartMinutes % 60:00}";
    [NotMapped] public string EndText => $"{EndMinutes / 60 % 24:00}:{EndMinutes % 60:00}";
    [NotMapped] public bool HasStarted => StartAt <= DateTime.Now;
}

public class Showing : Badged
{
    [Key] public int Id { get; set; }
    public string Movie { get; set; } = "";
    public string Age { get; set; } = "";
    public string Room { get; set; } = "";
    public string Time { get; set; } = "";
    public string Sold { get; set; } = "";
    public string Status { get; set; } = "";

    [NotMapped] public override string BadgeText => Status;
    [NotMapped] public string AgeFg => Tone.Of(Age).Fg;
    [NotMapped] public string AgeBg => Tone.Of(Age).Bg;
}

public class ActivityLog
{
    [Key] public int Id { get; set; }
    public string Text { get; set; } = "";
    public string When { get; set; } = "Vừa xong";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public record ActivityItem(string Text, string When);
public record RankItem(string Name, string Value, double Ratio);
public record BarItem(string Label, double Height, string Tip);
public record StatItem(string Title, string Value, string Delta, bool Up) { public string DeltaColor => Up ? "#34D399" : "#F87171"; }
public record Promotion(string Name, string Text, string Valid, string Gradient);
public record FaqStep(string No, string Text);
public record HistoryItem(string Movie, string Date, string Price);
public record ShowSlot(string Time, string Room, string Extra = "", int Id = 0);
public record PriceLine(string Label, string Value);

public enum SeatType { Normal, Vip, Couple, Sold, Maintenance, Aisle }

public class Seat
{
    public string Label { get; init; } = "";
    public SeatType Type { get; set; }
    public bool Selected { get; set; }
    public int Row { get; init; }
    public int Col { get; init; }
    public bool Selectable => Type is SeatType.Normal or SeatType.Vip or SeatType.Couple;
    public bool IsCouple => Type == SeatType.Couple;
}

public static class SeatLayoutFactory
{
    /// <summary>Hàng A..I (12 ghế) + hàng J ghế đôi (6 cặp), có lối đi giữa.</summary>
    public static List<List<Seat>> Create(int rows = 9, int cols = 12, int soldSeed = 7)
    {
        var rnd = new Random(soldSeed);
        var result = new List<List<Seat>>();
        for (int r = 0; r < rows; r++)
        {
            var line = new List<Seat>();
            char letter = (char)('A' + r);
            for (int c = 1; c <= cols; c++)
            {
                var t = r >= rows - 4 && r < rows - 1 ? SeatType.Vip : SeatType.Normal;
                if (rnd.NextDouble() < 0.18) t = SeatType.Sold;
                if (r == 3 && c == 5) t = SeatType.Maintenance;
                line.Add(new Seat { Label = $"{letter}{c}", Type = t, Row = r, Col = c });
            }
            result.Add(line);
        }
        var couple = new List<Seat>();
        char cl = (char)('A' + rows);
        for (int i = 0; i < cols / 2; i++)
            couple.Add(new Seat { Label = $"{cl}{i * 2 + 1}-{i * 2 + 2}", Type = i == 2 ? SeatType.Sold : SeatType.Couple, Row = rows, Col = i + 1 });
        result.Add(couple);
        return result;
    }
}
