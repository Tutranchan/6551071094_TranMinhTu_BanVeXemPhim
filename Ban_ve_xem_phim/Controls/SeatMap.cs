using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Controls;

/// <summary>Sơ đồ ghế: chế độ đặt vé (chọn ghế) hoặc chế độ vẽ (admin).</summary>
public class SeatMap : UserControl
{
    private List<List<Seat>> _layout = new();
    private readonly Dictionary<Seat, Border> _cells = new();
    private bool _painting;

    public bool EditMode { get; set; }
    public SeatType Tool { get; set; } = SeatType.Normal;
    public Func<Seat, string>? TipFormatter { get; set; }
    public event Action? Changed;

    public IEnumerable<Seat> SelectedSeats => _layout.SelectMany(r => r).Where(s => s.Selected);
    public IReadOnlyList<List<Seat>> Layout => _layout;

    public SeatMap()
    {
        PointerReleased += (_, _) => _painting = false;
        PointerExited += (_, _) => _painting = false;
    }

    public void Load(List<List<Seat>> layout)
    {
        _layout = layout;
        Rebuild();
    }

    public void ClearSelection()
    {
        foreach (var s in _layout.SelectMany(r => r)) { s.Selected = false; Refresh(s); }
        Changed?.Invoke();
    }

    public void Deselect(string label)
    {
        var s = _layout.SelectMany(r => r).FirstOrDefault(x => x.Label == label);
        if (s != null) { s.Selected = false; Refresh(s); Changed?.Invoke(); }
    }

    private void Rebuild()
    {
        _cells.Clear();
        var host = new StackPanel { Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center };

        var screen = new Border
        {
            Height = 8, Margin = new Thickness(40, 0, 40, 4), CornerRadius = new CornerRadius(4),
            Background = new SolidColorBrush(Color.Parse("#38BDF8")), Opacity = 0.7,
        };
        host.Children.Add(screen);
        host.Children.Add(new TextBlock
        {
            Text = "MÀN HÌNH", FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = new SolidColorBrush(Color.Parse("#6B7794")), Margin = new Thickness(0, 0, 0, 14),
        });

        foreach (var row in _layout)
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center };
            var letter = row[0].Label[0].ToString();
            line.Children.Add(new TextBlock
            {
                Text = letter, Width = 20, VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.Parse("#6B7794")), FontSize = 12,
            });
            foreach (var seat in row)
            {
                var cell = new Border
                {
                    Width = seat.Label.Contains('-') ? 66 : 30, Height = 28, CornerRadius = new CornerRadius(6),
                    BorderThickness = new Thickness(1),
                    Cursor = new Cursor(EditMode || seat.Selectable ? StandardCursorType.Hand : StandardCursorType.Arrow),
                    Child = new TextBlock
                    {
                        FontSize = 10, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                        Text = seat.Label.Contains('-') ? seat.Label : seat.Label[1..],
                    },
                };
                if (!seat.Label.Contains('-') && seat.Col == _layout[0].Count / 2)
                    cell.Margin = new Thickness(0, 0, 14, 0);
                ToolTip.SetTip(cell, TipFormatter?.Invoke(seat) ?? seat.Label);
                cell.PointerPressed += (_, e) => { _painting = true; Click(seat); e.Handled = true; };
                cell.PointerEntered += (_, _) => { if (_painting && EditMode) Click(seat); };
                _cells[seat] = cell;
                Refresh(seat);
                line.Children.Add(cell);
            }
            host.Children.Add(line);
        }
        Content = host;
    }

    private void Click(Seat seat)
    {
        if (EditMode)
        {
            if (seat.Type == Tool) return;
            // Ghế đôi chỉ áp dụng cho hàng ghế đôi, ghế thường chỉ cho ghế đơn
            bool coupleRow = seat.Label.Contains('-');
            if ((Tool == SeatType.Couple) != coupleRow && Tool == SeatType.Couple) return;
            if (coupleRow && Tool == SeatType.Vip) return;
            seat.Type = Tool;
        }
        else
        {
            if (!seat.Selectable) return;
            seat.Selected = !seat.Selected;
        }
        Refresh(seat);
        Changed?.Invoke();
    }

    public static (string Bg, string Border, string Fg) Palette(SeatType t, bool selected)
    {
        if (selected) return ("#38BDF8", "#38BDF8", "#070B16");
        return t switch
        {
            SeatType.Normal => ("#101729", "#3A4670", "#9AA6C0"),
            SeatType.Vip => ("#1E2347", "#A5B4FC", "#A5B4FC"),
            SeatType.Couple => ("#2D1B3D", "#F0ABFC", "#F0ABFC"),
            SeatType.Sold => ("#1A2036", "#1A2036", "#4A5578"),
            SeatType.Maintenance => ("#33290F", "#FBBF24", "#FBBF24"),
            _ => ("Transparent", "#263050", "#263050"),
        };
    }

    private void Refresh(Seat seat)
    {
        if (!_cells.TryGetValue(seat, out var cell)) return;
        var (bg, border, fg) = Palette(seat.Type, seat.Selected);
        cell.Background = new SolidColorBrush(Color.Parse(bg));
        cell.BorderBrush = new SolidColorBrush(Color.Parse(border));
        cell.Opacity = seat.Type == SeatType.Aisle ? 0.35 : 1;
        if (cell.Child is TextBlock tb) tb.Foreground = new SolidColorBrush(Color.Parse(fg));
    }

    /// <summary>Chú thích loại ghế.</summary>
    public static Control Legend(bool withMaintenance = false, bool withSelected = true)
    {
        var p = new WrapPanel { Orientation = Orientation.Horizontal };
        void Add(string text, SeatType t, bool sel = false)
        {
            var (bg, border, _) = Palette(t, sel);
            var item = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 0, 16, 6) };
            item.Children.Add(new Border
            {
                Width = 16, Height = 16, CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Color.Parse(bg)), BorderBrush = new SolidColorBrush(Color.Parse(border)),
            });
            item.Children.Add(new TextBlock { Text = text, FontSize = 12, Foreground = new SolidColorBrush(Color.Parse("#9AA6C0")) });
            p.Children.Add(item);
        }
        Add("Trống", SeatType.Normal);
        if (withSelected) Add("Đang chọn", SeatType.Normal, true);
        Add("Đã bán", SeatType.Sold);
        Add("VIP", SeatType.Vip);
        Add("Ghế đôi", SeatType.Couple);
        if (withMaintenance) Add("Bảo trì", SeatType.Maintenance);
        return p;
    }
}
