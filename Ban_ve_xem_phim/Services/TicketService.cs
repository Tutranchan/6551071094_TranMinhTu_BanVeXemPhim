using System;
using System.Collections.Generic;
using System.Linq;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Services;

/// <summary>Thông tin một yêu cầu bán vé (từ quầy POS hoặc khách đặt online).</summary>
public class SellRequest
{
    public Showtime Showtime { get; init; } = null!;
    public List<Seat> Seats { get; init; } = new();
    public long FoodAmount { get; init; }
    public long DiscountAmount { get; init; }
    public string Customer { get; init; } = "Khách lẻ";
    public string Phone { get; init; } = "-";
    public string Channel { get; init; } = "Quầy";
    public string PaymentMethod { get; init; } = "Tiền mặt";
    public string Cashier { get; init; } = "";
}

public record SellResult(bool Ok, string Message, Ticket? Ticket = null, PriceQuote? Quote = null);

/// <summary>
/// NGHIỆP VỤ BÁN VÉ
///  1. Không bán cho suất đã đóng bán hoặc đã bắt đầu chiếu.
///  2. Kiểm tra lại ghế ngay trong transaction: nếu có ghế đã bị bán (ví dụ quầy khác vừa bán)
///     thì từ chối => đảm bảo 1 ghế không bao giờ bán 2 lần.
///  3. Giá vé được tính lại ở đây (theo loại ghế + ngày lễ), không tin số tiền từ giao diện.
/// </summary>
public static class TicketService
{
    public static SellResult Sell(SellRequest r)
    {
        var st = r.Showtime;
        if (r.Seats.Count == 0) return new(false, "Chưa chọn ghế nào.");
        if (!st.IsOpen) return new(false, "Suất chiếu này đang tạm ngừng bán vé.");
        if (st.HasStarted) return new(false, $"Suất {st.StartText} {st.Date:dd/MM} đã bắt đầu chiếu, không thể bán vé.");

        using var db = new CineTixDbContext();
        using var tx = db.Database.BeginTransaction();

        // (2) Ghế đã bán bị khóa: kiểm tra lại trong CSDL
        var sold = SeatService.SoldLabels(db, st.Id);
        var conflicts = r.Seats.Where(s => sold.Contains(s.Label)).Select(s => s.Label).ToList();
        if (conflicts.Count > 0)
            return new(false, $"Ghế {string.Join(", ", conflicts)} đã được bán. Vui lòng chọn ghế khác.");
        var invalid = r.Seats.Where(s => !s.Selectable).Select(s => s.Label).ToList();
        if (invalid.Count > 0)
            return new(false, $"Ghế {string.Join(", ", invalid)} không thể bán (bảo trì / lối đi).");

        // (3) Tính tiền theo loại ghế + ngày lễ
        var day = st.Date.Date;
        var holiday = db.Holidays.FirstOrDefault(h => h.Date == day);
        var quote = PricingService.Quote(st, r.Seats, holiday);
        long discount = Math.Clamp(r.DiscountAmount, 0, quote.TicketAmount);
        long total = quote.TicketAmount + r.FoodAmount - discount;

        var roomName = db.Rooms.Find(st.RoomId)?.Name ?? $"Phòng {st.RoomId}";
        int nextId = (db.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;

        var ticket = new Ticket
        {
            Code = $"V{nextId:00000}",
            ShowtimeId = st.Id,
            Movie = st.MovieTitle,
            Room = roomName,
            ShowDate = st.Date.Date,
            Show = $"{st.StartText} - {roomName}",
            Seats = string.Join(", ", r.Seats.Select(s => s.Label)),
            SeatDetail = string.Join(", ", r.Seats.Select(s => $"{s.Label} ({PricingService.TypeName(s.Type)})")),
            SeatCount = quote.People,
            Customer = r.Customer,
            Phone = r.Phone,
            TicketAmount = quote.TicketAmount,
            HolidaySurcharge = quote.HolidaySurcharge,
            HolidayName = holiday?.Name ?? "",
            FoodAmount = r.FoodAmount,
            DiscountAmount = discount,
            TotalAmount = total,
            Channel = r.Channel,
            PaymentMethod = r.PaymentMethod,
            Status = TicketStatus.Paid,
            Cashier = r.Cashier,
            CreatedAt = DateTime.Now,
        };
        db.Tickets.Add(ticket);
        db.ActivityLogs.Add(new ActivityLog
        {
            Text = $"{(r.Channel == "Online" ? "Khách đặt online" : "Thu ngân bán")} vé {ticket.Code} ({ticket.Seats}) - {st.MovieTitle}",
            When = "Vừa xong",
        });
        db.SaveChanges();
        tx.Commit();

        return new(true, $"Đã bán vé {ticket.Code} ({ticket.Seats}) - {Navigator.Money(total)}", ticket, quote);
    }

    /// <summary>Hủy/hoàn vé: chỉ cho phép trước giờ chiếu. Ghế được mở khóa ngay sau khi hủy.</summary>
    public static (bool Ok, string Message) Cancel(int ticketId)
    {
        using var db = new CineTixDbContext();
        var t = db.Tickets.Find(ticketId);
        if (t == null) return (false, "Không tìm thấy vé.");
        if (t.Status is TicketStatus.Cancelled or TicketStatus.Used) return (false, $"Vé đang ở trạng thái \"{t.Status}\", không thể hủy.");

        var st = db.Showtimes.Find(t.ShowtimeId);
        if (st != null && st.HasStarted) return (false, "Suất chiếu đã bắt đầu, không thể hoàn vé.");

        t.Status = TicketStatus.Cancelled;
        db.ActivityLogs.Add(new ActivityLog { Text = $"Hoàn/Hủy vé {t.Code} - mở lại ghế {t.Seats}", When = "Vừa xong" });
        db.SaveChanges();
        return (true, $"Đã hủy vé {t.Code}. Ghế {t.Seats} đã được mở bán lại.");
    }
}
