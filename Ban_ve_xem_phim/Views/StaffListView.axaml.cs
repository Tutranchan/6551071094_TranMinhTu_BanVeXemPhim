using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class StaffListView : UserControl
{
    private const string AllText = "Tất cả";
    private string _roleTab = AllText;
    private List<Staff> _all = new();

    public StaffListView()
    {
        InitializeComponent();
        LoadFromDb();
        FRole.ItemsSource = new[] { AllText, "Quản trị viên", "Quản lý", "Thu ngân", "Soát vé" }; FRole.SelectedIndex = 0;
        FStatus.ItemsSource = new[] { AllText, "Hoạt động", "Đã khóa" }; FStatus.SelectedIndex = 0;
        FShift.ItemsSource = new[] { AllText }.Concat(_all.Select(s => s.Shift).Distinct()).ToList(); FShift.SelectedIndex = 0;

        var tabs = new[] { TAll, TManager, TCashier, TGate };
        void Tab(Button b, string role) { _roleTab = role; Navigator.Activate(b, tabs); Refresh(); }
        TAll.Click += (_, _) => Tab(TAll, AllText);
        TManager.Click += (_, _) => Tab(TManager, "Quản lý");
        TCashier.Click += (_, _) => Tab(TCashier, "Thu ngân");
        TGate.Click += (_, _) => Tab(TGate, "Soát vé");

        Search.TextChanged += (_, _) => Refresh();
        FRole.SelectionChanged += (_, _) => Refresh();
        FStatus.SelectionChanged += (_, _) => Refresh();
        FShift.SelectionChanged += (_, _) => Refresh();
        BtnCreate.Click += (_, _) => StaffShell.Current?.OpenCustom(new CreateStaffView(), "staff");
        Rows.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var s = Navigator.DataOf<Staff>(e);
            if (s == null) return;
            using (var db = new CineTixDbContext())
            {
                var entity = db.Staffs.Find(s.Id);
                if (entity != null)
                {
                    entity.Status = entity.Status == "Hoạt động" ? "Đã khóa" : "Hoạt động";
                    db.SaveChanges();
                }
            }
            LoadFromDb();
            Refresh();
        });
        Refresh();
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _all = db.Staffs.OrderBy(s => s.Id).ToList();
    }

    private void Refresh()
    {
        var q = (Search.Text ?? "").Trim().ToLowerInvariant();
        var role = FRole.SelectedItem as string; var st = FStatus.SelectedItem as string; var sh = FShift.SelectedItem as string;
        var rows = _all.Where(s => (q.Length == 0 || (s.Name + s.Email + s.Code).ToLowerInvariant().Contains(q))
            && (_roleTab == AllText || s.Role == _roleTab)
            && (role is null or AllText || s.Role == role)
            && (st is null or AllText || s.Status == st)
            && (sh is null or AllText || s.Shift == sh)).ToList();
        Rows.ItemsSource = rows;
        CountText.Text = $"{_all.Count} nhân viên";
        PageInfo.Text = $"Hiển thị 1-{rows.Count} trong {_all.Count}";
    }
}
