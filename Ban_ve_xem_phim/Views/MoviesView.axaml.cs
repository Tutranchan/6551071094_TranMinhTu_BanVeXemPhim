using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class MoviesView : UserControl
{
    private const string AllText = "Tất cả";
    private List<Movie> _all = new();
    private Movie? _editing;

    public MoviesView()
    {
        InitializeComponent();
        LoadFromDb();
        var genres = new[] { AllText }.Concat(_all.Select(m => m.Genre).Distinct()).ToList();
        FGenre.ItemsSource = genres; FGenre.SelectedIndex = 0;
        FStatus.ItemsSource = new[] { AllText, "Đang chiếu", "Sắp chiếu", "Ngừng chiếu", "Nháp" }; FStatus.SelectedIndex = 0;
        FAge.ItemsSource = new[] { AllText, "P", "K", "T13", "T16", "T18" }; FAge.SelectedIndex = 0;
        FormGenre.ItemsSource = genres.Skip(1).ToList();
        FormAge.ItemsSource = new[] { "P", "K", "T13", "T16", "T18" };

        Search.TextChanged += (_, _) => Refresh();
        FGenre.SelectionChanged += (_, _) => Refresh();
        FStatus.SelectionChanged += (_, _) => Refresh();
        FAge.SelectionChanged += (_, _) => Refresh();

        BtnAdd.Click += (_, _) =>
        {
            _editing = null;
            DrawerTitle.Text = "Thêm phim mới";
            FName.Text = ""; FDuration.Text = "120"; FRelease.Text = "";
            Drawer.IsVisible = true;
        };
        BtnClose.Click += (_, _) => Drawer.IsVisible = false;
        BtnCancel.Click += (_, _) => Drawer.IsVisible = false;
        BtnSave.Click += (_, _) => Save();

        Rows.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var m = Navigator.DataOf<Movie>(e);
            if (m == null) return;
            switch (Navigator.NameOf(e))
            {
                case "RowDelete":
                    using (var db = new CineTixDbContext())
                    {
                        var entity = db.Movies.Find(m.Id);
                        if (entity != null) { db.Movies.Remove(entity); db.SaveChanges(); }
                    }
                    LoadFromDb();
                    Refresh();
                    break;
                case "RowEdit":
                    _editing = m;
                    DrawerTitle.Text = "Sửa phim";
                    FName.Text = m.Title; FDuration.Text = m.Duration.ToString(); FRelease.Text = m.Release;
                    FormGenre.SelectedItem = m.Genre; FormAge.SelectedItem = m.Age;
                    Drawer.IsVisible = true;
                    break;
            }
        });
        Refresh();
    }

    private void LoadFromDb()
    {
        using var db = new CineTixDbContext();
        _all = db.Movies.OrderByDescending(m => m.Id).ToList();
    }

    private void Refresh()
    {
        var q = (Search.Text ?? "").Trim().ToLowerInvariant();
        var g = FGenre.SelectedItem as string; var s = FStatus.SelectedItem as string; var a = FAge.SelectedItem as string;
        var rows = _all.Where(m => (q.Length == 0 || m.Title.ToLowerInvariant().Contains(q))
                                   && (g is null or AllText || m.Genre == g)
                                   && (s is null or AllText || m.Status == s)
                                   && (a is null or AllText || m.Age == a)).ToList();
        Rows.ItemsSource = rows;
        CountText.Text = $"{_all.Count} phim trong hệ thống";
        PageInfo.Text = $"Hiển thị 1-{rows.Count} trong {_all.Count}";
    }

    private void Save()
    {
        bool nameOk = !string.IsNullOrWhiteSpace(FName.Text);
        bool durOk = int.TryParse(FDuration.Text, out var dur) && dur > 0;
        NameErr.IsVisible = !nameOk; DurErr.IsVisible = !durOk;
        FName.Classes.Set("err", !nameOk); FDuration.Classes.Set("err", !durOk);
        if (!nameOk || !durOk) return;

        using (var db = new CineTixDbContext())
        {
            if (_editing != null)
            {
                var entity = db.Movies.Find(_editing.Id);
                if (entity != null)
                {
                    entity.Title = FName.Text!.Trim();
                    entity.Genre = FormGenre.SelectedItem as string ?? entity.Genre;
                    entity.Age = FormAge.SelectedItem as string ?? entity.Age;
                    entity.Duration = dur;
                    entity.Release = string.IsNullOrWhiteSpace(FRelease.Text) ? "-" : FRelease.Text!;
                }
            }
            else
            {
                db.Movies.Add(new Movie
                {
                    Title = FName.Text!.Trim(),
                    Genre = FormGenre.SelectedItem as string ?? "Khác",
                    Age = FormAge.SelectedItem as string ?? "P",
                    Duration = dur,
                    Release = string.IsNullOrWhiteSpace(FRelease.Text) ? "-" : FRelease.Text!,
                    Status = "Nháp",
                });
                db.ActivityLogs.Add(new ActivityLog { Text = $"Admin thêm phim mới: {FName.Text!.Trim()}", When = "Vừa xong" });
            }
            db.SaveChanges();
        }
        _editing = null;
        FName.Text = ""; Drawer.IsVisible = false;
        LoadFromDb();
        Refresh();
    }
}
