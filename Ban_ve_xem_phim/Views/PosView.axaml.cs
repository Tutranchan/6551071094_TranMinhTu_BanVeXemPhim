using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;
using Ban_ve_xem_phim.Services;

namespace Ban_ve_xem_phim.Views;

public partial class PosView : UserControl
{
    private const long Combo = 79_000, Water = 15_000;
    private int _combo = 1, _water;
    private double _rate;
    private string _pay = "Tiền mặt";
    private Movie _movie = null!;
    private DateTime _date = DateTime.Today;
    private Holiday? _holiday;
    private List<Showtime> _dayShows = new();
    private Dictionary<int, string> _roomNames = new();
    private Showtime? _showtime;
    private Customer? _matchedCustomer;
    private Ticket? _lastTicket;

    public PosView()
    {
        InitializeComponent();
        LegendHost.Content = SeatMap.Legend(true, false);
        Seats.TipFormatter = FormatSeatTip;
        Seats.Changed += Recalc;

        List<Movie> movies;
        using (var db = new CineTixDbContext())
        {
            movies = db.Movies.Where(m => m.Status == "Đang chiếu").ToList();
            _roomNames = db.Rooms.ToDictionary(r => r.Id, r => r.Name);
        }
        if (movies.Count == 0) movies = MockData.Movies.Where(m => m.Status == "Đang chiếu").ToList();
        _movie = movies[0];

        MovieList.ItemsSource = movies;
        MovieList.SelectedIndex = 0;
        MovieList.SelectionChanged += (_, _) =>
        {
            if (MovieList.SelectedItem is Movie m) { _movie = m; LoadShowtimes(); }
        };
        MovieSearch.TextChanged += (_, _) =>
        {
            var q = (MovieSearch.Text ?? "").Trim().ToLowerInvariant();
            MovieList.ItemsSource = movies.Where(m => m.Title.ToLowerInvariant().Contains(q)).ToList();
        };

        var days = new[] { D0, D1, D2 };
        var dates = new[] { DateTime.Today, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2) };
        for (int i = 0; i < days.Length; i++)
        {
            var hol = PricingService.FindHoliday(dates[i]);
            var lbl = i == 0 ? "Hôm nay" : dates[i].ToString("dd/MM");
            days[i].Content = hol != null ? $"{lbl} ★" : lbl;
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

        var pays = new[] { PayCash, PayCard, PayQr };
        void SetPay(Button b, string name) { _pay = name; Navigator.Activate(b, pays); CashPanel.IsVisible = name == "Tiền mặt"; Recalc(); }
        PayCash.Click += (_, _) => SetPay(PayCash, "Tiền mặt");
        PayCard.Click += (_, _) => SetPay(PayCard, "Thẻ");
        PayQr.Click += (_, _) => SetPay(PayQr, "QR");

        M1.Click += (_, _) => { _combo = Math.Max(0, _combo - 1); Recalc(); };
        P1.Click += (_, _) => { _combo++; Recalc(); };
        M2.Click += (_, _) => { _water = Math.Max(0, _water - 1); Recalc(); };
        P2.Click += (_, _) => { _water++; Recalc(); };
        CashBox.TextChanged += (_, _) => Recalc();
        BtnClearSeats.Click += (_, _) => Seats.ClearSelection();
        BtnCancel.Click += (_, _) => Reset();
        BtnCloseShift.Click += (_, _) => Navigator.ShowLogin();
        BtnReprintLast.Click += (_, _) => { if (_lastTicket != null) TicketPrintWindow.ShowFor(this, _lastTicket); };
        BtnApply.Click += (_, _) =>
        {
            var code = (PromoBox.Text ?? "").Trim().ToUpperInvariant();
            using var db = new CineTixDbContext();
            var promo = db.Promos.FirstOrDefault(p => p.Code.ToUpper() == code && p.Status == "Đang chạy");
            _rate = promo == null ? 0 : (code == "HSSV" ? 0.15 : 0.10);
            PromoMsg.Text = "Mã giảm giá không hợp lệ.";
            PromoMsg.IsVisible = _rate == 0 && code.Length > 0;
            Recalc();
        };
        CustomerBox.TextChanged += (_, _) =>
        {
            var phone = (CustomerBox.Text ?? "").Replace(" ", "");
            if (phone.Length < 4) { _matchedCustomer = null; CustomerInfo.Text = ""; return; }
            using var db = new CineTixDbContext();
            _matchedCustomer = db.Customers.ToList().FirstOrDefault(x => x.Phone.Replace(" ", "").Contains(phone));
            CustomerInfo.Text = _matchedCustomer == null ? "" : $"{_matchedCustomer.Name} - Thành viên {_matchedCustomer.Tier} - {_matchedCustomer.Points} điểm";
        };
        BtnPay.Click += (_, _) => Pay();

        LoadShowtimes();
    }

