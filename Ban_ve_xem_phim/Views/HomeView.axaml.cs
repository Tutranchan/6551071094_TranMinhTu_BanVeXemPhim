using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class HomeView : UserControl
{
    private readonly List<Movie> _movies;

    public HomeView()
    {
        InitializeComponent();
        using var db = new CineTixDbContext();
        _movies = db.Movies.ToList();
        var promos = db.Promos.Where(p => p.Status == "Đang chạy").Take(3)
            .Select(p => new Promotion(p.Name, p.Desc, $"Mã: {p.Code} ({p.Period})", ""))
            .ToList();

        QbMovie.ItemsSource = _movies.Where(m => m.Status == "Đang chiếu").Select(m => m.Title).ToList();
        QbCinema.ItemsSource = new[] { "CineTix Quận 1", "CineTix Quận 7", "CineTix Thủ Đức" };
        QbDate.ItemsSource = new[] { "Hôm nay 07/12", "08/12", "09/12" };
        QbShow.ItemsSource = new[] { "14:00", "16:30", "19:30", "22:00" };
        PromoList.ItemsSource = promos;
        StepList.ItemsSource = new[] { new FaqStep("1", "Chọn phim và suất"), new FaqStep("2", "Chọn ghế"), new FaqStep("3", "Chọn bắp nước"), new FaqStep("4", "Thanh toán") };

        var tabs = new[] { TabNow, TabSoon, TabSpecial };
        void Filter(Button tab, string title, string? status)
        {
            Navigator.Activate(tab, tabs);
            MovieTitle.Text = title;
            MovieList.ItemsSource = status == null
                ? _movies.Where(m => m.Status != "Ngừng chiếu").Take(3).ToList()
                : _movies.Where(m => m.Status == status).ToList();
        }
        TabNow.Click += (_, _) => Filter(TabNow, "Phim đang chiếu", "Đang chiếu");
        TabSoon.Click += (_, _) => Filter(TabSoon, "Phim sắp chiếu", "Sắp chiếu");
        TabSpecial.Click += (_, _) => Filter(TabSpecial, "Suất chiếu đặc biệt", null);
        Filter(TabNow, "Phim đang chiếu", "Đang chiếu");

        MovieList.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var m = Navigator.DataOf<Movie>(e);
            if (m != null) Navigator.ShowGuest(new BookingView(m));
        });
        BtnHeroBuy.Click += (_, _) => Navigator.ShowGuest(new BookingView(_movies.FirstOrDefault() ?? MockData.Movies[0]));
        BtnQuick.Click += (_, _) =>
        {
            var m = _movies.FirstOrDefault(x => x.Title == QbMovie.SelectedItem as string) ?? _movies.FirstOrDefault() ?? MockData.Movies[0];
            Navigator.ShowGuest(new BookingView(m));
        };
        BtnAllMovies.Click += (_, _) => Filter(TabNow, "Phim đang chiếu", "Đang chiếu");
    }
}
