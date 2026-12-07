using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class ShowtimesView : UserControl
{
    private const int StartHour = 10, Hours = 14, HourW = 76, RowH = 64, LabelW = 130, HeadH = 34;
    private static readonly string[] Palette = { "#0EA5E9", "#8B5CF6", "#10B981", "#F59E0B", "#EC4899", "#14B8A6", "#6366F1" };
    private List<Room> _rooms = new();
    private List<Movie> _movies = new();
    private List<Showtime> _slots = new();

    public ShowtimesView()
    {
        InitializeComponent();
        LoadFromDb();

        FMovie.ItemsSource = _movies.Where(m => m.Status != "Ngừng chiếu").ToList();
        FRoom.ItemsSource = _rooms.Select(r => r.FullName).ToList();
        if (_rooms.Count > 1) FRoom.SelectedIndex = 1;
        else if (_rooms.Count > 0) FRoom.SelectedIndex = 0;
        FFormat.ItemsSource = new[] { "2D phụ đề", "2D lồng tiếng", "3D", "IMAX" }; FFormat.SelectedIndex = 0;

        var days = new[] { Day0, Day1, Day2, Day3, Day4 };
        foreach (var d in days) d.Click += (_, _) => { Navigator.Activate(d, days); Draw(); };
        BtnAdd.Click += (_, _) => { Drawer.IsVisible = true; UpdateEnd(); };
        BtnClose.Click += (_, _) => Drawer.IsVisible = false;
        BtnCancel.Click += (_, _) => Drawer.IsVisible = false;
        BtnCopy.Click += (_, _) => { };
        BtnSave.Click += (_, _) => Save();
        FMovie.SelectionChanged += (_, _) => UpdateEnd();
        FStart.TextChanged += (_, _) => UpdateEnd();
        FClean.TextChanged += (_, _) => UpdateEnd();
        FRoom.SelectionChanged += (_, _) => UpdateEnd();
        Draw();
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _rooms = db.Rooms.OrderBy(r => r.Id).ToList();
        _movies = db.Movies.OrderBy(m => m.Id).ToList();
        _slots = db.Showtimes.OrderBy(s => s.StartMinutes).ToList();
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

    private void Draw()
    {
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
            label.Children.Add(new TextBlock { Text = room.Type, FontSize = 12, Foreground = muted });
            Canvas.SetTop(label, y);
            Timeline.Children.Add(label);
        }

        var movieTitles = _movies.Select(m => m.Title).ToList();
        var roomIndexById = _rooms.Select((r, idx) => (r.Id, idx)).ToDictionary(x => x.Id, x => x.idx);

        foreach (var s in _slots)
        {
            if (!roomIndexById.TryGetValue(s.RoomId, out var rIdx)) continue;
            int idx = Math.Max(0, movieTitles.IndexOf(s.MovieTitle));
            var color = Color.Parse(Palette[idx % Palette.Length]);
            double x = LabelW + (s.StartMinutes - StartHour * 60) / 60.0 * HourW;
            double width = Math.Max(24, (s.EndMinutes - s.StartMinutes) / 60.0 * HourW - 4);
            var block = new Border
            {
                Width = width, Height = RowH - 14, CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(color, 0.22), BorderBrush = new SolidColorBrush(color), BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4), Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand),
                [Canvas.LeftProperty] = x, [Canvas.TopProperty] = HeadH + rIdx * RowH + 7.0,
            };
            var tip = new StackPanel();
            tip.Children.Add(new TextBlock { Text = s.MovieTitle, FontSize = 12, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
            tip.Children.Add(new TextBlock { Text = $"{Hm(s.StartMinutes)}-{Hm(s.EndMinutes)}", FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#E6EBF5"), 0.8) });
            block.Child = tip;
            ToolTip.SetTip(block, $"{s.MovieTitle}\n{Hm(s.StartMinutes)} - {Hm(s.EndMinutes)}");
            Timeline.Children.Add(block);
        }
    }

    private int? Duration() => (FMovie.SelectedItem as Movie)?.Duration;

    private (bool ok, int start, int end, int clean) Parse()
    {
        bool ok = TryParseTime(FStart.Text, out var start);
        int.TryParse(FClean.Text, out var clean);
        int end = start + (Duration() ?? 0);
        return (ok, start, end, Math.Max(0, clean));
    }

    private void UpdateEnd()
    {
        var (ok, start, end, clean) = Parse();
        FEnd.Text = ok && Duration() != null ? Hm(end) + " (tự tính)" : "";
        Conflict.IsVisible = false;
        if (!ok || Duration() == null || _rooms.Count == 0) return;
        int rIdx = Math.Max(0, FRoom.SelectedIndex);
        var room = _rooms[rIdx];
        var hit = _slots.FirstOrDefault(s => s.RoomId == room.Id && start < s.EndMinutes + clean && end + clean > s.StartMinutes);
        if (hit != null)
        {
            ConflictText.Text = $"Trùng lịch {room.Name} lúc {Hm(hit.StartMinutes)} ({hit.MovieTitle}) hoặc thiếu thời gian dọn phòng.";
            Conflict.IsVisible = true;
        }
    }

    private void Save()
    {
        bool movie = FMovie.SelectedItem is Movie;
        bool price = long.TryParse(FPrice.Text, out var p) && p > 0;
        MovieErr.IsVisible = !movie; PriceErr.IsVisible = !price; FPrice.Classes.Set("err", !price);
        UpdateEnd();
        var (ok, start, end, clean) = Parse();
        if (!movie || !price || !ok || Conflict.IsVisible || _rooms.Count == 0) return;

        var mv = (Movie)FMovie.SelectedItem!;
        var room = _rooms[Math.Max(0, FRoom.SelectedIndex)];
        using (var db = new CineTixDbContext())
        {
            db.Showtimes.Add(new Showtime
            {
                RoomId = room.Id,
                MovieId = mv.Id,
                MovieTitle = mv.Title,
                StartMinutes = start,
                EndMinutes = end,
                CleanMinutes = clean,
                Format = FFormat.SelectedItem as string ?? "2D phụ đề",
                NormalPrice = p,
            });
            db.ActivityLogs.Add(new ActivityLog { Text = $"Thêm suất {mv.Title} ({Hm(start)}) - {room.Name}", When = "Vừa xong" });
            db.SaveChanges();
        }
        Drawer.IsVisible = false;
        LoadFromDb();
        Draw();
    }
}