    private string FormatSeatTip(Seat s)
    {
        if (s.Type == SeatType.Sold) return $"{s.Label} - Đã bán (khóa)";
        if (s.Type == SeatType.Maintenance) return $"{s.Label} - Đang bảo trì";
        if (s.Type == SeatType.Aisle) return "Lối đi";
        if (_showtime == null) return s.Label;
        long p = PricingService.SeatPrice(_showtime, s.Type, _holiday);
        return $"{s.Label} • {PricingService.TypeName(s.Type)} • {Navigator.Money(p)}";
    }

    private void LoadShowtimes()
    {
        using var db = new CineTixDbContext();
        _holiday = db.Holidays.FirstOrDefault(h => h.Date == _date.Date);
        _dayShows = db.Showtimes
            .Where(s => s.MovieId == _movie.Id && s.Date == _date.Date && s.IsOpen)
            .OrderBy(s => s.StartMinutes)
            .ToList();

        HolidayBanner.IsVisible = _holiday != null;
        if (_holiday != null)
            HolidayText.Text = $"Áp dụng giá ngày lễ: {_holiday.Name} ({_holiday.DateText}) • Phụ thu +{_holiday.SurchargePercent}% giá vé";

        var slots = _dayShows.Select(s => new ShowSlot(
            s.StartText,
            _roomNames.TryGetValue(s.RoomId, out var rn) ? rn : $"Phòng {s.RoomId}",
            s.Format,
            s.Id)).ToList();

        ShowList.ItemsSource = slots;
        NoShowText.IsVisible = slots.Count == 0;

        if (_dayShows.Count > 0) SelectShowtime(_dayShows[0]);
        else
        {
            _showtime = null;
            RoomInfo.Text = "Chưa có suất chiếu";
            Seats.Load(new List<List<Seat>>());
            Recalc();
        }
    }

    private void SelectShowtime(Showtime st)
    {
        _showtime = st;
        var roomName = _roomNames.TryGetValue(st.RoomId, out var rn) ? rn : $"Phòng {st.RoomId}";
        RoomInfo.Text = $"{roomName} ({st.Format}) • Thường {Navigator.Money(st.NormalPrice)} | VIP {Navigator.Money(st.VipPrice)} | Đôi {Navigator.Money(st.CouplePrice)}";
        Seats.Load(SeatService.LoadForShowtime(st));
        Recalc();
    }

    private (PriceQuote quote, long food, long disc, long total) Calc()
    {
        var sel = Seats.SelectedSeats.ToList();
        var quote = _showtime != null
            ? PricingService.Quote(_showtime, sel, _holiday)
            : new PriceQuote { Holiday = _holiday };
        long food = _combo * Combo + _water * Water;
        long disc = (long)(quote.TicketAmount * _rate);
        long total = Math.Max(0, quote.TicketAmount + food - disc);
        return (quote, food, disc, total);
    }

