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
            // Kiểm tra schema mới (có cột Poster) và dữ liệu phim mới nhất
            if (db.Movies.Any(m => m.Title == "Hành Tinh Bóng Tối") ||
                db.Movies.Any(m => m.Title == "Interstellar" || m.Title == "Lật Mặt 7: Một Điều Ước"))
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            }
            else
            {
                _ = db.Movies.Select(m => new { m.Poster, m.Synopsis, m.Director, m.Cast }).FirstOrDefault();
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
        var seedMovies = new List<Movie>
        {
            new() { Title = "Avengers: Doomsday", Genre = "Hành động", Duration = 165, Age = "T13", Release = "18/12/2026", Status = "Sắp chiếu", Rating = 8.9, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/avengers_doomsday.jpg", Director = "Anthony & Joe Russo", Cast = "Robert Downey Jr., Chris Hemsworth, Pedro Pascal", Synopsis = "Khi đa vũ trụ đứng trước bờ vực sụp đổ, biệt đội Avengers buộc phải tập hợp lại để đối đầu với Doctor Doom — mối đe dọa trí tuệ và quyền năng bậc nhất từng xuất hiện." },
            new() { Title = "Dune: Messiah", Genre = "Khoa học viễn tưởng", Duration = 172, Age = "T13", Release = "18/12/2026", Status = "Sắp chiếu", Rating = 8.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune_messiah.jpg", Director = "Denis Villeneuve", Cast = "Timothée Chalamet, Zendaya, Florence Pugh", Synopsis = "Mười hai năm sau khi lên ngôi Hoàng đế, Paul Atreides phải đối diện với cuộc thánh chiến mang tên mình lan khắp thiên hà và những âm mưu lật đổ từ chính nội bộ đế chế." },
            new() { Title = "Supergirl: Woman of Tomorrow", Genre = "Hành động", Duration = 128, Age = "T13", Release = "26/06/2026", Status = "Sắp chiếu", Rating = 7.9, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/supergirl.jpg", Director = "Craig Gillespie", Cast = "Milly Alcock, Matthias Schoenaerts, Eve Ridley", Synopsis = "Kara Zor-El du hành xuyên qua những hành tinh khắc nghiệt cùng chú chó Krypto và một cô gái trẻ để tìm kiếm công lý sau bi kịch gia đình." },
            new() { Title = "Toy Story 5", Genre = "Hoạt hình", Duration = 102, Age = "P", Release = "19/06/2026", Status = "Sắp chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/toy_story_5.jpg", Director = "Andrew Stanton", Cast = "Tom Hanks, Tim Allen, Joan Cusack", Synopsis = "Woody, Buzz Lightyear và nhóm đồ chơi quen thuộc phải đối mặt với thử thách mới mang tên thời đại công nghệ khi những thiết bị điện tử chiếm trọn sự chú ý của trẻ nhỏ." },
            new() { Title = "The Mandalorian & Grogu", Genre = "Khoa học viễn tưởng", Duration = 135, Age = "T13", Release = "22/05/2026", Status = "Sắp chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/mandalorian_grogu.jpg", Director = "Jon Favreau", Cast = "Pedro Pascal, Sigourney Weaver, Jeremy Allen White", Synopsis = "Thợ săn tiền thưởng Din Djarin cùng cậu bé Grogu bước vào nhiệm vụ điện ảnh quy mô lớn bảo vệ nền Cộng hòa Mới khỏi tàn dư Đế Chế." },
            new() { Title = "Avatar: Fire and Ash", Genre = "Khoa học viễn tưởng", Duration = 195, Age = "T13", Release = "19/12/2025", Status = "Đang chiếu", Rating = 8.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/avatar_fire_and_ash.jpg", Director = "James Cameron", Cast = "Sam Worthington, Zoe Saldaña, Oona Chaplin", Synopsis = "Gia tộc Sully chạm trán bộ tộc Tro Tàn (Ash People) đầy bí ẩn và hiếu chiến sống quanh vùng núi lửa Pandora, mở ra cuộc chiến sinh tồn khốc liệt mới." },
            new() { Title = "Zootopia 2", Genre = "Hoạt hình", Duration = 108, Age = "P", Release = "26/11/2025", Status = "Đang chiếu", Rating = 8.4, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/zootopia_2.jpg", Director = "Jared Bush, Byron Howard", Cast = "Ginnifer Goodwin, Jason Bateman, Ke Huy Quan", Synopsis = "Bộ đôi cảnh sát Judy Hopps và Nick Wilde tái xuất trong vụ án truy tìm một loài bò sát bí ẩn làm đảo lộn trật tự của thành phố động vật Zootopia." },
            new() { Title = "The Fantastic Four: First Steps", Genre = "Khoa học viễn tưởng", Duration = 132, Age = "T13", Release = "25/07/2025", Status = "Đang chiếu", Rating = 8.0, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/fantastic_four.jpg", Director = "Matt Shakman", Cast = "Pedro Pascal, Vanessa Kirby, Joseph Quinn", Synopsis = "Trong thế giới mang phong cách vị lai thập niên 1960, Bộ Tứ Siêu Đẳng phải bảo vệ Trái Đất trước thực thể vũ trụ Galactus và sứ giả Silver Surfer." },
            new() { Title = "Superman", Genre = "Hành động", Duration = 130, Age = "T13", Release = "11/07/2025", Status = "Đang chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/superman_2025.jpg", Director = "James Gunn", Cast = "David Corenswet, Rachel Brosnahan, Nicholas Hoult", Synopsis = "Clark Kent tìm cách dung hòa di sản hành tinh Krypton với cuộc sống phóng viên tại Metropolis, khẳng định lòng nhân ái và niềm hy vọng giữa thế giới đầy hoài nghi." },
            new() { Title = "Jurassic World Rebirth", Genre = "Phiêu lưu", Duration = 134, Age = "T13", Release = "02/07/2025", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/jurassic_world_rebirth.jpg", Director = "Gareth Edwards", Cast = "Scarlett Johansson, Mahershala Ali, Jonathan Bailey", Synopsis = "Một đội đặc nhiệm tiến vào vùng xích đạo biệt lập nơi những loài khủng long cuối cùng sinh sống nhằm thu thập mẫu ADN quý giá cho y học nhân loại." },
            new() { Title = "Mission: Impossible – The Final Reckoning", Genre = "Hành động", Duration = 169, Age = "T16", Release = "23/05/2025", Status = "Đang chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/mi_final_reckoning.jpg", Director = "Christopher McQuarrie", Cast = "Tom Cruise, Hayley Atwell, Simon Pegg", Synopsis = "Ethan Hunt và đội IMF chạy đua với thời gian trên khắp địa cầu để vô hiệu hóa trí tuệ nhân tạo Thực Thể (The Entity) trước khi nó kiểm soát toàn bộ kho vũ khí hạt nhân." },
            new() { Title = "Moana 2", Genre = "Hoạt hình", Duration = 100, Age = "P", Release = "27/11/2024", Status = "Đang chiếu", Rating = 7.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/moana_2.jpg", Director = "David Derrick Jr.", Cast = "Auli'i Cravalho, Dwayne Johnson", Synopsis = "Nhận được lời triệu hồi bất ngờ từ tổ tiên, Moana cùng á thần Maui và thủy thủ đoàn mới dong buồm tiến vào vùng biển thất lạc của châu Đại Dương." },
            new() { Title = "Gladiator II", Genre = "Hành động", Duration = 148, Age = "T18", Release = "22/11/2024", Status = "Đang chiếu", Rating = 7.7, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/gladiator_2.jpg", Director = "Ridley Scott", Cast = "Paul Mescal, Pedro Pascal, Denzel Washington", Synopsis = "Sau khi quê hương bị quân đội La Mã chinh phạt, Lucius bị bắt làm nô lệ và phải bước vào đấu trường Colosseum để chiến đấu vì danh dự và tự do của thành Rome." },
            new() { Title = "Alien: Romulus", Genre = "Kinh dị", Duration = 119, Age = "T18", Release = "16/08/2024", Status = "Đang chiếu", Rating = 7.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/alien_romulus.jpg", Director = "Fede Álvarez", Cast = "Cailee Spaeny, David Jonsson, Archie Renaux", Synopsis = "Một nhóm thực dân trẻ tuổi đột nhập vào trạm không gian bỏ hoang để tìm kiếm thiết bị sinh tồn, nhưng vô tình đánh thức sinh vật ngoài hành tinh đáng sợ nhất vũ trụ." },
            new() { Title = "Deadpool & Wolverine", Genre = "Hành động", Duration = 128, Age = "T18", Release = "26/07/2024", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/deadpool_wolverine.jpg", Director = "Shawn Levy", Cast = "Ryan Reynolds, Hugh Jackman, Emma Corrin", Synopsis = "Wade Wilson buộc phải hợp tác bất đắc dĩ với một phiên bản Wolverine đầy u uất trong hành trình xuyên đa vũ trụ nhằm cứu lấy dòng thời gian của những người mình yêu thương." },
            new() { Title = "Inside Out 2", Genre = "Hoạt hình", Duration = 96, Age = "P", Release = "14/06/2024", Status = "Đang chiếu", Rating = 7.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/inside_out_2.jpg", Director = "Kelsey Mann", Cast = "Amy Poehler, Maya Hawke, Phyllis Smith", Synopsis = "Khi Riley bước vào tuổi dậy thì, trung tâm điều khiển cảm xúc bỗng xuất hiện những vị khách mới như Lo Âu, Ganh Tị và Xấu Hổ làm đảo lộn mọi thứ." },
            new() { Title = "Dune: Part Two", Genre = "Khoa học viễn tưởng", Duration = 166, Age = "T13", Release = "01/03/2024", Status = "Đang chiếu", Rating = 8.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune2.jpg", Director = "Denis Villeneuve", Cast = "Timothée Chalamet, Zendaya, Javier Bardem", Synopsis = "Paul Atreides hợp lực cùng Chani và tộc người Fremen trên hành trình trả thù những kẻ đã hủy diệt gia tộc mình, đồng thời đối mặt với lựa chọn giữa tình yêu và vận mệnh vũ trụ." },
            new() { Title = "Oppenheimer", Genre = "Tâm lý", Duration = 180, Age = "T16", Release = "21/07/2023", Status = "Ngừng chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/oppenheimer.jpg", Director = "Christopher Nolan", Cast = "Cillian Murphy, Emily Blunt, Robert Downey Jr.", Synopsis = "Chân dung nhà vật lý lý thuyết J. Robert Oppenheimer và vai trò của ông trong Dự án Manhattan phát triển vũ khí hạt nhân làm thay đổi lịch sử nhân loại." },
            new() { Title = "Top Gun: Maverick", Genre = "Hành động", Duration = 130, Age = "T13", Release = "27/05/2022", Status = "Ngừng chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/top_gun_maverick.jpg", Director = "Joseph Kosinski", Cast = "Tom Cruise, Miles Teller, Jennifer Connelly", Synopsis = "Sau hơn 30 năm phục vụ, phi công huyền thoại Pete 'Maverick' Mitchell trở lại huấn luyện thế hệ phi công ưu tú cho một nhiệm vụ không tưởng." },
            new() { Title = "Ford v Ferrari", Genre = "Thể thao", Duration = 152, Age = "T13", Release = "15/11/2019", Status = "Ngừng chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/ford_v_ferrari.jpg", Director = "James Mangold", Cast = "Matt Damon, Christian Bale, Jon Bernthal", Synopsis = "Câu chuyện có thật về nhà thiết kế xe Carroll Shelby và tay đua kỳ cựu Ken Miles trong nỗ lực chế tạo chiếc xe Ford đánh bại đế chế Ferrari tại giải Le Mans 1966." },
        };

        var existingTitles = db.Movies.Select(m => m.Title).ToHashSet();
        var missingMovies = seedMovies.Where(m => !existingTitles.Contains(m.Title)).ToList();
        if (missingMovies.Count > 0)
        {
            db.Movies.AddRange(missingMovies);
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

        var dbRooms = db.Rooms.OrderBy(r => r.Id).ToList();
        if (dbRooms.Count > 0)
        {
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
                (0, "Avatar: Fire and Ash", M(9, 0), M(12, 15)),
                (1, "Zootopia 2", M(15, 0), M(16, 48)),
                (2, "Superman", M(16, 0), M(18, 10)),
                (3, "Jurassic World Rebirth", M(21, 30), M(23, 44)),
                (4, "Mission: Impossible – The Final Reckoning", M(18, 30), M(21, 19)),
                (0, "The Fantastic Four: First Steps", M(22, 0), M(24, 12)),
                (1, "Gladiator II", M(18, 0), M(20, 28)),
                (2, "Moana 2", M(9, 15), M(10, 55)),
            };

            var existingShowMovies = db.Showtimes.Select(s => s.MovieTitle).ToHashSet();
            bool addedShowtimes = false;
            foreach (var s in slots)
            {
                if (s.RoomIdx >= dbRooms.Count) continue;
                if (existingShowMovies.Contains(s.Movie) && db.Showtimes.Any()) continue;
                db.Showtimes.Add(new Showtime
                {
                    RoomId = dbRooms[s.RoomIdx].Id,
                    MovieId = Mid(s.Movie),
                    MovieTitle = s.Movie,
                    Date = "07/12/2026",
                    StartMinutes = s.Start,
                    EndMinutes = s.End,
                    CleanMinutes = 15,
                    Format = dbRooms[s.RoomIdx].Type == "IMAX" ? "IMAX" : "2D phụ đề",
                });
                addedShowtimes = true;
            }
            if (addedShowtimes) db.SaveChanges();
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
