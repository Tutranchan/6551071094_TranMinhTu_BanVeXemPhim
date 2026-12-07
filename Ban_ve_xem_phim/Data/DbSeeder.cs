using System;
using System.Collections.Generic;
using System.Linq;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Data;

public static class DbSeeder
{
    private static int M(int h, int m) => h * 60 + m;

    public static void Initialize()
    {
        using var db = new CineTixDbContext();
        db.Database.EnsureCreated();
        try
        {
            // Kiểm tra schema mới (có cột Poster) và dữ liệu phim thật
            if (db.Movies.Any(m => m.Title == "Hành Tinh Bóng Tối"))
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }
            else
            {
                _ = db.Movies.Select(m => m.Poster).FirstOrDefault();
            }
        }
        catch
        {
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }
        Seed(db);
    }

    public static void Seed(CineTixDbContext db)
    {
        if (!db.Movies.Any())
        {
            db.Movies.AddRange(
                new Movie { Title = "Dune: Part Two", Genre = "Khoa học viễn tưởng", Duration = 166, Age = "T13", Release = "01/03/2024", Status = "Đang chiếu", Rating = 8.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune2.jpg" },
                new Movie { Title = "Top Gun: Maverick", Genre = "Hành động", Duration = 130, Age = "T13", Release = "27/05/2022", Status = "Đang chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/top_gun_maverick.jpg" },
                new Movie { Title = "Alien: Romulus", Genre = "Kinh dị", Duration = 119, Age = "T18", Release = "16/08/2024", Status = "Sắp chiếu", Rating = 7.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/alien_romulus.jpg" },
                new Movie { Title = "Deadpool & Wolverine", Genre = "Hành động", Duration = 128, Age = "T18", Release = "26/07/2024", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/deadpool_wolverine.jpg" },
                new Movie { Title = "Inside Out 2", Genre = "Hoạt hình", Duration = 96, Age = "P", Release = "14/06/2024", Status = "Đang chiếu", Rating = 7.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/inside_out_2.jpg" },
                new Movie { Title = "Oppenheimer", Genre = "Tâm lý", Duration = 180, Age = "T16", Release = "21/07/2023", Status = "Sắp chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/oppenheimer.jpg" },
                new Movie { Title = "Ford v Ferrari", Genre = "Thể thao", Duration = 152, Age = "T13", Release = "15/11/2019", Status = "Ngừng chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/ford_v_ferrari.jpg" }
            );
            db.SaveChanges();
        }

        if (!db.Rooms.Any())
        {
            var rooms = new List<Room>
            {
                new() { Name = "Phòng 01", Type = "2D", Seats = 100, Status = "Mở" },
                new() { Name = "Phòng 02", Type = "IMAX", Seats = 120, Status = "Mở" },
                new() { Name = "Phòng 03", Type = "3D", Seats = 90, Status = "Bảo trì" },
                new() { Name = "Phòng 04", Type = "2D", Seats = 80, Status = "Mở" },
                new() { Name = "Phòng 05", Type = "4DX", Seats = 60, Status = "Tắt" },
            };
            db.Rooms.AddRange(rooms);
            db.SaveChanges();

            foreach (var room in rooms)
            {
                var layout = SeatLayoutFactory.Create(soldSeed: 100 + room.Id);
                foreach (var row in layout)
                {
                    foreach (var s in row)
                    {
                        var type = s.Type == SeatType.Sold ? SeatType.Normal : s.Type;
                        db.RoomSeats.Add(new RoomSeat
                        {
                            RoomId = room.Id,
                            Row = s.Row,
                            Col = s.Col,
                            Label = s.Label,
                            Type = type,
                        });
                    }
                }
            }
            db.SaveChanges();
        }

        if (!db.Showtimes.Any())
        {
            var rooms = db.Rooms.OrderBy(r => r.Id).ToList();
            var movies = db.Movies.ToDictionary(m => m.Title, m => m.Id);
            int Mid(string title) => movies.TryGetValue(title, out var id) ? id : movies.Values.First();

            var slots = new (int RoomIdx, string Movie, int Start, int End)[]
            {
                (0, "Top Gun: Maverick", M(10, 0), M(12, 10)),
                (0, "Deadpool & Wolverine", M(13, 0), M(15, 10)),
                (0, "Dune: Part Two", M(16, 0), M(18, 46)),
                (0, "Alien: Romulus", M(19, 30), M(21, 30)),
                (1, "Dune: Part Two", M(10, 30), M(13, 16)),
                (1, "Dune: Part Two", M(14, 0), M(16, 46)),
                (1, "Deadpool & Wolverine", M(17, 30), M(19, 40)),
                (1, "Dune: Part Two", M(20, 30), M(23, 16)),
                (2, "Inside Out 2", M(11, 0), M(12, 36)),
                (2, "Inside Out 2", M(14, 0), M(15, 36)),
                (2, "Oppenheimer", M(18, 0), M(21, 0)),
                (3, "Top Gun: Maverick", M(12, 0), M(14, 10)),
                (3, "Ford v Ferrari", M(15, 0), M(17, 32)),
                (3, "Top Gun: Maverick", M(19, 0), M(21, 10)),
                (4, "Inside Out 2", M(13, 0), M(14, 36)),
                (4, "Inside Out 2", M(16, 0), M(17, 36)),
            };

            foreach (var s in slots)
            {
                if (s.RoomIdx >= rooms.Count) continue;
                db.Showtimes.Add(new Showtime
                {
                    RoomId = rooms[s.RoomIdx].Id,
                    MovieId = Mid(s.Movie),
                    MovieTitle = s.Movie,
                    Date = "07/12/2026",
                    StartMinutes = s.Start,
                    EndMinutes = s.End,
                    CleanMinutes = 15,
                    Format = rooms[s.RoomIdx].Type == "IMAX" ? "IMAX" : "2D phụ đề",
                });
            }
            db.SaveChanges();
        }

        if (!db.Staffs.Any())
        {
            db.Staffs.AddRange(
                new Staff { Name = "Nguyễn Văn A", Email = "admin@cinetix.vn", Username = "admin", Password = "12345678", Code = "NV000", Role = "Quản trị viên", Shift = "Ca hành chính", Phone = "0901 000 111", Status = "Hoạt động" },
                new Staff { Name = "Trần Thị Lan", Email = "lan.tran@cinetix.vn", Username = "nv.lan", Code = "NV001", Role = "Thu ngân", Shift = "Ca sáng", Phone = "0901 234 567", Status = "Hoạt động" },
                new Staff { Name = "Lê Văn Hùng", Email = "hung.le@cinetix.vn", Username = "nv.hung", Code = "NV002", Role = "Quản lý", Shift = "Ca hành chính", Phone = "0902 345 678", Status = "Hoạt động" },
                new Staff { Name = "Phạm Minh Châu", Email = "chau.pham@cinetix.vn", Username = "nv.chau", Code = "NV003", Role = "Thu ngân", Shift = "Ca chiều", Phone = "0903 456 789", Status = "Hoạt động" },
                new Staff { Name = "Võ Quốc Bảo", Email = "bao.vo@cinetix.vn", Username = "nv.bao", Code = "NV004", Role = "Soát vé", Shift = "Ca tối", Phone = "0904 567 890", Status = "Đã khóa" },
                new Staff { Name = "Đặng Thu Hà", Email = "ha.dang@cinetix.vn", Username = "nv.ha", Code = "NV005", Role = "Thu ngân", Shift = "Ca tối", Phone = "0905 678 901", Status = "Hoạt động" },
                new Staff { Name = "Ngô Thanh Tùng", Email = "tung.ngo@cinetix.vn", Username = "nv.tung", Code = "NV006", Role = "Soát vé", Shift = "Ca sáng", Phone = "0906 789 012", Status = "Hoạt động" }
            );
            db.SaveChanges();
        }

        if (!db.Customers.Any())
        {
            db.Customers.AddRange(
                new Customer { Name = "Nguyễn Thị Mai", Email = "mai.nt@gmail.com", Phone = "0912 345 678", Tier = "Vàng", Points = "1.240", Spend = "12.400.000đ", Joined = "15/03/2025", Tickets = "58" },
                new Customer { Name = "Lê Quang Huy", Email = "huy.lq@gmail.com", Phone = "0933 222 111", Tier = "Bạc", Points = "620", Spend = "6.200.000đ", Joined = "02/07/2025", Tickets = "31" },
                new Customer { Name = "Trần Minh", Email = "minh.t@gmail.com", Phone = "0977 888 999", Tier = "Thường", Points = "120", Spend = "1.200.000đ", Joined = "11/01/2026", Tickets = "7" },
                new Customer { Name = "Hoàng Anh", Email = "anh.h@gmail.com", Phone = "0988 111 222", Tier = "Bạc", Points = "540", Spend = "5.400.000đ", Joined = "20/09/2025", Tickets = "26" },
                new Customer { Name = "Phạm Thảo", Email = "thao.p@gmail.com", Phone = "0909 555 666", Tier = "Thường", Points = "80", Spend = "800.000đ", Joined = "05/05/2026", Tickets = "4" }
            );
            db.SaveChanges();
        }

        if (!db.Tickets.Any())
        {
            db.Tickets.AddRange(
                new Ticket { Code = "V0234", Movie = "Dune: Part Two", Show = "19:30 - P02", Seats = "D6, D7", Customer = "Nguyễn Thị Mai", Phone = "0912 345 678", Price = "180.000đ", Channel = "Quầy", Status = "Đã thanh toán" },
                new Ticket { Code = "V0233", Movie = "Deadpool & Wolverine", Show = "20:00 - P01", Seats = "B3", Customer = "Lê Quang Huy", Phone = "0933 222 111", Price = "90.000đ", Channel = "Online", Status = "Đã sử dụng" },
                new Ticket { Code = "V0232", Movie = "Dune: Part Two", Show = "19:30 - P02", Seats = "C5", Customer = "Khách lẻ", Phone = "-", Price = "90.000đ", Channel = "Quầy", Status = "Chờ thanh toán" },
                new Ticket { Code = "V0231", Movie = "Top Gun: Maverick", Show = "20:15 - P04", Seats = "F8", Customer = "Trần Minh", Phone = "0977 888 999", Price = "80.000đ", Channel = "Online", Status = "Đã hủy" },
                new Ticket { Code = "V0230", Movie = "Alien: Romulus", Show = "21:00 - P03", Seats = "G1, G2", Customer = "Hoàng Anh", Phone = "0988 111 222", Price = "170.000đ", Channel = "Online", Status = "Đã thanh toán" },
                new Ticket { Code = "V0229", Movie = "Inside Out 2", Show = "20:00 - P01", Seats = "E4", Customer = "Phạm Thảo", Phone = "0909 555 666", Price = "90.000đ", Channel = "Quầy", Status = "Đã thanh toán" }
            );
            db.SaveChanges();
        }

        if (!db.Promos.Any())
        {
            db.Promos.AddRange(
                new Promo { Name = "Thứ Tư vui vẻ", Status = "Đang chạy", Code = "WED60", Desc = "Đồng giá 60.000đ", Period = "01/12 - 31/12" },
                new Promo { Name = "Combo bắp nước", Status = "Đang chạy", Code = "COMBO20", Desc = "Giảm 20% bắp nước", Period = "01/12 - 15/12" },
                new Promo { Name = "Thành viên mới", Status = "Đang chạy", Code = "NEWMEM", Desc = "Tặng 1 vé 2D", Period = "Không giới hạn" },
                new Promo { Name = "Tết 2027", Status = "Sắp diễn ra", Code = "TET27", Desc = "Giảm 30.000đ / vé", Period = "20/01 - 10/02" },
                new Promo { Name = "Sinh viên", Status = "Đang chạy", Code = "HSSV", Desc = "Giảm 15% vé", Period = "01/12 - 31/12" },
                new Promo { Name = "Black Friday", Status = "Hết hạn", Code = "BF2026", Desc = "Giảm 40%", Period = "25/11 - 30/11" }
            );
            db.SaveChanges();
        }

        if (!db.Showings.Any())
        {
            db.Showings.AddRange(
                new Showing { Movie = "Dune: Part Two", Age = "T13", Room = "P02", Time = "19:30", Sold = "42/120", Status = "Sắp chiếu" },
                new Showing { Movie = "Deadpool & Wolverine", Age = "T18", Room = "P01", Time = "20:00", Sold = "88/100", Status = "Sắp chiếu" },
                new Showing { Movie = "Top Gun: Maverick", Age = "T13", Room = "P04", Time = "20:15", Sold = "15/80", Status = "Đang mở bán" },
                new Showing { Movie = "Alien: Romulus", Age = "T18", Room = "P03", Time = "21:00", Sold = "60/90", Status = "Đang mở bán" },
                new Showing { Movie = "Inside Out 2", Age = "P", Room = "P05", Time = "21:30", Sold = "5/60", Status = "Đang mở bán" }
            );
            db.SaveChanges();
        }

        if (!db.ActivityLogs.Any())
        {
            db.ActivityLogs.AddRange(
                new ActivityLog { Text = "Thu ngân Lan bán 2 vé Dune: Part Two", When = "2 phút trước" },
                new ActivityLog { Text = "Khách Minh hủy vé V0231", When = "10 phút trước" },
                new ActivityLog { Text = "Admin thêm phim Alien: Romulus", When = "1 giờ trước" },
                new ActivityLog { Text = "Khuyến mãi TET26 sắp hết hạn", When = "2 giờ trước" },
                new ActivityLog { Text = "Phòng 03 bảo trì ghế D5", When = "Hôm qua" }
            );
            db.SaveChanges();
        }
    }
}