    private void Recalc()
    {
        SuccessBox.IsVisible = false;
        var (q, food, disc, total) = Calc();
        var sel = Seats.SelectedSeats.ToList();
        var labels = string.Join(", ", sel.Select(s => s.Label));

        ChosenText.Text = q.People == 0 ? "Chưa chọn ghế" : $"Đã chọn ({q.People} người): {labels}";
        InvMovie.Text = _movie.Title;
        var roomName = _showtime != null && _roomNames.TryGetValue(_showtime.RoomId, out var rn) ? rn : "";
        InvMeta.Text = _showtime == null
            ? "Chưa chọn suất"
            : $"{_showtime.StartText} • {roomName} • {_showtime.Date:dd/MM}{(sel.Count > 0 ? " - " + labels : "")}";

        Q1.Text = _combo.ToString(); Q2.Text = _water.ToString();
        LTicket.Text = $"Tiền vé ({q.People} người)";
        VTicket.Text = Navigator.Money(q.BaseAmount);

        HolidayFeeRow.IsVisible = q.HolidaySurcharge > 0;
        if (q.HolidaySurcharge > 0 && _holiday != null)
        {
            LHoliday.Text = $"Phụ thu {_holiday.Name} (+{_holiday.SurchargePercent}%)";
            VHoliday.Text = "+" + Navigator.Money(q.HolidaySurcharge);
        }

        VFood.Text = Navigator.Money(food);
        VDisc.Text = "-" + Navigator.Money(disc);
        VTotal.Text = Navigator.Money(total);

        if (_pay == "Tiền mặt")
        {
            long.TryParse((CashBox.Text ?? "").Replace(".", "").Replace(",", "").Trim(), out var cash);
            ChangeText.Text = cash >= total ? $"Tiền thừa: {Navigator.Money(cash - total)}" : $"Còn thiếu: {Navigator.Money(total - cash)}";
        }
        BtnPay.IsEnabled = _showtime != null && sel.Count > 0;
    }

    private void Pay()
    {
        if (_showtime == null) return;
        var (q, food, disc, total) = Calc();
        var sel = Seats.SelectedSeats.ToList();
        if (sel.Count == 0) return;

        if (_pay == "Tiền mặt")
        {
            long.TryParse((CashBox.Text ?? "").Replace(".", "").Replace(",", "").Trim(), out var cash);
            if (cash < total) { ChangeText.Text = $"Tiền khách đưa chưa đủ (thiếu {Navigator.Money(total - cash)})."; return; }
        }

        var res = TicketService.Sell(new SellRequest
        {
            Showtime = _showtime,
            Seats = sel,
            FoodAmount = food,
            DiscountAmount = disc,
            Customer = _matchedCustomer?.Name ?? "Khách lẻ",
            Phone = _matchedCustomer?.Phone ?? "-",
            Channel = "Quầy",
            PaymentMethod = _pay,
            Cashier = Navigator.CurrentStaff?.Name ?? "Thu ngân",
        });

        // Tải lại sơ đồ ghế để ghế vừa bán bị KHÓA ngay lập tức
        Seats.Load(SeatService.LoadForShowtime(_showtime));
        Recalc();

        SuccessBox.IsVisible = true;
        if (!res.Ok || res.Ticket == null)
        {
            SuccessTitle.Text = "Không thể bán vé";
            SuccessTitle.Foreground = new SolidColorBrush(Color.Parse("#F87171"));
            SuccessBox.Background = new SolidColorBrush(Color.Parse("#3A1B22"));
            SuccessText.Text = res.Message;
            BtnReprintLast.IsVisible = false;
            return;
        }

        _lastTicket = res.Ticket;
        SuccessTitle.Text = "Thanh toán thành công";
        SuccessTitle.Foreground = new SolidColorBrush(Color.Parse("#34D399"));
        SuccessBox.Background = new SolidColorBrush(Color.Parse("#0F2E27"));
        SuccessText.Text = res.Message;
        BtnReprintLast.IsVisible = true;

        TicketPrintWindow.ShowFor(this, res.Ticket);
    }

    private void Reset()
    {
        _combo = 1; _water = 0; _rate = 0; _matchedCustomer = null;
        PromoBox.Text = ""; CustomerBox.Text = "";
        Seats.ClearSelection();
        Recalc();
    }
}
