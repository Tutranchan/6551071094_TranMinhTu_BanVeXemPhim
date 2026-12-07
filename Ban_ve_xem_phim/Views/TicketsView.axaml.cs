using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class TicketsView : UserControl
{
    private const string AllText = "Tất cả";
    private List<Ticket> _all = new();
    private Ticket? _current;

    public TicketsView()
    {
        InitializeComponent();
        LoadFromDb();
        FStatus.ItemsSource = new[] { AllText, "Đã thanh toán", "Chờ thanh toán", "Đã hủy", "Đã sử dụng" }; FStatus.SelectedIndex = 0;
        FDate.ItemsSource = new[] { "Hôm nay", "Hôm qua", "7 ngày qua" }; FDate.SelectedIndex = 0;
        FChannel.ItemsSource = new[] { AllText, "Quầy", "Online" }; FChannel.SelectedIndex = 0;
        FMovie.ItemsSource = new[] { AllText }.Concat(_all.Select(t => t.Movie).Distinct()).ToList(); FMovie.SelectedIndex = 0;

        Search.TextChanged += (_, _) => Refresh();
        FStatus.SelectionChanged += (_, _) => Refresh();
        FChannel.SelectionChanged += (_, _) => Refresh();
        FMovie.SelectionChanged += (_, _) => Refresh();
        Rows.SelectionChanged += (_, _) => { if (Rows.SelectedItem is Ticket t) ShowDetail(t); };

        BtnReprint.Click += (_, _) => { DMsg.Text = $"Đã gửi lệnh in lại vé {_current?.Code}."; DMsg.IsVisible = true; };
        BtnRefund.Click += (_, _) => { if (_current != null) { ModalTitle.Text = $"Hủy vé {_current.Code}?"; Overlay.IsVisible = true; } };
        ModalBack.Click += (_, _) => Overlay.IsVisible = false;
        ModalOk.Click += (_, _) =>
        {
            Overlay.IsVisible = false;
            if (_current == null) return;
            var code = _current.Code;
            using (var db = new CineTixDbContext())
            {
                var entity = db.Tickets.Find(_current.Id);
                if (entity != null)
                {
                    entity.Status = "Đã hủy";
                    db.ActivityLogs.Add(new ActivityLog { Text = $"Hoàn/Hủy vé {entity.Code}", When = "Vừa xong" });
                    db.SaveChanges();
                }
            }
            LoadFromDb();
            Refresh();
            var updated = _all.FirstOrDefault(t => t.Code == code);
            if (updated != null) { Rows.SelectedItem = updated; ShowDetail(updated); }
        };
        Refresh();
        if (_all.Count > 0) Rows.SelectedIndex = 0;
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _all = db.Tickets.OrderByDescending(t => t.Id).ToList();
    }

    private void Refresh()
    {
        var q = (Search.Text ?? "").Trim().ToLowerInvariant();
        var st = FStatus.SelectedItem as string; var ch = FChannel.SelectedItem as string; var mv = FMovie.SelectedItem as string;
        var rows = _all.Where(t => (q.Length == 0 || (t.Code + t.Movie + t.Customer + t.Phone).ToLowerInvariant().Contains(q))
            && (st is null or AllText || t.Status == st)
            && (ch is null or AllText || t.Channel == ch)
            && (mv is null or AllText || t.Movie == mv)).ToList();
        Rows.ItemsSource = rows;
        PageInfo.Text = $"Hiển thị 1-{rows.Count} trong {_all.Count}";
    }

    private void ShowDetail(Ticket t)
    {
        _current = t;
        DMsg.IsVisible = false;
        DTitle.Text = $"Chi tiết vé {t.Code}";
        DStatus.Text = t.Status; DStatus.Foreground = new SolidColorBrush(Color.Parse(t.Fg));
        DBadge.Background = new SolidColorBrush(Color.Parse(t.Bg));
        DMovie.Text = t.Movie;
        DShow.Text = $"{t.Show.Replace(" - ", " - 07/12/2026 - ")}";
        DSeats.Text = $"Ghế: {t.Seats}";
        DQty.Text = $"Vé người lớn x {t.Seats.Split(',').Length}";
        DCustomer.Text = t.Customer;
        DChannel.Text = t.Channel == "Quầy" ? "Quầy - NV Lan" : "Online";
        DTotal.Text = t.Price;
        BtnRefund.IsEnabled = t.Status is "Đã thanh toán" or "Chờ thanh toán";
    }
}
