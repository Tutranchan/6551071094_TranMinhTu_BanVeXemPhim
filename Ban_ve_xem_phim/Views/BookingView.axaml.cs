using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Ban_ve_xem_phim.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;
using Ban_ve_xem_phim.Services;

namespace Ban_ve_xem_phim.Views;

public partial class BookingView : UserControl
{
    private readonly Movie _movie;
    private DateTime _date = DateTime.Today;
    private Holiday? _holiday;
    private List<Showtime> _dayShows = new();
    private Dictionary<int, string> _roomNames = new();
    private Showtime? _showtime;
    private double _discountRate;
    private bool _flat60;
    private TimeSpan _hold = TimeSpan.FromMinutes(10);
    private Ticket? _lastTicket;

    public BookingView() : this(LoadFirstMovie()) { }

    private static Movie LoadFirstMovie()
    {
        using var db = new CineTixDbContext();
        return db.Movies.FirstOrDefault() ?? MockData.Movies[0];
    }

    public BookingView(Movie movie, int? showtimeId = null)
    {
        InitializeComponent();
        _movie = movie;
        MovieName.Text = movie.Title;
        SumTitle.Text = movie.Title;
        SumMeta.Text = $"{movie.Age}  -  {movie.Duration} phút";
        SumPoster.Source = movie.PosterImage;

        using (var db = new CineTixDbContext())
        {
            _roomNames = db.Rooms.ToDictionary(r => r.Id, r => r.FullName);
            if (showtimeId.HasValue)
            {
                var target = db.Showtimes.Find(showtimeId.Value);
                if (target != null) _date = target.Date.Date;
            }
        }

        LegendHost.Content = SeatMap.Legend();
        Seats.TipFormatter = FormatSeatTip;
        Seats.Changed += Recalc;

        var days = new[] { D0, D1, D2 };
        var dates = new[] { DateTime.Today, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2) };
        for (int i = 0; i < days.Length; i++)
        {
            var hol = PricingService.FindHoliday(dates[i]);
            var lbl = i == 0 ? "Hôm nay" : dates[i].ToString("dd/MM");
            days[i].Content = hol != null ? $"{lbl} ★" : lbl;
            if (dates[i] == _date.Date) Navigator.Activate(days[i], days);
            int idx = i;
            days[i].Click += (_, _) =>
            {
                _date = dates[idx];
                Navigator.Activate(days[idx], days);
                LoadShowtimes();
            };
        }

