using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class HomeView : UserControl
{
    private readonly List<Movie> _movies;
    private readonly Control[] _scrollSections;
    private readonly HashSet<Control> _revealed = new();

    private ScrollViewer? _hostScroll;
    private readonly TranslateTransform _marqueeTransform = new();
    private DispatcherTimer? _marqueeTimer;
    private double _marqueeX;
    private double _marqueeHalfWidth;
    private bool _marqueePaused;

    public HomeView()
    {
        InitializeComponent();
        using var db = new CineTixDbContext();
        _movies = db.Movies.ToList()
            .OrderByDescending(m => DateTime.TryParseExact(m.Release, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt : DateTime.MinValue)
            .ToList();
        var promos = db.Promos.Where(p => p.Status == "Đang chạy").Take(3)
            .Select(p => new Promotion(p.Name, p.Desc, $"Mã: {p.Code} ({p.Period})", ""))
            .ToList();

        QbMovie.ItemsSource = _movies.Where(m => m.Status == "Đang chiếu").Select(m => m.Title).ToList();
        QbCinema.ItemsSource = new[] { "CineTix Quận 1", "CineTix Quận 7", "CineTix Thủ Đức" };
        QbDate.ItemsSource = new[] { $"Hôm nay {DateTime.Today:dd/MM}", DateTime.Today.AddDays(1).ToString("dd/MM"), DateTime.Today.AddDays(2).ToString("dd/MM") };
        QbShow.ItemsSource = new[] { "14:00", "16:30", "19:30", "22:00" };
        PromoList.ItemsSource = promos;
        StepList.ItemsSource = new[] { new FaqStep("1", "Chọn phim và suất"), new FaqStep("2", "Chọn ghế"), new FaqStep("3", "Chọn bắp nước"), new FaqStep("4", "Thanh toán") };

        // Marquee list: duplicate active/upcoming movies for seamless infinite left scroll
        MarqueeList.RenderTransform = _marqueeTransform;
        var marqueeMovies = _movies.Where(m => m.Status != "Ngừng chiếu").ToList();
        if (marqueeMovies.Count > 0)
        {
            _marqueeHalfWidth = marqueeMovies.Count * 196.0; // 180 card width + 16 right margin
            MarqueeList.ItemsSource = marqueeMovies.Concat(marqueeMovies).ToList();
        }

        var tabs = new[] { TabNow, TabSoon, TabSpecial };
        void Filter(Button tab, string title, string? status)
        {
            Navigator.Activate(tab, tabs);
            MovieTitle.Text = title;
            MovieList.ItemsSource = status == null
                ? _movies.Where(m => m.Status != "Ngừng chiếu").Take(6).ToList()
                : _movies.Where(m => m.Status == status).ToList();
            BtnAllMovies.IsVisible = true;
        }
        TabNow.Click += (_, _) => Filter(TabNow, "Phim đang chiếu", "Đang chiếu");
        TabSoon.Click += (_, _) => Filter(TabSoon, "Phim sắp chiếu", "Sắp chiếu");
        TabSpecial.Click += (_, _) => Filter(TabSpecial, "Suất chiếu đặc biệt", null);
        Filter(TabNow, "Phim đang chiếu", "Đang chiếu");

        void HandleMovieAction(Avalonia.Interactivity.RoutedEventArgs e)
        {
            var m = Navigator.DataOf<Movie>(e);
            if (m == null) return;
            if (Navigator.NameOf(e) == "BtnDetail")
                Navigator.ShowGuest(new MovieDetailView(m));
            else
                Navigator.ShowGuest(new BookingView(m));
        }
        MovieList.AddHandler(Button.ClickEvent, (_, e) => HandleMovieAction(e));
        MarqueeList.AddHandler(Button.ClickEvent, (_, e) => HandleMovieAction(e));
        PromoList.AddHandler(Button.ClickEvent, async (_, e) =>
        {
            var promo = Navigator.DataOf<Promotion>(e);
            if (promo == null) return;
            var dialog = new PromoDetailWindow(promo);
            if (TopLevel.GetTopLevel(this) is Window owner)
                await dialog.ShowDialog(owner);
            else
                dialog.Show();

            if (dialog.BookRequested)
                Navigator.ShowGuest(new BookingView(_movies.FirstOrDefault() ?? MockData.Movies[0]));
        });

        var heroMovie = _movies.FirstOrDefault(m => m.Title == "Dune: Part Two") ?? _movies.FirstOrDefault() ?? MockData.Movies[0];
        BtnHeroBuy.Click += (_, _) => Navigator.ShowGuest(new BookingView(heroMovie));
        BtnHeroDetail.Click += (_, _) => Navigator.ShowGuest(new MovieDetailView(heroMovie));
        BtnQuick.Click += (_, _) =>
        {
            var m = _movies.FirstOrDefault(x => x.Title == QbMovie.SelectedItem as string) ?? _movies.FirstOrDefault() ?? MockData.Movies[0];
            Navigator.ShowGuest(new BookingView(m));
        };
        BtnAllMovies.Click += (_, _) =>
        {
            foreach (var t in tabs) t.Classes.Set("active", false);
            MovieTitle.Text = $"Tất cả phim ({_movies.Count})";
            MovieList.ItemsSource = _movies;
            BtnAllMovies.IsVisible = false;
        };

        MarqueeViewport.PointerEntered += (_, _) => _marqueePaused = true;
        MarqueeViewport.PointerExited += (_, _) => _marqueePaused = false;

        _scrollSections = new Control[]
        {
            HeroSection,
            QuickBookSection,
            MarqueeSection,
            MoviesSection,
            PromosSection,
            StepsSection
        };

        AttachedToVisualTree += OnAttached;
        DetachedFromVisualTree += OnDetached;
    }

    private void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _hostScroll = this.FindAncestorOfType<ScrollViewer>();
        if (_hostScroll != null)
        {
            _hostScroll.ScrollChanged += OnHostScrollChanged;
            _hostScroll.SizeChanged += OnHostSizeChanged;
        }

        Dispatcher.UIThread.Post(() =>
        {
            RevealSection(HeroSection);
            RevealSection(QuickBookSection);
            RevealSection(MarqueeSection);
            UpdateScrollAnimations();
        }, DispatcherPriority.Loaded);

        if (_marqueeHalfWidth > 0 && _marqueeTimer == null)
        {
            _marqueeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _marqueeTimer.Tick += (_, _) =>
            {
                if (_marqueePaused || _marqueeHalfWidth <= 0) return;
                _marqueeX -= 0.9;
                if (-_marqueeX >= _marqueeHalfWidth)
                    _marqueeX += _marqueeHalfWidth;
                _marqueeTransform.X = _marqueeX;
            };
            _marqueeTimer.Start();
        }
    }

    private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_hostScroll != null)
        {
            _hostScroll.ScrollChanged -= OnHostScrollChanged;
            _hostScroll.SizeChanged -= OnHostSizeChanged;
            _hostScroll = null;
        }
        _marqueeTimer?.Stop();
        _marqueeTimer = null;
    }

    private void OnHostScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateScrollAnimations();
    private void OnHostSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateScrollAnimations();

    private void UpdateScrollAnimations()
    {
        if (_hostScroll == null)
        {
            foreach (var s in _scrollSections) RevealSection(s);
            return;
        }

        var viewportH = _hostScroll.Viewport.Height;
        if (viewportH <= 0) viewportH = 800;

        // Subtle parallax on Hero background image while scrolling down
        var scrollY = _hostScroll.Offset.Y;
        HeroBgImage.RenderTransform = new TranslateTransform(0, Math.Min(scrollY * 0.22, 100));

        foreach (var section in _scrollSections)
        {
            if (_revealed.Contains(section)) continue;
            var pos = section.TranslatePoint(new Point(0, 0), _hostScroll);
            if (pos.HasValue && pos.Value.Y <= viewportH * 0.92)
                RevealSection(section);
        }
    }

    private void RevealSection(Control section)
    {
        if (!_revealed.Add(section)) return;
        section.Opacity = 1;
        section.RenderTransform = TransformOperations.Identity;
    }
}
