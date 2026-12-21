using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class MovieDetailView : UserControl
{
    public MovieDetailView() : this(MockData.Movies[0]) { }

    public MovieDetailView(Movie movie)
    {
        InitializeComponent();

        MainPoster.Source = movie.PosterImage;

        TxtTitle.Text = movie.Title;
        TxtMeta.Text = $"{movie.Genre}  •  {movie.Duration} phút  •  Khởi chiếu {movie.Release}";
        TxtRating.Text = movie.RatingText;

        TxtStatus.Text = movie.Status;
        TxtStatus.Foreground = SolidColorBrush.Parse(movie.StatusFg);
        StatusBadge.Background = SolidColorBrush.Parse(movie.StatusBg);

        TxtAge.Text = movie.Age;
        TxtAge.Foreground = SolidColorBrush.Parse(movie.AgeFg);
        AgeBadge.Background = SolidColorBrush.Parse(movie.AgeBg);

        TxtDirector.Text = string.IsNullOrWhiteSpace(movie.Director) ? "Đang cập nhật" : movie.Director;
        TxtCast.Text = string.IsNullOrWhiteSpace(movie.Cast) ? "Đang cập nhật" : movie.Cast;
        TxtSynopsis.Text = string.IsNullOrWhiteSpace(movie.Synopsis)
            ? $"Bộ phim {movie.Title} thuộc thể loại {movie.Genre.ToLowerInvariant()}, thời lượng {movie.Duration} phút tại hệ thống rạp CineTix."
            : movie.Synopsis;

        using var db = new CineTixDbContext();
        var rooms = db.Rooms.ToDictionary(r => r.Id, r => r.Name);
        var today = System.DateTime.Today;
        var shows = db.Showtimes
            .Where(s => s.MovieTitle == movie.Title && s.IsOpen && s.Date >= today)
            .OrderBy(s => s.Date).ThenBy(s => s.StartMinutes)
            .Take(12)
            .ToList()
            .Select(s => new ShowSlot(
                s.StartText,
                $"{s.Date:dd/MM} • {(rooms.TryGetValue(s.RoomId, out var rn) ? rn : "Phòng chiếu")} • {s.Format}",
                "",
                s.Id
            ))
            .ToList();

        ShowtimeList.ItemsSource = shows;
        EmptyShowBox.IsVisible = shows.Count == 0;

        BtnBack.Click += (_, _) => Navigator.ShowGuest();
        BtnBackBottom.Click += (_, _) => Navigator.ShowGuest();
        BtnBook.Click += (_, _) => Navigator.ShowGuest(new BookingView(movie));
        ShowtimeList.AddHandler(Button.ClickEvent, (_, e) =>
        {
            var slot = Navigator.DataOf<ShowSlot>(e);
            Navigator.ShowGuest(new BookingView(movie, slot?.Id));
        });
    }
}
