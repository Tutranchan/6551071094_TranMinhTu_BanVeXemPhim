using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class PosView : UserControl
{
    private const long Price = 90_000, VipExtra = 20_000, Combo = 79_000, Water = 15_000;
    private int _combo = 1, _water;
    private double _rate;
    private string _pay = "Tiền mặt";
    private Movie _movie;
    private string _show = "P02 - 19:30";
    private Customer? _matchedCustomer;

    public PosView()
    {
        InitializeComponent();
        LegendHost.Content = SeatMap.Legend(true, false);
        Seats.Load(SeatLayoutFactory.Create(soldSeed: 11));
        Seats.Changed += Recalc;

        List<Movie> movies;
        using (var db = new CineTixDbContext())
        {
            movies = db.Movies.Where(m => m.Status == "Đang chiếu").ToList();
        }
        if (movies.Count == 0) movies = MockData.Movies.Where(m => m.Status == "Đang chiếu").ToList();
        _movie = movies[0];

        MovieList.ItemsSource = movies;
        MovieList.SelectedIndex = 0;
        MovieList.SelectionChanged += (_, _) =>
        {
            if (MovieList.SelectedItem is Movie m) { _movie = m; Seats.ClearSelection(); Recalc(); }
        };
        MovieSearch.TextChanged += (_, _) =>
        {
            var q = (MovieSearch.Text ?? "").Trim().ToLowerInvariant();
            MovieList.ItemsSource = movies.Where(m => m.Title.ToLowerInvariant().Contains(q)).ToList();
        };

        ShowList.ItemsSource = new[] { new ShowSlot("14:00", "P01"), new ShowSlot("16:30", "P02"), new ShowSlot("19:30", "P02 - 42 ghế"), new ShowSlot("22:00", "P04") };
        ShowList.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var s = Navigator.DataOf<ShowSlot>(e);
            if (s == null) return;
            _show = $"{s.Room.Split(' ')[0]} - {s.Time}";
            Seats.Load(SeatLayoutFactory.Create(soldSeed: s.Time.GetHashCode() & 0xff));
            Recalc();
        });
        var days = new[] { D0, D1, D2 };
        foreach (var d in days) d.Click += (_, _) => Navigator.Activate(d, days);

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
        Recalc();
    }

    private (long ticket, long food, long disc, long total, int count) Calc()
    {
        var sel = Seats.SelectedSeats.ToList();
        int count = sel.Sum(s => s.IsCouple ? 2 : 1);
        long ticket = count * Price + sel.Count(s => s.Type == SeatType.Vip) * VipExtra;
        long food = _combo * Combo + _water * Water;
        long disc = (long)(ticket * _rate);
        return (ticket, food, disc, ticket + food - disc, count);
    }

    private void Recalc()
    {
        SuccessBox.IsVisible = false;
        var (ticket, food, disc, total, count) = Calc();
        var labels = string.Join(", ", Seats.SelectedSeats.Select(s => s.Label));
        RoomInfo.Text = $"Phòng {_show}";
        ChosenText.Text = count == 0 ? "Chưa chọn ghế" : $"Đã chọn: {labels}";
        InvMovie.Text = _movie.Title;
        InvMeta.Text = $"{_show}{(count > 0 ? " - " + labels : "")}";
        Q1.Text = _combo.ToString(); Q2.Text = _water.ToString();
        LTicket.Text = $"Vé x {count}";
        VTicket.Text = Navigator.Money(ticket);
        VFood.Text = Navigator.Money(food);
        VDisc.Text = "-" + Navigator.Money(disc);
        VTotal.Text = Navigator.Money(total);
        if (_pay == "Tiền mặt")
        {
            long.TryParse((CashBox.Text ?? "").Replace(".", "").Replace(",", "").Trim(), out var cash);
            ChangeText.Text = cash >= total ? $"Tiền thừa: {Navigator.Money(cash - total)}" : $"Còn thiếu: {Navigator.Money(total - cash)}";
        }
        BtnPay.IsEnabled = count > 0;
    }

    private void Pay()
    {
        var (_, _, _, total, count) = Calc();
        if (count == 0) return;
        if (_pay == "Tiền mặt")
        {
            long.TryParse((CashBox.Text ?? "").Replace(".", "").Replace(",", "").Trim(), out var cash);
            if (cash < total) { ChangeText.Text = $"Tiền khách đưa chưa đủ (thiếu {Navigator.Money(total - cash)})."; return; }
        }
        var labels = string.Join(", ", Seats.SelectedSeats.Select(s => s.Label));

        using var db = new CineTixDbContext();
        var code = "V" + (db.Tickets.Count() + 235).ToString("0000");
        var showParts = _show.Split(" - ");
        var showFmt = showParts.Length == 2 ? $"{showParts[1]} - {showParts[0]}" : _show;

        db.Tickets.Add(new Ticket
        {
            Code = code,
            Movie = _movie.Title,
            Show = showFmt,
            Seats = labels,
            Customer = _matchedCustomer?.Name ?? "Khách lẻ",
            Phone = _matchedCustomer?.Phone ?? "-",
            Price = Navigator.Money(total),
            Channel = "Quầy",
            PaymentMethod = _pay,
            Status = "Đã thanh toán",
        });
        db.ActivityLogs.Add(new ActivityLog { Text = $"Thu ngân bán vé {code} ({labels}) - {_movie.Title}", When = "Vừa xong" });
        db.SaveChanges();

        Seats.ClearSelection();
        SuccessBox.IsVisible = true;
        SuccessText.Text = $"Vé {code} ({labels}) - {Navigator.Money(total)} - {_pay}. Đã lưu vào CSDL & đang in vé...";
    }

    private void Reset()
    {
        _combo = 1; _water = 0; _rate = 0; _matchedCustomer = null;
        PromoBox.Text = ""; CustomerBox.Text = "";
        Seats.ClearSelection();
        Recalc();
    }
}
