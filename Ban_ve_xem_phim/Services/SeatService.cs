using System;
using System.Collections.Generic;
using System.Linq;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Services;

/// <summary>
/// NGHIỆP VỤ SƠ ĐỒ GHẾ
///  - Sơ đồ ghế lấy theo phòng chiếu (bảng RoomSeats, admin vẽ ở màn "Phòng chiếu &amp; ghế").
///  - Ghế đã bán của một suất = tất cả ghế nằm trong các vé của suất đó mà chưa bị hủy.
///  - Ghế đã bán được đánh dấu SeatType.Sold => SeatMap không cho chọn (bị khóa).
/// </summary>
public static class SeatService
{
    /// <summary>Đọc sơ đồ ghế của phòng (chưa đánh dấu ghế bán).</summary>
    public static List<List<Seat>> LoadRoomLayout(CineTixDbContext db, int roomId)
    {
        var dbSeats = db.RoomSeats.Where(s => s.RoomId == roomId)
            .OrderBy(s => s.Row).ThenBy(s => s.Col).ToList();

        if (dbSeats.Count == 0)
        {
            // Phòng chưa có sơ đồ -> dùng sơ đồ mặc định
            var def = SeatLayoutFactory.Create();
            foreach (var s in def.SelectMany(r => r).Where(s => s.Type == SeatType.Sold)) s.Type = SeatType.Normal;
            return def;
        }

        return dbSeats.GroupBy(s => s.Row).OrderBy(g => g.Key)
            .Select(g => g.Select(s => new Seat { Label = s.Label, Type = s.Type, Row = s.Row, Col = s.Col }).ToList())
            .ToList();
    }

    /// <summary>Tách chuỗi "A1, A2, J1-2" thành danh sách nhãn ghế.</summary>
    public static IEnumerable<string> SplitLabels(string seats)
        => seats.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Tập nhãn ghế đã bán (đang bị khóa) của một suất chiếu.</summary>
    public static HashSet<string> SoldLabels(CineTixDbContext db, int showtimeId)
    {
        var seatStrings = db.Tickets
            .Where(t => t.ShowtimeId == showtimeId && t.Status != TicketStatus.Cancelled)
            .Select(t => t.Seats)
            .ToList();
        return seatStrings.SelectMany(SplitLabels).ToHashSet();
    }

    /// <summary>Sơ đồ ghế của một suất chiếu: ghế đã bán chuyển thành Sold (khóa).</summary>
    public static List<List<Seat>> LoadForShowtime(Showtime st)
    {
        using var db = new CineTixDbContext();
        var layout = LoadRoomLayout(db, st.RoomId);
        var sold = SoldLabels(db, st.Id);
        foreach (var seat in layout.SelectMany(r => r))
        {
            if (sold.Contains(seat.Label) && seat.Selectable)
                seat.Type = SeatType.Sold;
        }
        return layout;
    }

    /// <summary>Sức chứa (số người) của sơ đồ: ghế đôi = 2.</summary>
    public static int Capacity(IEnumerable<Seat> seats)
        => seats.Sum(s => s.Type switch
        {
            SeatType.Normal or SeatType.Vip => 1,
            SeatType.Couple => 2,
            SeatType.Sold => s.Label.Contains('-') ? 2 : 1,
            _ => 0,
        });

    /// <summary>Sức chứa từng phòng (đọc từ RoomSeats).</summary>
    public static Dictionary<int, int> RoomCapacities(CineTixDbContext db)
    {
        var result = new Dictionary<int, int>();
        foreach (var room in db.Rooms.ToList())
            result[room.Id] = Capacity(LoadRoomLayout(db, room.Id).SelectMany(r => r));
        return result;
    }

    /// <summary>Số người đã mua vé của từng suất (vé chưa hủy).</summary>
    public static Dictionary<int, int> SoldPeople(CineTixDbContext db, IEnumerable<int> showtimeIds)
    {
        var ids = showtimeIds.ToList();
        return db.Tickets
            .Where(t => ids.Contains(t.ShowtimeId) && t.Status != TicketStatus.Cancelled)
            .GroupBy(t => t.ShowtimeId)
            .Select(g => new { g.Key, People = g.Sum(t => t.SeatCount) })
            .ToDictionary(x => x.Key, x => x.People);
    }
}
