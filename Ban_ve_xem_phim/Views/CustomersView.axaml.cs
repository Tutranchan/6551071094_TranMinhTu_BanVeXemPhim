using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class CustomersView : UserControl
{
    private const string AllText = "Tất cả";
    private List<Customer> _all = new();
    private Customer? _current;

    public CustomersView()
    {
        InitializeComponent();
        using (var db = new CineTixDbContext())
        {
            _all = db.Customers.OrderBy(c => c.Id).ToList();
        }
        FTier.ItemsSource = new[] { AllText, "Thường", "Bạc", "Vàng" }; FTier.SelectedIndex = 0;
        FJoin.ItemsSource = new[] { "Mọi lúc", "Tháng này", "Năm nay" }; FJoin.SelectedIndex = 0;
        Search.TextChanged += (_, _) => Refresh();
        FTier.SelectionChanged += (_, _) => Refresh();
        Rows.SelectionChanged += (_, _) => { if (Rows.SelectedItem is Customer c) Show(c); };
        BtnGift.Click += (_, _) => { GiftMsg.Text = $"Đã tặng mã giảm giá cho {_current?.Name}."; GiftMsg.IsVisible = true; };
        Refresh();
        if (_all.Count > 0) Rows.SelectedIndex = 0;
    }

    private void Refresh()
    {
        var q = (Search.Text ?? "").Trim().ToLowerInvariant();
        var tier = FTier.SelectedItem as string;
        var rows = _all.Where(c => (q.Length == 0 || (c.Name + c.Email + c.Phone).ToLowerInvariant().Contains(q))
            && (tier is null or AllText || c.Tier == tier)).ToList();
        Rows.ItemsSource = rows;
        PageInfo.Text = $"Hiển thị 1-{rows.Count} trong {_all.Count}";
    }

    private void Show(Customer c)
    {
        _current = c;
        GiftMsg.IsVisible = false;
        DInitial.Text = c.Name.Split(' ').Last()[..1];
        DName.Text = c.Name; DPhone.Text = c.Phone;
        DTier.Text = c.TierLong; DTier.Foreground = new SolidColorBrush(Color.Parse(c.Fg));
        DBadge.Background = new SolidColorBrush(Color.Parse(c.Bg));
        DPoints.Text = c.Points; DSpend.Text = c.Spend; DTickets.Text = c.Tickets; DJoined.Text = c.Joined;

        using var db = new CineTixDbContext();
        var history = db.Tickets
            .Where(t => t.Customer == c.Name || (c.Phone != "-" && t.Phone == c.Phone))
            .OrderByDescending(t => t.Id)
            .Select(t => new HistoryItem(t.Movie, t.CreatedAt.ToString("dd/MM/yyyy"), t.Price))
            .ToList();
        History.ItemsSource = history.Count > 0 ? history : MockData.History;
    }
}
