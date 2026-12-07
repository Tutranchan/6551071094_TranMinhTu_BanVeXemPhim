using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class PromotionsView : UserControl
{
    private string _status = "Đang chạy";
    private List<Promo> _all = new();

    public PromotionsView()
    {
        InitializeComponent();
        LoadFromDb();
        using (var db = new CineTixDbContext())
        {
            FApply.ItemsSource = new[] { "Tất cả phim" }.Concat(db.Movies.Select(m => m.Title)).ToList();
        }
        FApply.SelectedIndex = 0;

        var tabs = new[] { TRun, TSoon, TExp };
        void Tab(Button b, string status) { _status = status; Navigator.Activate(b, tabs); Refresh(); }
        TRun.Click += (_, _) => Tab(TRun, "Đang chạy");
        TSoon.Click += (_, _) => Tab(TSoon, "Sắp diễn ra");
        TExp.Click += (_, _) => Tab(TExp, "Hết hạn");
        BtnAdd.Click += (_, _) => Drawer.IsVisible = true;
        BtnClose.Click += (_, _) => Drawer.IsVisible = false;
        BtnCancel.Click += (_, _) => Drawer.IsVisible = false;
        BtnSave.Click += (_, _) => Save();
        Refresh();
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _all = db.Promos.OrderByDescending(p => p.Id).ToList();
        TRun.Content = $"Đang chạy ({_all.Count(p => p.Status == "Đang chạy")})";
        TSoon.Content = $"Sắp diễn ra ({_all.Count(p => p.Status == "Sắp diễn ra")})";
        TExp.Content = $"Đã hết hạn ({_all.Count(p => p.Status == "Hết hạn")})";
    }

    private void Refresh() => Cards.ItemsSource = _all.Where(p => p.Status == _status).ToList();

    private void Save()
    {
        bool name = !string.IsNullOrWhiteSpace(FName.Text), code = !string.IsNullOrWhiteSpace(FCode.Text);
        NameErr.IsVisible = !name; CodeErr.IsVisible = !code;
        FName.Classes.Set("err", !name); FCode.Classes.Set("err", !code);
        if (!name || !code) return;

        using (var db = new CineTixDbContext())
        {
            db.Promos.Add(new Promo
            {
                Name = FName.Text!.Trim(),
                Code = FCode.Text!.Trim().ToUpperInvariant(),
                Status = "Sắp diễn ra",
                Desc = $"Giảm {FValue.Text}%",
                Period = $"{FStart.Text} - {FEnd.Text}",
            });
            db.ActivityLogs.Add(new ActivityLog { Text = $"Tạo khuyến mãi {FCode.Text!.Trim().ToUpperInvariant()}", When = "Vừa xong" });
            db.SaveChanges();
        }
        FName.Text = ""; FCode.Text = "";
        Drawer.IsVisible = false;
        LoadFromDb();
        Refresh();
    }
}
