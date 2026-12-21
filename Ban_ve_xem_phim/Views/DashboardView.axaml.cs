using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;
using Ban_ve_xem_phim.Services;

namespace Ban_ve_xem_phim.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        using var db = new CineTixDbContext();
        var today = DateTime.Today;
        var allTickets = db.Tickets.Where(t => t.Status != TicketStatus.Cancelled).ToList();
        var todayTickets = allTickets.Where(t => t.ShowDate.Date == today).ToList();

        long todayRev = todayTickets.Sum(t => t.TotalAmount);
        long yestRev = allTickets.Where(t => t.ShowDate.Date == today.AddDays(-1)).Sum(t => t.TotalAmount);
        int todayPeople = todayTickets.Sum(t => Math.Max(1, t.SeatCount));

        var todayShows = db.Showtimes.Where(s => s.Date == today).OrderBy(s => s.StartMinutes).ToList();
        var rooms = db.Rooms.ToDictionary(r => r.Id, r => r);
        var movies = db.Movies.ToDictionary(m => m.Id, m => m);
        var soldByShow = SeatService.SoldPeople(db, todayShows.Select(s => s.Id));
        var roomCaps = SeatService.RoomCapacities(db);

        int totalCap = todayShows.Sum(s => roomCaps.GetValueOrDefault(s.RoomId, 100));
        int totalSold = todayShows.Sum(s => soldByShow.GetValueOrDefault(s.Id));
        int fillPct = totalCap > 0 ? totalSold * 100 / totalCap : 0;

        string deltaRev = yestRev > 0 ? $"{(todayRev - yestRev) * 100 / yestRev:+#;-#;0}% so với hôm qua" : "Dữ liệu thực tế";

        Stats.ItemsSource = new List<StatItem>
        {
            new("Doanh thu hôm nay", Navigator.Money(todayRev), deltaRev, todayRev >= yestRev),
            new("Vé đã bán hôm nay", todayPeople.ToString(), $"{todayTickets.Count} đơn hợp lệ", true),
            new("Suất chiếu hôm nay", todayShows.Count.ToString(), $"{todayShows.Count(s => !s.HasStarted)} suất sắp chiếu", true),
            new("Tỷ lệ lấp đầy", $"{fillPct}%", $"{totalSold}/{totalCap} ghế", fillPct >= 30),
        };

        // Doanh thu 7 ngày gần nhất từ CSDL
        var rev7Days = Enumerable.Range(0, 7).Select(i => today.AddDays(-(6 - i)))
            .Select(d => new { Day = d, Sum = allTickets.Where(t => t.ShowDate.Date == d).Sum(t => t.TotalAmount) })
            .ToList();
        long max7 = Math.Max(1, rev7Days.Max(x => x.Sum));
        var bars7 = rev7Days.Select(x => new BarItem(
            x.Day.ToString("dd/MM"),
            Math.Max(8, x.Sum * 195.0 / max7),
            $"{x.Sum / 1_000_000.0:0.0}tr")).ToList();
        Chart.ItemsSource = bars7;

        // Top 5 phim bán chạy theo doanh thu thực
        var topMovies = allTickets.GroupBy(t => t.Movie)
            .Select(g => new { Name = g.Key, Sum = g.Sum(t => t.TotalAmount) })
            .OrderByDescending(x => x.Sum)
            .Take(5)
            .ToList();
        long maxMv = Math.Max(1, topMovies.Select(x => x.Sum).DefaultIfEmpty(1).Max());
        Top.ItemsSource = topMovies.Select(x => new RankItem(x.Name, Navigator.Money(x.Sum), (double)x.Sum / maxMv)).ToList();

        // Suất chiếu sắp tới hôm nay
        Shows.ItemsSource = todayShows.Take(6).Select(s =>
        {
            var r = rooms.GetValueOrDefault(s.RoomId);
            var m = movies.GetValueOrDefault(s.MovieId);
            int cap = roomCaps.GetValueOrDefault(s.RoomId, r?.Seats ?? 100);
            int sold = soldByShow.GetValueOrDefault(s.Id);
            return new Showing
            {
                Movie = s.MovieTitle,
                Age = m?.Age ?? "P",
                Room = r?.Name ?? $"P{s.RoomId:00}",
                Time = s.StartText,
                Sold = $"{sold}/{cap}",
                Status = s.HasStarted ? "Đã chiếu" : (s.IsOpen ? "Đang mở bán" : "Tắt"),
            };
        }).ToList();

        Activity.ItemsSource = db.ActivityLogs.OrderByDescending(a => a.Id).Take(6)
            .Select(a => new ActivityItem(a.Text, a.When)).ToList();

        TabWeek.Click += (_, _) => { Navigator.Activate(TabWeek, TabWeek, TabMonth); Chart.ItemsSource = bars7; };
        TabMonth.Click += (_, _) =>
        {
            Navigator.Activate(TabMonth, TabWeek, TabMonth);
            var weeks = Enumerable.Range(0, 4).Select(w =>
            {
                var end = today.AddDays(-w * 7);
                var start = end.AddDays(-6);
                long sum = allTickets.Where(t => t.ShowDate.Date >= start && t.ShowDate.Date <= end).Sum(t => t.TotalAmount);
                return (Label: $"T{4 - w}", Sum: sum);
            }).Reverse().ToList();
            long maxW = Math.Max(1, weeks.Max(x => x.Sum));
            Chart.ItemsSource = weeks.Select(x => new BarItem(x.Label, Math.Max(10, x.Sum * 195.0 / maxW), $"{x.Sum / 1_000_000.0:0.0}tr")).ToList();
        };
        BtnQuickSell.Click += (_, _) => StaffShell.Current?.OpenCustom(new PosView());
        BtnAllShows.Click += (_, _) => StaffShell.Current?.Open("showtimes");
    }
}
