using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;

namespace Ban_ve_xem_phim.Views;

public partial class StaffShell : UserControl
{
    public static StaffShell? Current { get; private set; }

    private readonly Dictionary<string, Button> _buttons = new();
    private readonly Dictionary<string, Func<Control>> _pages = new();
    private readonly Role _role;

    public StaffShell() : this(Role.Admin) { }

    public StaffShell(Role role)
    {
        InitializeComponent();
        Current = this;
        _role = role;
        RoleLabel.Text = role == Role.Admin ? "QUẢN TRỊ" : "NHÂN VIÊN";
        RoleName.Text = Navigator.CurrentStaff?.Name ?? (role == Role.Admin ? "Quản trị viên" : "Thu ngân");
        DateText.Text = DateTime.Today.ToString("dddd, dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"));
        BtnLogout.Click += (_, _) => Navigator.ShowLogin();

        if (role == Role.Admin)
        {
            Add("dashboard", "Dashboard", () => new DashboardView());
            Add("movies", "Quản lý phim", () => new MoviesView());
            Add("showtimes", "Suất chiếu", () => new ShowtimesView());
            Add("rooms", "Phòng chiếu & ghế", () => new RoomsView());
            Add("tickets", "Quản lý vé", () => new TicketsView());
            Add("customers", "Khách hàng", () => new CustomersView());
            Add("promos", "Khuyến mãi", () => new PromotionsView());
            Add("staff", "Nhân viên", () => new StaffListView());
            Add("reports", "Báo cáo", () => new ReportsView());
            Add("account", "Tài khoản", () => new AccountView(role));
            Open("dashboard");
        }
        else
        {
            Add("pos", "Bán vé tại quầy", () => new PosView());
            Add("showtimes", "Suất chiếu", () => new ShowtimesView());
            Add("tickets", "Quản lý vé", () => new TicketsView());
            Add("customers", "Khách hàng", () => new CustomersView());
            Add("promos", "Khuyến mãi", () => new PromotionsView());
            Add("account", "Tài khoản", () => new AccountView(role));
            Open("pos");
        }
    }

    private void Add(string key, string text, Func<Control> factory)
    {
        var b = new Button { Content = text, Classes = { "nav" } };
        b.Click += (_, _) => Open(key);
        _buttons[key] = b;
        _pages[key] = factory;
        Menu.Children.Add(b);
    }

    public void Open(string key)
    {
        if (!_pages.TryGetValue(key, out var f)) return;
        foreach (var kv in _buttons) kv.Value.Classes.Set("active", kv.Key == key);
        Page.Content = f();
    }

    /// <summary>Hiển thị một trang tuỳ ý (không thuộc menu) trong khung nội dung.</summary>
    public void OpenCustom(Control page, string? activeKey = null)
    {
        foreach (var kv in _buttons) kv.Value.Classes.Set("active", kv.Key == activeKey);
        Page.Content = page;
    }
}
