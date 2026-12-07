using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        using var db = new CineTixDbContext();
        var ticketCount = db.Tickets.Count();
        var showCount = db.Showtimes.Count();
        var showings = db.Showings.ToList();
        var activities = db.ActivityLogs.OrderByDescending(a => a.Id).Take(6)
            .Select(a => new ActivityItem(a.Text, a.When)).ToList();

        Stats.ItemsSource = new List<StatItem>
        {
            new("Doanh thu hôm nay", "48.200.000đ", "+12% so với hôm qua", true),
            new("Vé đã bán", (606 + ticketCount).ToString(), "+8% so với hôm qua", true),
            new("Suất chiếu hôm nay", showCount.ToString(), "4 suất sắp bắt đầu", true),
            new("Tỷ lệ lấp đầy", "72%", "-3% so với hôm qua", false),
        };
        Chart.ItemsSource = MockData.Revenue7;
        Top.ItemsSource = MockData.TopMovies;
        Shows.ItemsSource = showings;
        Activity.ItemsSource = activities;

        TabWeek.Click += (_, _) => { Navigator.Activate(TabWeek, TabWeek, TabMonth); Chart.ItemsSource = MockData.Revenue7; };
        TabMonth.Click += (_, _) =>
        {
            Navigator.Activate(TabMonth, TabWeek, TabMonth);
            Chart.ItemsSource = new[] { ("Tuần 1", 150, "210tr"), ("Tuần 2", 190, "260tr"), ("Tuần 3", 170, "238tr"), ("Tuần 4", 230, "310tr") }
                .Select(x => new BarItem(x.Item1, x.Item2, x.Item3)).ToList();
        };
        BtnQuickSell.Click += (_, _) => StaffShell.Current?.OpenCustom(new PosView());
        BtnAllShows.Click += (_, _) => StaffShell.Current?.Open("showtimes");
    }
}