        ShowList.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var slot = Navigator.DataOf<ShowSlot>(e);
            if (slot == null) return;
            var st = _dayShows.FirstOrDefault(s => s.Id == slot.Id);
            if (st != null) SelectShowtime(st);
        });

        BtnApply.Click += (_, _) => ApplyPromo();
        BtnBack.Click += (_, _) => Navigator.ShowGuest();
        BtnChange.Click += (_, _) => Navigator.ShowGuest();
        BtnPrintTicket.Click += (_, _) => { if (_lastTicket != null) TicketPrintWindow.ShowFor(this, _lastTicket); };
        BtnContinue.Click += (_, _) => Book();

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) =>
        {
            _hold -= TimeSpan.FromSeconds(1);
            if (_hold <= TimeSpan.Zero) { timer.Stop(); Seats.ClearSelection(); _hold = TimeSpan.FromMinutes(10); timer.Start(); }
            UpdateHold();
        };
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => timer.Stop();

        LoadShowtimes(showtimeId);
    }

    private string FormatSeatTip(Seat s)
    {
        if (s.Type == SeatType.Sold) return $"{s.Label} - Đã bán (khóa)";
        if (s.Type == SeatType.Maintenance) return $"{s.Label} - Bảo trì";
        if (s.Type == SeatType.Aisle) return "Lối đi";
        if (_showtime == null) return s.Label;
        return $"{s.Label} • {PricingService.TypeName(s.Type)} • {Navigator.Money(PricingService.SeatPrice(_showtime, s.Type, _holiday))}";
    }

    private void LoadShowtimes(int? preferredId = null)
    {
        using var db = new CineTixDbContext();
        _holiday = db.Holidays.FirstOrDefault(h => h.Date == _date.Date);
        _dayShows = db.Showtimes
            .Where(s => s.MovieId == _movie.Id && s.Date == _date.Date && s.IsOpen)
            .OrderBy(s => s.StartMinutes)
            .ToList();

        HolidayBanner.IsVisible = _holiday != null;
        if (_holiday != null)
            HolidayText.Text = $"Ngày lễ {_holiday.Name} ({_holiday.DateText}): phụ thu +{_holiday.SurchargePercent}% giá vé";

        var slots = _dayShows.Select(s => new ShowSlot(
            s.StartText,
            _roomNames.TryGetValue(s.RoomId, out var rn) ? rn : $"Phòng {s.RoomId}",
            s.Format,
            s.Id)).ToList();

        ShowList.ItemsSource = slots;
        NoShowMsg.IsVisible = slots.Count == 0;

        var pick = (preferredId.HasValue ? _dayShows.FirstOrDefault(s => s.Id == preferredId.Value) : null)
                   ?? _dayShows.FirstOrDefault();
        if (pick != null) SelectShowtime(pick);
        else
        {
            _showtime = null;
            ShowMeta.Text = "Chưa có suất chiếu cho ngày này.";
            SumRoom.Text = "-";
            SumTime.Text = "-";
            Seats.Load(new List<List<Seat>>());
            Recalc();
        }
    }

    private void SelectShowtime(Showtime st)
    {
        _showtime = st;
        var roomName = _roomNames.TryGetValue(st.RoomId, out var rn) ? rn : $"Phòng {st.RoomId}";
        ShowMeta.Text = $"CineTix Quận 1  -  {roomName}  -  {st.Date:dd/MM/yyyy} {st.StartText}  -  {st.Format}";
        SumRoom.Text = roomName;
        SumTime.Text = $"{st.StartText}, {st.Date:dd/MM/yyyy}";
        Seats.Load(SeatService.LoadForShowtime(st));
        DoneMsg.IsVisible = false;
        BtnPrintTicket.IsVisible = false;
        Recalc();
    }

    private void UpdateHold() => HoldText.Text = $"Giữ ghế còn {_hold:mm\\:ss}";

    private void ApplyPromo()
    {
        var code = (PromoBox.Text ?? "").Trim().ToUpperInvariant();
        _discountRate = 0; _flat60 = false;
        PromoMsg.IsVisible = false;
        if (code.Length > 0)
        {
            using var db = new CineTixDbContext();
            var promo = db.Promos.FirstOrDefault(p => p.Code.ToUpper() == code && p.Status == "Đang chạy");
            if (code == "WED60" && promo != null) _flat60 = true;
            else if (code == "HSSV" && promo != null) _discountRate = 0.15;
            else if (promo != null) _discountRate = 0.10;
            else { PromoMsg.Text = "Mã giảm giá không hợp lệ hoặc đã hết hạn."; PromoMsg.IsVisible = true; }
        }
        Recalc();
    }

    private (PriceQuote quote, long discount, long total) Calc()
    {
        var sel = Seats.SelectedSeats.ToList();
        var quote = _showtime != null
            ? PricingService.Quote(_showtime, sel, _holiday)
            : new PriceQuote { Holiday = _holiday };
        long discount = _flat60
            ? Math.Min(quote.TicketAmount, quote.People * 30_000L)
            : (long)(quote.TicketAmount * _discountRate);
        long total = Math.Max(0, quote.TicketAmount - discount);
        return (quote, discount, total);
    }

    private void Recalc()
    {
        var sel = Seats.SelectedSeats.ToList();
        var (q, discount, total) = Calc();

        ChosenList.ItemsSource = sel.Select(s => s.Label).ToList();
        NoSeat.IsVisible = sel.Count == 0;

        LineNormal.Text = $"Ghế thường x {q.NormalCount}";
        ValNormal.Text = Navigator.Money(q.NormalAmount);
        LineVip.Text = $"Ghế VIP x {q.VipCount}";
        ValVip.Text = Navigator.Money(q.VipAmount);
        LineCouple.Text = $"Ghế đôi x {q.CoupleCount}";
        ValCouple.Text = Navigator.Money(q.CoupleAmount);

        HolidayRow.IsVisible = q.HolidaySurcharge > 0;
        if (q.HolidaySurcharge > 0 && _holiday != null)
        {
            LineHoliday.Text = $"Phụ thu {_holiday.Name} (+{_holiday.SurchargePercent}%)";
            ValHoliday.Text = "+" + Navigator.Money(q.HolidaySurcharge);
        }

        ValDiscount.Text = "-" + Navigator.Money(discount);
        ValTotal.Text = Navigator.Money(total);
        BtnContinue.IsEnabled = _showtime != null && sel.Count > 0;
        UpdateHold();
    }

    private void Book()
    {
        if (_showtime == null) return;
        var sel = Seats.SelectedSeats.ToList();
        if (sel.Count == 0) return;

        var (_, discount, _) = Calc();
        var res = TicketService.Sell(new SellRequest
        {
            Showtime = _showtime,
            Seats = sel,
            DiscountAmount = discount,
            Customer = Navigator.CurrentCustomer?.Name ?? "Khách Online",
            Phone = Navigator.CurrentCustomer?.Phone ?? "-",
            Channel = "Online",
            PaymentMethod = "Online",
        });

        // Tải lại sơ đồ ghế để khóa ngay các ghế vừa đặt
        Seats.Load(SeatService.LoadForShowtime(_showtime));
        Recalc();

        DoneMsg.IsVisible = true;
        if (!res.Ok || res.Ticket == null)
        {
            DoneMsg.Foreground = new SolidColorBrush(Color.Parse("#F87171"));
            DoneMsg.Text = res.Message;
            return;
        }

        _lastTicket = res.Ticket;
        DoneMsg.Foreground = new SolidColorBrush(Color.Parse("#34D399"));
        DoneMsg.Text = $"Đặt vé thành công! Mã vé {res.Ticket.Code} ({res.Ticket.Seats}). Ghế đã được khóa.";
        BtnPrintTicket.IsVisible = true;
        TicketPrintWindow.ShowFor(this, res.Ticket);
    }
}
