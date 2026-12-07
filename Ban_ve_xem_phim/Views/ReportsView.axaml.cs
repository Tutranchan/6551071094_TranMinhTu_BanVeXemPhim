using Avalonia.Controls;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        Daily.ItemsSource = MockData.RevenueDaily();
        MovieBars.ItemsSource = MockData.MovieRevenue;
        Ranking.ItemsSource = MockData.StaffRank;
        FRoom.ItemsSource = new[] { "Tất cả phòng", "Phòng 01", "Phòng 02", "Phòng 03", "Phòng 04", "Phòng 05" };
        FRoom.SelectedIndex = 0;

        var tabs = new[] { T0, T1, T2, T3, T4 };
        foreach (var t in tabs) t.Click += (_, _) => Navigator.Activate(t, tabs);
        var ranges = new[] { R0, R1, R2, R3 };
        foreach (var r in ranges) r.Click += (_, _) => Navigator.Activate(r, ranges);
    }
}
