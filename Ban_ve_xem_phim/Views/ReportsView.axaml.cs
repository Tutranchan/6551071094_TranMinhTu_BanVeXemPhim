using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class ReportsView : UserControl
{
    private const string AllRooms = "Tất cả phòng";
    private List<Ticket> _allTickets = new();
    private int _daysBack = 30;
    private List<Ticket> _filtered = new();

    public ReportsView()
    {
        InitializeComponent();

        using (var db = new CineTixDbContext())
        {
            _allTickets = db.Tickets.ToList();
            var rooms = new[] { AllRooms }.Concat(db.Rooms.OrderBy(r => r.Id).Select(r => r.Name)).ToList();
            FRoom.ItemsSource = rooms;
            FRoom.SelectedIndex = 0;
        }

        var tabs = new[] { T0, T1, T2, T3, T4 };
        foreach (var t in tabs) t.Click += (_, _) => Navigator.Activate(t, tabs);

        var ranges = new[] { R0, R1, R2, R3 };
        var rangeDays = new[] { 1, 7, 30, 3650 };
        for (int i = 0; i < ranges.Length; i++)
        {
            int idx = i;
            ranges[i].Click += (_, _) =>
            {
                _daysBack = rangeDays[idx];
                Navigator.Activate(ranges[idx], ranges);
                Refresh();
            };
        }
        FRoom.SelectionChanged += (_, _) => Refresh();
        BtnExportCsv.Click += (_, _) => ExportCsv();

        Refresh();
    }

    private void Refresh()
    {
        var today = DateTime.Today;
        var from = _daysBack == 1 ? today : today.AddDays(-(_daysBack - 1));
        var room = FRoom.SelectedItem as string;

        PeriodText.Text = _daysBack >= 3650 ? "Toàn thời gian" : $"{from:dd/MM/yyyy} - {today:dd/MM/yyyy}";

        var inRange = _allTickets.Where(t =>
            t.ShowDate.Date >= from && t.ShowDate.Date <= today
            && (room is null or AllRooms || t.Room == room)).ToList();

        var valid = inRange.Where(t => t.Status != TicketStatus.Cancelled).ToList();
        int cancelledCount = inRange.Count(t => t.Status == TicketStatus.Cancelled);
        _filtered = valid;

        long totalRev = valid.Sum(t => t.TotalAmount);
        long holidayRev = valid.Sum(t => t.HolidaySurcharge);
        long foodRev = valid.Sum(t => t.FoodAmount);
        int people = valid.Sum(t => Math.Max(1, t.SeatCount));
        long avgOrder = valid.Count > 0 ? totalRev / valid.Count : 0;

        KpiTotal.Text = Navigator.Money(totalRev);
        KpiHoliday.Text = $"Phụ thu ngày lễ: {Navigator.Money(holidayRev)}";
        KpiTickets.Text = people.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"));
        KpiOrders.Text = $"{valid.Count} đơn vé hợp lệ";
        KpiFood.Text = Navigator.Money(foodRev);
        KpiFoodPct.Text = totalRev > 0 ? $"Chiếm {foodRev * 100 / totalRev}% tổng doanh thu" : "0% tổng doanh thu";
        KpiAvg.Text = Navigator.Money(avgOrder);
        KpiCancelled.Text = $"{cancelledCount} vé đã hoàn/hủy";

        // Kênh bán
        int online = valid.Count(t => t.Channel == "Online");
        int counter = valid.Count - online;
        int pctOnline = valid.Count > 0 ? online * 100 / valid.Count : 50;
        int pctCounter = valid.Count > 0 ? 100 - pctOnline : 50;
        ChanTotal.Text = $"{valid.Count} đơn";
        ChanBar.ColumnDefinitions = new ColumnDefinitions($"{Math.Max(1, pctOnline)}*,4,{Math.Max(1, pctCounter)}*");
        ChanOnline.Text = $"Online: {pctOnline}% ({online} đơn)";
        ChanCounter.Text = $"Tại quầy: {pctCounter}% ({counter} đơn)";

        // Biểu đồ doanh thu theo ngày (tối đa 14 ngày gần nhất trong kỳ)
        int chartDays = Math.Min(_daysBack == 1 ? 1 : _daysBack, 14);
        var dailyData = Enumerable.Range(0, chartDays)
            .Select(i => today.AddDays(-(chartDays - 1 - i)))
            .Select(d => new { Date = d, Sum = valid.Where(t => t.ShowDate.Date == d).Sum(t => t.TotalAmount) })
            .ToList();
        long maxDay = Math.Max(1, dailyData.Max(x => x.Sum));
        Daily.ItemsSource = dailyData.Select(x => new BarItem(
            x.Date.ToString("dd/MM"),
            Math.Max(6, x.Sum * 170.0 / maxDay),
            Navigator.Money(x.Sum))).ToList();

        // Top 5 phim doanh thu cao nhất
        var byMovie = valid.GroupBy(t => t.Movie)
            .Select(g => new { Movie = g.Key, Sum = g.Sum(t => t.TotalAmount) })
            .OrderByDescending(x => x.Sum)
            .Take(5)
            .ToList();
        long maxMv = Math.Max(1, byMovie.Select(x => x.Sum).DefaultIfEmpty(1).Max());
        MovieBars.ItemsSource = byMovie.Select(x => new BarItem(
            x.Movie.Length > 12 ? x.Movie[..12] + "…" : x.Movie,
            Math.Max(12, x.Sum * 165.0 / maxMv),
            $"{x.Sum / 1_000_000.0:0.0}tr")).ToList();

        // Xếp hạng nhân viên / kênh bán
        var byCashier = valid
            .GroupBy(t => string.IsNullOrWhiteSpace(t.Cashier) ? "Đặt Online" : t.Cashier)
            .Select(g => new { Name = g.Key, Sum = g.Sum(t => t.TotalAmount), Orders = g.Count() })
            .OrderByDescending(x => x.Sum)
            .ToList();
        long maxStaff = Math.Max(1, byCashier.Select(x => x.Sum).DefaultIfEmpty(1).Max());
        Ranking.ItemsSource = byCashier.Select(x => new RankItem(
            $"{x.Name} ({x.Orders} đơn)",
            Navigator.Money(x.Sum),
            (double)x.Sum / maxStaff)).ToList();
    }

    private void ExportCsv()
    {
        try
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "reports");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, $"DoanhThu_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            var sb = new StringBuilder();
            sb.AppendLine("MaVe,Phim,Phong,NgayChieu,GioChieu,Ghe,SoNguoi,TienVe,PhuThuLe,BapNuoc,GiamGia,TongCong,Kenh,ThanhToan,TrangThai");
            foreach (var t in _filtered)
            {
                sb.AppendLine(string.Join(",",
                    t.Code,
                    $"\"{t.Movie.Replace("\"", "\"\"")}\"",
                    $"\"{t.Room}\"",
                    t.ShowDate.ToString("dd/MM/yyyy"),
                    $"\"{t.Show}\"",
                    $"\"{t.Seats}\"",
                    t.SeatCount,
                    t.TicketAmount,
                    t.HolidaySurcharge,
                    t.FoodAmount,
                    t.DiscountAmount,
                    t.TotalAmount,
                    t.Channel,
                    t.PaymentMethod,
                    t.Status));
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
            ExportNote.Text = $"Đã xuất báo cáo: {path}";
            ExportNote.IsVisible = true;
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ExportNote.Text = $"Lỗi xuất CSV: {ex.Message}";
            ExportNote.IsVisible = true;
        }
    }
}
