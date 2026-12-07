using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Ban_ve_xem_phim.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class BookingView : UserControl
{
    private const long Price = 90_000, VipExtra = 20_000;
    private double _discountRate;
    private bool _flat60;
    private TimeSpan _hold = TimeSpan.FromMinutes(10);

    public BookingView() : this(LoadFirstMovie()) { }

    private static Movie LoadFirstMovie()
    {
        using var db = new CineTixDbContext();
        return db.Movies.FirstOrDefault() ?? MockData.Movies[0];
    }

    public BookingView(Movie movie)
    {
        InitializeComponent();
        MovieName.Text = movie.Title;
        SumTitle.Text = movie.Title;
        SumMeta.Text = $"{movie.Age}  -  {movie.Duration} phút";
        SumPoster.Source = movie.PosterImage;
        LegendHost.Content = SeatMap.Legend();
        Seats.Load(SeatLayoutFactory.Create());
        Seats.Changed += Recalc;
        BtnApply.Click += (_, _) => ApplyPromo();
        BtnBack.Click += (_, _) => Navigator.ShowGuest();
        BtnChange.Click += (_, _) => Navigator.ShowGuest();
        BtnContinue.Click += (_, _) =>
        {
            var sel = Seats.SelectedSeats.ToList();
            if (sel.Count == 0) return;
            var labels = string.Join(", ", sel.Select(s => s.Label));
            using var db = new CineTixDbContext();
            var code = "V" + (db.Tickets.Count() + 235).ToString("0000");
            db.Tickets.Add(new Ticket
            {
                Code = code,
                Movie = movie.Title,
                Show = "19:30 - P02",
                Seats = labels,
                Customer = "Khách Online",
                Phone = "-",
                Price = ValTotal.Text ?? "0đ",
                Channel = "Online",
                Status = "Chờ thanh toán",
                PaymentMethod = "Online",
            });
            db.ActivityLogs.Add(new ActivityLog { Text = $"Đặt giữ ghế {code} ({labels}) - {movie.Title}", When = "Vừa xong" });
            db.SaveChanges();
            DoneMsg.Text = $"Đã tạo đơn giữ ghế {code} ({labels}) trong CSDL. Bước tiếp theo: chọn bắp nước và thanh toán.";
            DoneMsg.IsVisible = true;
        };

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) =>
        {
            _hold -= TimeSpan.FromSeconds(1);
            if (_hold <= TimeSpan.Zero) { timer.Stop(); Seats.ClearSelection(); _hold = TimeSpan.FromMinutes(10); timer.Start(); }
            UpdateHold();
        };
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => timer.Stop();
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

    private void Recalc()
    {
        var sel = Seats.SelectedSeats.ToList();
        int tickets = sel.Sum(s => s.IsCouple ? 2 : 1);
        int vip = sel.Count(s => s.Type == SeatType.Vip);
        long adult = tickets * Price, vipFee = vip * VipExtra;
        long discount = _flat60 ? tickets * 30_000 : (long)((adult + vipFee) * _discountRate);
        long total = Math.Max(0, adult + vipFee - discount);

        ChosenList.ItemsSource = sel.Select(s => s.Label).ToList();
        NoSeat.IsVisible = sel.Count == 0;
        LineAdult.Text = $"Vé người lớn x {tickets}";
        ValAdult.Text = Navigator.Money(adult);
        LineVip.Text = $"Phụ thu ghế VIP x {vip}";
        ValVip.Text = Navigator.Money(vipFee);
        ValDiscount.Text = "-" + Navigator.Money(discount);
        ValTotal.Text = Navigator.Money(total);
        BtnContinue.IsEnabled = sel.Count > 0;
        UpdateHold();
    }
}
