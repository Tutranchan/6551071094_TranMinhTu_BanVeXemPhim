using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;
using Ban_ve_xem_phim.Services;

namespace Ban_ve_xem_phim.Views;

public partial class ShowtimesView : UserControl
{
    private const int StartHour = 8, Hours = 16, HourW = 68, RowH = 64, LabelW = 130, HeadH = 34;
    private static readonly string[] Palette = { "#0EA5E9", "#8B5CF6", "#10B981", "#F59E0B", "#EC4899", "#14B8A6", "#6366F1" };
    private List<Room> _rooms = new();
    private List<Movie> _movies = new();
    private List<Showtime> _slots = new();
    private Dictionary<int, int> _soldByShowtime = new();
    private DateTime _selectedDate = DateTime.Today;
    private readonly Button[] _dayButtons;
    private readonly DateTime[] _dayDates;

    public ShowtimesView()
    {
        InitializeComponent();
        LoadFromDb();

        FMovie.ItemsSource = _movies.Where(m => m.Status != "Ngừng chiếu").ToList();
        FRoom.ItemsSource = _rooms.Select(r => r.FullName).ToList();
        if (_rooms.Count > 1) FRoom.SelectedIndex = 1;
        else if (_rooms.Count > 0) FRoom.SelectedIndex = 0;
        FFormat.ItemsSource = new[] { "2D phụ đề", "2D lồng tiếng", "3D", "IMAX phụ đề" };
        FFormat.SelectedIndex = 0;

        _dayButtons = new[] { Day0, Day1, Day2, Day3, Day4 };
        _dayDates = Enumerable.Range(0, 5).Select(i => DateTime.Today.AddDays(i)).ToArray();
        RefreshDayTabs();
        for (int i = 0; i < _dayButtons.Length; i++)
        {
            int idx = i;
            _dayButtons[i].Click += (_, _) =>
            {
                _selectedDate = _dayDates[idx];
                Navigator.Activate(_dayButtons[idx], _dayButtons);
                InfoMsg.IsVisible = false;
                Draw();
            };
        }

        BtnAdd.Click += (_, _) =>
        {
            FDate.Text = _selectedDate.ToString("dd/MM/yyyy");
            ApplyRoomDefaultPrices();
            Drawer.IsVisible = true;
            UpdateEnd();
        };
        BtnClose.Click += (_, _) => Drawer.IsVisible = false;
        BtnCancel.Click += (_, _) => Drawer.IsVisible = false;
        BtnCopy.Click += (_, _) => CopyToNextDay();
        BtnSave.Click += (_, _) => Save();

        FMovie.SelectionChanged += (_, _) => UpdateEnd();
        FDate.TextChanged += (_, _) => UpdateEnd();
        FStart.TextChanged += (_, _) => UpdateEnd();
        FClean.TextChanged += (_, _) => UpdateEnd();
        FRoom.SelectionChanged += (_, _) => { ApplyRoomDefaultPrices(); UpdateEnd(); };

        // Quản lý ngày lễ
        BtnHolidays.Click += (_, _) => { LoadHolidays(); HDate.Text = _selectedDate.ToString("dd/MM/yyyy"); HolidayModal.IsVisible = true; };
        HClose.Click += (_, _) => { HolidayModal.IsVisible = false; RefreshDayTabs(); Draw(); };
        HAdd.Click += (_, _) => AddHoliday();
        HList.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var h = Navigator.DataOf<Holiday>(e);
            if (h == null) return;
            using var db = new CineTixDbContext();
            var entity = db.Holidays.Find(h.Id);
            if (entity != null) { db.Holidays.Remove(entity); db.SaveChanges(); }
            LoadHolidays();
            RefreshDayTabs();
            Draw();
        });

        Draw();
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _rooms = db.Rooms.OrderBy(r => r.Id).ToList();
        _movies = db.Movies.OrderBy(m => m.Id).ToList();
        _slots = db.Showtimes.OrderBy(s => s.StartMinutes).ToList();
        _soldByShowtime = SeatService.SoldPeople(db, _slots.Select(s => s.Id));
    }

    private void RefreshDayTabs()
    {
        using var db = new CineTixDbContext();
        var holidays = db.Holidays.ToDictionary(h => h.Date.Date, h => h);
        for (int i = 0; i < _dayButtons.Length; i++)
        {
            var d = _dayDates[i];
            var lbl = i == 0 ? $"Hôm nay {d:dd/MM}" : d.ToString("dd/MM");
            _dayButtons[i].Content = holidays.ContainsKey(d) ? $"{lbl} ★" : lbl;
        }
    }

    private void ApplyRoomDefaultPrices()
    {
        if (_rooms.Count == 0) return;
        var room = _rooms[Math.Max(0, FRoom.SelectedIndex)];
        var (n, v, c) = DbSeeder.DefaultPrices(room.Type);
        FPrice.Text = n.ToString();
        FVipPrice.Text = v.ToString();
        FCouplePrice.Text = c.ToString();
    }

    private static string Hm(int minutes) => $"{minutes / 60 % 24:00}:{minutes % 60:00}";

    private static bool TryParseTime(string? s, out int minutes)
    {
        minutes = 0;
        if (s == null) return false;
        var p = s.Trim().Split(':');
        if (p.Length != 2 || !int.TryParse(p[0], out var h) || !int.TryParse(p[1], out var m) || h is < 0 or > 23 || m is < 0 or > 59) return false;
        minutes = h * 60 + m; return true;
    }

    private static bool TryParseDate(string? s, out DateTime date)
        => DateTime.TryParseExact((s ?? "").Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    private void Draw()
    {
        var holiday = PricingService.FindHoliday(_selectedDate);
        HolidayBadge.IsVisible = holiday != null;
        if (holiday != null)
            HolidayBadgeText.Text = $"Ngày lễ: {holiday.Name} (+{holiday.SurchargePercent}% giá vé)";

        Timeline.Children.Clear();
        double w = LabelW + Hours * HourW;
        Timeline.Width = w; Timeline.Height = HeadH + _rooms.Count * RowH;
        var line = new SolidColorBrush(Color.Parse("#263050"));
        var muted = new SolidColorBrush(Color.Parse("#9AA6C0"));

        for (int h = 0; h <= Hours; h += 2)
        {
            double x = LabelW + h * HourW;
            Timeline.Children.Add(new TextBlock { Text = $"{StartHour + h:00}:00", FontSize = 12, Foreground = muted, [Canvas.LeftProperty] = x - 14, [Canvas.TopProperty] = 8.0 });
        }
        for (int h = 0; h <= Hours; h++)
            Timeline.Children.Add(new Border { Width = 1, Height = _rooms.Count * RowH, Background = line, Opacity = h % 2 == 0 ? 0.8 : 0.35, [Canvas.LeftProperty] = (double)(LabelW + h * HourW), [Canvas.TopProperty] = (double)HeadH });

        for (int r = 0; r < _rooms.Count; r++)
        {
            double y = HeadH + r * RowH;
            Timeline.Children.Add(new Border { Width = w, Height = 1, Background = line, [Canvas.TopProperty] = y });
            var room = _rooms[r];
            var label = new StackPanel { Margin = new Thickness(16, 12, 0, 0) };
            label.Children.Add(new TextBlock { Text = room.Name, FontWeight = FontWeight.SemiBold });
            label.Children.Add(new TextBlock { Text = $"{room.Type} • {room.Seats} ghế", FontSize = 12, Foreground = muted });
            Canvas.SetTop(label, y);
            Timeline.Children.Add(label);
        }

        var movieTitles = _movies.Select(m => m.Title).ToList();
        var roomById = _rooms.Select((r, idx) => (r, idx)).ToDictionary(x => x.r.Id, x => x);

        foreach (var s in _slots.Where(s => s.Date.Date == _selectedDate.Date))
        {
            if (!roomById.TryGetValue(s.RoomId, out var rInfo)) continue;
            int idx = Math.Max(0, movieTitles.IndexOf(s.MovieTitle));
            var color = Color.Parse(Palette[idx % Palette.Length]);
            double x = LabelW + (s.StartMinutes - StartHour * 60) / 60.0 * HourW;
            double width = Math.Max(24, (s.EndMinutes - s.StartMinutes) / 60.0 * HourW - 4);
            var block = new Border
            {
                Width = width, Height = RowH - 14, CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(color, 0.22), BorderBrush = new SolidColorBrush(color), BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4), Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
                [Canvas.LeftProperty] = x, [Canvas.TopProperty] = HeadH + rInfo.idx * RowH + 7.0,
            };
            int sold = _soldByShowtime.GetValueOrDefault(s.Id);
            var tip = new StackPanel();
            tip.Children.Add(new TextBlock { Text = s.MovieTitle, FontSize = 12, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
            tip.Children.Add(new TextBlock { Text = $"{Hm(s.StartMinutes)}-{Hm(s.EndMinutes)} ({sold}/{rInfo.r.Seats})", FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#E6EBF5"), 0.8) });
            block.Child = tip;

            long nP = PricingService.SeatPrice(s, SeatType.Normal, holiday);
            long vP = PricingService.SeatPrice(s, SeatType.Vip, holiday);
            long cP = PricingService.SeatPrice(s, SeatType.Couple, holiday);
            ToolTip.SetTip(block, $"{s.MovieTitle} ({s.Format})\n{Hm(s.StartMinutes)} - {Hm(s.EndMinutes)} • Đã bán: {sold}/{rInfo.r.Seats}\nThường: {Navigator.Money(nP)} | VIP: {Navigator.Money(vP)} | Đôi: {Navigator.Money(cP)}");
            Timeline.Children.Add(block);
        }
    }

    private int? Duration() => (FMovie.SelectedItem as Movie)?.Duration;

    private (bool ok, DateTime date, int start, int end, int clean) Parse()
    {
        bool okTime = TryParseTime(FStart.Text, out var start);
        bool okDate = TryParseDate(FDate.Text, out var date);
        int.TryParse(FClean.Text, out var clean);
        int end = start + (Duration() ?? 0);
        return (okTime && okDate, date, start, end, Math.Max(0, clean));
    }

    private void UpdateEnd()
    {
        var (ok, date, start, end, clean) = Parse();
        FEnd.Text = ok && Duration() != null ? Hm(end) + " (tự tính)" : "";
        Conflict.IsVisible = false;
        if (!ok || Duration() == null || _rooms.Count == 0) return;
        int rIdx = Math.Max(0, FRoom.SelectedIndex);
        var room = _rooms[rIdx];
        var hit = _slots.FirstOrDefault(s => s.RoomId == room.Id && s.Date.Date == date.Date && start < s.EndMinutes + clean && end + clean > s.StartMinutes);
        if (hit != null)
        {
            ConflictText.Text = $"Trùng lịch {room.Name} ngày {date:dd/MM} lúc {Hm(hit.StartMinutes)} ({hit.MovieTitle}) hoặc thiếu thời gian dọn phòng.";
            Conflict.IsVisible = true;
        }
    }

    private void Save()
    {
        bool movie = FMovie.SelectedItem is Movie;
        bool p1 = long.TryParse(FPrice.Text, out var np) && np > 0;
        bool p2 = long.TryParse(FVipPrice.Text, out var vp) && vp > 0;
        bool p3 = long.TryParse(FCouplePrice.Text, out var cp) && cp > 0;
        MovieErr.IsVisible = !movie;
        PriceErr.IsVisible = !(p1 && p2 && p3);
        UpdateEnd();
        var (ok, date, start, end, clean) = Parse();
        if (!movie || !(p1 && p2 && p3) || !ok || Conflict.IsVisible || _rooms.Count == 0) return;

        var mv = (Movie)FMovie.SelectedItem!;
        var room = _rooms[Math.Max(0, FRoom.SelectedIndex)];
        using (var db = new CineTixDbContext())
        {
            db.Showtimes.Add(new Showtime
            {
                RoomId = room.Id,
                MovieId = mv.Id,
                MovieTitle = mv.Title,
                Date = date.Date,
                StartMinutes = start,
                EndMinutes = end,
                CleanMinutes = clean,
                Format = FFormat.SelectedItem as string ?? "2D phụ đề",
                NormalPrice = np,
                VipPrice = vp,
                CouplePrice = cp,
                IsOpen = FOpen.IsChecked == true,
            });
            db.ActivityLogs.Add(new ActivityLog { Text = $"Thêm suất {mv.Title} ({Hm(start)} {date:dd/MM}) - {room.Name}", When = "Vừa xong" });
            db.SaveChanges();
        }
        Drawer.IsVisible = false;
        _selectedDate = date.Date;
        LoadFromDb();
        Draw();
    }

    private void CopyToNextDay()
    {
        var nextDay = _selectedDate.AddDays(1).Date;
        var source = _slots.Where(s => s.Date.Date == _selectedDate.Date).ToList();
        if (source.Count == 0) return;
        int added = 0;
        using (var db = new CineTixDbContext())
        {
            var existing = db.Showtimes.Where(s => s.Date == nextDay).ToList();
            foreach (var s in source)
            {
                bool clash = existing.Any(e => e.RoomId == s.RoomId && s.StartMinutes < e.EndMinutes + s.CleanMinutes && s.EndMinutes + s.CleanMinutes > e.StartMinutes);
                if (clash) continue;
                db.Showtimes.Add(new Showtime
                {
                    RoomId = s.RoomId, MovieId = s.MovieId, MovieTitle = s.MovieTitle, Date = nextDay,
                    StartMinutes = s.StartMinutes, EndMinutes = s.EndMinutes, CleanMinutes = s.CleanMinutes,
                    Format = s.Format, NormalPrice = s.NormalPrice, VipPrice = s.VipPrice, CouplePrice = s.CouplePrice, IsOpen = true,
                });
                added++;
            }
            if (added > 0)
            {
                db.ActivityLogs.Add(new ActivityLog { Text = $"Sao chép {added} suất chiếu sang {nextDay:dd/MM/yyyy}", When = "Vừa xong" });
                db.SaveChanges();
            }
        }
        LoadFromDb();
        InfoMsg.Text = $"Đã sao chép {added} suất chiếu từ {_selectedDate:dd/MM} sang {nextDay:dd/MM}.";
        InfoMsg.IsVisible = true;
    }

    private void LoadHolidays()
    {
        using var db = new CineTixDbContext();
        HList.ItemsSource = db.Holidays.OrderBy(h => h.Date).ToList();
        HErr.IsVisible = false;
    }

    private void AddHoliday()
    {
        if (!TryParseDate(HDate.Text, out var date) || string.IsNullOrWhiteSpace(HName.Text) || !int.TryParse(HPct.Text, out var pct) || pct < 1 || pct > 200)
        {
            HErr.Text = "Nhập đúng ngày (dd/MM/yyyy), tên ngày lễ và % phụ thu (1-200).";
            HErr.IsVisible = true;
            return;
        }
        using var db = new CineTixDbContext();
        var exist = db.Holidays.FirstOrDefault(h => h.Date == date.Date);
        if (exist != null)
        {
            exist.Name = HName.Text.Trim();
            exist.SurchargePercent = pct;
        }
        else
        {
            db.Holidays.Add(new Holiday { Date = date.Date, Name = HName.Text.Trim(), SurchargePercent = pct });
        }
        db.ActivityLogs.Add(new ActivityLog { Text = $"Cập nhật ngày lễ {HName.Text.Trim()} ({date:dd/MM/yyyy}, +{pct}%)", When = "Vừa xong" });
        db.SaveChanges();
        HName.Text = "";
        LoadHolidays();
        RefreshDayTabs();
        Draw();
    }
}
