using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;
using Ban_ve_xem_phim.Services;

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
        FStatus.ItemsSource = new[] { AllText, TicketStatus.Paid, TicketStatus.Pending, TicketStatus.Cancelled, TicketStatus.Used };
        FStatus.SelectedIndex = 0;
        FDate.ItemsSource = new[] { AllText, "Hôm nay", "7 ngày qua" };
        FDate.SelectedIndex = 0;
        FChannel.ItemsSource = new[] { AllText, "Quầy", "Online" };
        FChannel.SelectedIndex = 0;
        FMovie.ItemsSource = new[] { AllText }.Concat(_all.Select(t => t.Movie).Distinct()).ToList();
        FMovie.SelectedIndex = 0;

        Search.TextChanged += (_, _) => Refresh();
        FStatus.SelectionChanged += (_, _) => Refresh();
        FDate.SelectionChanged += (_, _) => Refresh();
        FChannel.SelectionChanged += (_, _) => Refresh();
        FMovie.SelectionChanged += (_, _) => Refresh();
        Rows.SelectionChanged += (_, _) => { if (Rows.SelectedItem is Ticket t) ShowDetail(t); };

        BtnReprint.Click += (_, _) =>
        {
            if (_current == null) return;
            TicketPrintWindow.ShowFor(this, _current);
            DMsg.Text = $"Đã mở bản in cho vé {_current.Code}.";
            DMsg.IsVisible = true;
        };
        BtnRefund.Click += (_, _) => { if (_current != null) { ModalTitle.Text = $"Hủy vé {_current.Code}?"; Overlay.IsVisible = true; } };
        ModalBack.Click += (_, _) => Overlay.IsVisible = false;
        ModalOk.Click += (_, _) =>
        {
            Overlay.IsVisible = false;
            if (_current == null) return;
            var code = _current.Code;
            var (_, msg) = TicketService.Cancel(_current.Id);
            LoadFromDb();
            Refresh();
            var updated = _all.FirstOrDefault(t => t.Code == code);
            if (updated != null) { Rows.SelectedItem = updated; ShowDetail(updated); }
            DMsg.Text = msg;
            DMsg.IsVisible = true;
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
        var st = FStatus.SelectedItem as string;
        var dt = FDate.SelectedItem as string;
        var ch = FChannel.SelectedItem as string;
        var mv = FMovie.SelectedItem as string;
        var today = System.DateTime.Today;

        var rows = _all.Where(t => (q.Length == 0 || (t.Code + t.Movie + t.Customer + t.Phone + t.Seats).ToLowerInvariant().Contains(q))
            && (st is null or AllText || t.Status == st)
            && (dt is null or AllText || (dt == "Hôm nay" ? t.ShowDate.Date == today : t.ShowDate.Date >= today.AddDays(-6)))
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
        DStatus.Text = t.Status;
        DStatus.Foreground = new SolidColorBrush(Color.Parse(t.Fg));
        DBadge.Background = new SolidColorBrush(Color.Parse(t.Bg));
        DMovie.Text = t.Movie;
        DShow.Text = t.ShowFull;
        DSeats.Text = $"Ghế: {(string.IsNullOrWhiteSpace(t.SeatDetail) ? t.Seats : t.SeatDetail)}";
        DQty.Text = t.HolidaySurcharge > 0
            ? $"{System.Math.Max(1, t.SeatCount)} người • Phụ thu {t.HolidayName}: +{Navigator.Money(t.HolidaySurcharge)}"
            : $"{System.Math.Max(1, t.SeatCount)} người";
        DCustomer.Text = t.Customer;
        DChannel.Text = t.Channel == "Quầy" ? (string.IsNullOrWhiteSpace(t.Cashier) ? "Quầy" : $"Quầy - {t.Cashier}") : "Online";
        DPayment.Text = t.PaymentMethod;
        DTotal.Text = t.Price;
        BtnRefund.IsEnabled = t.Status is TicketStatus.Paid or TicketStatus.Pending;
    }
}
