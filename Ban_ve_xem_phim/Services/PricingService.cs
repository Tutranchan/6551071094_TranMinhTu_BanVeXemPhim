using System;
using System.Collections.Generic;
using System.Linq;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Services;

/// <summary>Kết quả tính tiền vé cho danh sách ghế đã chọn.</summary>
public class PriceQuote
{
    public int NormalCount, VipCount, CoupleCount;
    public long NormalAmount, VipAmount, CoupleAmount;
    public Holiday? Holiday;
    public long HolidaySurcharge;

    /// <summary>Số người (ghế đôi tính 2 người).</summary>
    public int People => NormalCount + VipCount + CoupleCount * 2;
    /// <summary>Tiền vé theo giá ngày thường.</summary>
    public long BaseAmount => NormalAmount + VipAmount + CoupleAmount;
    /// <summary>Tiền vé cuối cùng = giá ngày thường + phụ thu ngày lễ.</summary>
    public long TicketAmount => BaseAmount + HolidaySurcharge;

    /// <summary>Các dòng hiển thị trên hóa đơn / vé in.</summary>
    public List<PriceLine> Lines(Showtime st)
    {
        var lines = new List<PriceLine>();
        if (NormalCount > 0) lines.Add(new($"Ghế thường x{NormalCount} ({Navigator.Money(st.NormalPrice)})", Navigator.Money(NormalAmount)));
        if (VipCount > 0) lines.Add(new($"Ghế VIP x{VipCount} ({Navigator.Money(st.VipPrice)})", Navigator.Money(VipAmount)));
        if (CoupleCount > 0) lines.Add(new($"Ghế đôi x{CoupleCount} ({Navigator.Money(st.CouplePrice)})", Navigator.Money(CoupleAmount)));
        if (Holiday != null && HolidaySurcharge > 0)
            lines.Add(new($"Phụ thu {Holiday.Name} (+{Holiday.SurchargePercent}%)", Navigator.Money(HolidaySurcharge)));
        return lines;
    }
}

/// <summary>
/// NGHIỆP VỤ GIÁ VÉ
///  1. Giá theo loại ghế: lấy từ suất chiếu (NormalPrice / VipPrice / CouplePrice).
///  2. Ngày lễ: nếu ngày chiếu nằm trong bảng Holidays thì cộng thêm SurchargePercent %.
///     Tiền phụ thu được làm tròn lên bội số 1.000đ.
///  Ghế đã bán / bảo trì / lối đi không tính tiền (không chọn được).
/// </summary>
public static class PricingService
{
    /// <summary>Giá gốc (ngày thường) của 1 ghế theo loại.</summary>
    public static long BasePrice(Showtime st, SeatType type) => type switch
    {
        SeatType.Normal => st.NormalPrice,
        SeatType.Vip => st.VipPrice,
        SeatType.Couple => st.CouplePrice,
        _ => 0,
    };

    /// <summary>Tiền phụ thu lễ cho một số tiền gốc.</summary>
    public static long Surcharge(long baseAmount, Holiday? holiday)
    {
        if (holiday == null || holiday.SurchargePercent <= 0) return 0;
        long raw = baseAmount * holiday.SurchargePercent / 100;
        return RoundUp1000(raw);
    }

    /// <summary>Giá 1 ghế đã gồm phụ thu lễ (dùng cho tooltip trên sơ đồ ghế).</summary>
    public static long SeatPrice(Showtime st, SeatType type, Holiday? holiday)
    {
        long b = BasePrice(st, type);
        return b + Surcharge(b, holiday);
    }

    public static long RoundUp1000(long v) => (v + 999) / 1000 * 1000;

    /// <summary>Tìm ngày lễ trong danh sách (dùng khi đã có sẵn list, ví dụ lúc seed).</summary>
    public static Holiday? FindHoliday(IEnumerable<Holiday> holidays, DateTime date)
        => holidays.FirstOrDefault(h => h.Date.Date == date.Date);

    /// <summary>Tìm ngày lễ trong CSDL.</summary>
    public static Holiday? FindHoliday(DateTime date)
    {
        using var db = new CineTixDbContext();
        var d = date.Date;
        return db.Holidays.FirstOrDefault(h => h.Date == d);
    }

    /// <summary>Tính tiền cho các ghế được chọn của một suất chiếu.</summary>
    public static PriceQuote Quote(Showtime st, IEnumerable<Seat> seats, Holiday? holiday)
    {
        var q = new PriceQuote { Holiday = holiday };
        foreach (var s in seats)
        {
            switch (s.Type)
            {
                case SeatType.Normal: q.NormalCount++; q.NormalAmount += st.NormalPrice; break;
                case SeatType.Vip: q.VipCount++; q.VipAmount += st.VipPrice; break;
                case SeatType.Couple: q.CoupleCount++; q.CoupleAmount += st.CouplePrice; break;
            }
        }
        q.HolidaySurcharge = Surcharge(q.BaseAmount, holiday);
        return q;
    }

    public static string TypeName(SeatType t) => t switch
    {
        SeatType.Normal => "Thường",
        SeatType.Vip => "VIP",
        SeatType.Couple => "Ghế đôi",
        SeatType.Sold => "Đã bán",
        SeatType.Maintenance => "Bảo trì",
        _ => "Lối đi",
    };
}
