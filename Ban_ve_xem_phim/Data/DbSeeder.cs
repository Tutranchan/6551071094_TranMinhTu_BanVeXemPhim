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
                // Kiểm tra schema mới nhất (cột/bảng mới). Nếu DB cũ thiếu => ném lỗi => tạo lại DB.
                _ = db.Movies.Select(m => new { m.Poster, m.Synopsis, m.Director, m.Cast }).FirstOrDefault();
                _ = db.Holidays.Any();
                _ = db.Tickets.Select(t => new { t.ShowtimeId, t.TotalAmount, t.SeatCount, t.ShowDate }).FirstOrDefault();
                _ = db.Showtimes.Select(s => new { s.Date, s.CouplePrice }).FirstOrDefault();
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
            new() { Title = "Wicked: For Good", Genre = "Nhạc kịch", Duration = 145, Age = "P", Release = "21/11/2025", Status = "Đang chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/wicked_for_good.jpg", Director = "Jon M. Chu", Cast = "Cynthia Erivo, Ariana Grande, Jonathan Bailey", Synopsis = "Phần kết tráng lệ của câu chuyện xứ Oz khi Elphaba và Glinda đối mặt với định mệnh và tình bạn vĩnh cửu." },
            new() { Title = "Now You See Me: Now You Don't", Genre = "Giật gân", Duration = 122, Age = "T13", Release = "14/11/2025", Status = "Đang chiếu", Rating = 7.7, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/now_you_see_me_3.jpg", Director = "Ruben Fleischer", Cast = "Jesse Eisenberg, Woody Harrelson, Isla Fisher", Synopsis = "Nhóm ảo thuật gia Tứ Kỵ Sĩ tái xuất cùng thế hệ trẻ trong phi vụ trộm kim cương táo bạo nhất lịch sử." },
            new() { Title = "Predator: Badlands", Genre = "Khoa học viễn tưởng", Duration = 118, Age = "T18", Release = "07/11/2025", Status = "Đang chiếu", Rating = 7.9, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/predator_badlands.jpg", Director = "Dan Trachtenberg", Cast = "Elle Fanning", Synopsis = "Một chiến binh Predator trẻ tuổi bị lưu đày phải hợp tác với người máy trên hành tinh khắc nghiệt để chứng tỏ bản lĩnh." },
            new() { Title = "The Batman: Part II", Genre = "Hành động", Duration = 160, Age = "T16", Release = "02/10/2026", Status = "Sắp chiếu", Rating = 8.7, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/the_batman_part_2.jpg", Director = "Matt Reeves", Cast = "Robert Pattinson, Colin Farrell, Zoë Kravitz", Synopsis = "Bruce Wayne tiếp tục điều tra mạng lưới tội phạm ngầm tại Gotham sau trận đại hồng thủy." },
            new() { Title = "Spider-Man: Brand New Day", Genre = "Hành động", Duration = 140, Age = "T13", Release = "31/07/2026", Status = "Sắp chiếu", Rating = 8.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/spider_man_brand_new_day.jpg", Director = "Destin Daniel Cretton", Cast = "Tom Holland, Zendaya", Synopsis = "Peter Parker bắt đầu chương mới của cuộc đời siêu anh hùng đơn độc giữa lòng New York." },
        };

        var existingMovies = db.Movies.ToList();
        var existingTitles = existingMovies.Select(m => m.Title).ToHashSet();
        var missingMovies = seedMovies.Where(m => !existingTitles.Contains(m.Title)).ToList();
        bool changed = false;
        foreach (var sm in seedMovies)
        {
            var ex = existingMovies.FirstOrDefault(m => m.Title == sm.Title && string.IsNullOrEmpty(m.Poster));
            if (ex != null) { ex.Poster = sm.Poster; changed = true; }
        }
        if (missingMovies.Count > 0)
        {
            db.Movies.AddRange(missingMovies);
            changed = true;
        }
        if (changed) db.SaveChanges();


        SeedRooms(db);
        SeedHolidays(db);
        SeedPeopleAndPromos(db);
        // Luôn đảm bảo có lịch chiếu cho 14 ngày trước (lịch sử doanh thu) và 6 ngày tới.
        EnsureShowtimes(db, DateTime.Today.AddDays(-14), DateTime.Today.AddDays(6));
        SeedActivity(db);
    }

    // ===================== PHÒNG CHIẾU =====================
    private static void SeedRooms(CineTixDbContext db)
    {
        if (db.Rooms.Any()) return;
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
            foreach (var s in layout.SelectMany(r => r))
            {
                db.RoomSeats.Add(new RoomSeat
                {
                    RoomId = room.Id, Row = s.Row, Col = s.Col, Label = s.Label,
                    Type = s.Type == SeatType.Sold ? SeatType.Normal : s.Type,
                });
            }
            room.Seats = Services.SeatService.Capacity(layout.SelectMany(r => r).Select(x =>
                new Seat { Label = x.Label, Type = x.Type == SeatType.Sold ? SeatType.Normal : x.Type }));
        }
        db.SaveChanges();
    }

    // ===================== NGÀY LỄ =====================
    private static void SeedHolidays(CineTixDbContext db)
    {
        if (db.Holidays.Any()) return;
        var list = new Dictionary<DateTime, Holiday>();
        void Add(int y, int m, int d, string name, int percent)
        {
            var date = new DateTime(y, m, d);
            list.TryAdd(date, new Holiday { Date = date, Name = name, SurchargePercent = percent });
        }

        // Ngày lễ dương lịch cố định cho năm nay và năm sau
        foreach (var y in new[] { DateTime.Today.Year, DateTime.Today.Year + 1 })
        {
            Add(y, 1, 1, "Tết Dương lịch", 20);
            Add(y, 2, 14, "Lễ Tình nhân", 10);
            Add(y, 4, 30, "Giải phóng miền Nam", 20);
            Add(y, 5, 1, "Quốc tế Lao động", 20);
            Add(y, 9, 2, "Quốc khánh", 20);
            Add(y, 12, 24, "Đêm Giáng sinh", 15);
            Add(y, 12, 25, "Lễ Giáng sinh", 15);
            Add(y, 12, 31, "Đêm Giao thừa", 15);
        }
        // Ngày lễ âm lịch (đã quy đổi sang dương lịch)
        for (int d = 16; d <= 20; d++) Add(2026, 2, d, "Tết Nguyên Đán 2026", 30);
        Add(2026, 4, 26, "Giỗ Tổ Hùng Vương", 20);
        for (int d = 5; d <= 9; d++) Add(2027, 2, d, "Tết Nguyên Đán 2027", 30);

        db.Holidays.AddRange(list.Values.OrderBy(h => h.Date));
        db.SaveChanges();
    }

    // ===================== NHÂN VIÊN / KHÁCH / KHUYẾN MÃI =====================
    private static void SeedPeopleAndPromos(CineTixDbContext db)
    {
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
    }

    private static void SeedActivity(CineTixDbContext db)
    {
        if (db.ActivityLogs.Any()) return;
        db.ActivityLogs.AddRange(
            new ActivityLog { Text = "Thu ngân Lan bán 2 vé Dune: Part Two", When = "2 phút trước" },
            new ActivityLog { Text = "Admin thêm ngày lễ Giáng sinh (+15%)", When = "1 giờ trước" },
            new ActivityLog { Text = "Phòng 03 bảo trì ghế D5", When = "Hôm qua" }
        );
        db.SaveChanges();
    }

    // ===================== SUẤT CHIẾU + VÉ MẪU =====================

    /// <summary>Lịch chiếu mẫu mỗi ngày: (chỉ số phòng, tên phim, giờ bắt đầu).</summary>
    private static readonly (int RoomIdx, string Movie, int Start)[] DailyTemplate =
    {
        (0, "Avatar: Fire and Ash", M(9, 0)),
        (0, "Deadpool & Wolverine", M(12, 45)),
        (0, "Zootopia 2", M(15, 15)),
        (0, "Alien: Romulus", M(17, 45)),
        (0, "Superman", M(20, 15)),
        (1, "Dune: Part Two", M(9, 30)),
        (1, "Mission: Impossible – The Final Reckoning", M(12, 45)),
        (1, "Avatar: Fire and Ash", M(16, 0)),
        (1, "Dune: Part Two", M(19, 45)),
        (3, "Inside Out 2", M(9, 0)),
        (3, "Moana 2", M(11, 0)),
        (3, "The Fantastic Four: First Steps", M(13, 15)),
        (3, "Jurassic World Rebirth", M(16, 0)),
        (3, "Gladiator II", M(19, 0)),
        (3, "Deadpool & Wolverine", M(21, 45)),
        (2, "Wicked: For Good", M(10, 0)),
        (2, "Now You See Me: Now You Don't", M(14, 0)),
        (2, "Predator: Badlands", M(18, 0)),
    };

    /// <summary>Bảng giá mặc định theo loại phòng: (ghế thường, VIP, ghế đôi).</summary>
    public static (long Normal, long Vip, long Couple) DefaultPrices(string roomType) => roomType switch
    {
        "IMAX" => (120_000, 150_000, 300_000),
        "3D" => (100_000, 125_000, 220_000),
        "4DX" => (150_000, 180_000, 340_000),
        _ => (90_000, 110_000, 200_000),
    };

    private static void EnsureShowtimes(CineTixDbContext db, DateTime from, DateTime to)
    {
        var rooms = db.Rooms.OrderBy(r => r.Id).ToList();
        if (rooms.Count == 0) return;
        var movies = db.Movies.ToList();
        var holidays = db.Holidays.ToList();
        var customers = db.Customers.ToList();
        var layouts = rooms.ToDictionary(r => r.Id, r => Services.SeatService.LoadRoomLayout(db, r.Id));
        var existingDays = db.Showtimes.Select(s => s.Date).Distinct().ToList().Select(d => d.Date).ToHashSet();
        int nextTicket = (db.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;

        for (var day = from.Date; day <= to.Date; day = day.AddDays(1))
        {
            if (existingDays.Contains(day)) continue;

            var created = new List<Showtime>();
            foreach (var (roomIdx, title, start) in DailyTemplate)
            {
                if (roomIdx >= rooms.Count) continue;
                var movie = movies.FirstOrDefault(m => m.Title == title);
                if (movie == null) continue;
                var room = rooms[roomIdx];
                var (n, v, c) = DefaultPrices(room.Type);
                created.Add(new Showtime
                {
                    RoomId = room.Id, MovieId = movie.Id, MovieTitle = movie.Title, Date = day,
                    StartMinutes = start, EndMinutes = start + movie.Duration, CleanMinutes = 15,
                    Format = room.Type == "IMAX" ? "IMAX phụ đề" : "2D phụ đề",
                    NormalPrice = n, VipPrice = v, CouplePrice = c,
                });
            }
            db.Showtimes.AddRange(created);
            db.SaveChanges(); // để có Id suất chiếu

            var rnd = new Random(day.Year * 1000 + day.DayOfYear);
            var holiday = Services.PricingService.FindHoliday(holidays, day);
            foreach (var st in created)
            {
                var room = rooms.First(r => r.Id == st.RoomId);
                db.Tickets.AddRange(FakeTickets(st, room, layouts[st.RoomId], holiday, customers, rnd, ref nextTicket));
            }
            db.SaveChanges();
        }
    }

    /// <summary>Sinh vé mẫu cho một suất chiếu (để có dữ liệu ghế đã bán và doanh thu).</summary>
    private static List<Ticket> FakeTickets(Showtime st, Room room, List<List<Seat>> layout, Holiday? holiday,
        List<Customer> customers, Random rnd, ref int next)
    {
        var result = new List<Ticket>();
        bool past = st.StartAt < DateTime.Now;
        double daysAhead = Math.Max(0, (st.Date - DateTime.Today).TotalDays);
        double fill = past ? 0.2 + rnd.NextDouble() * 0.4 : 0.03 + rnd.NextDouble() * Math.Max(0.05, 0.3 - daysAhead * 0.04);
        if (holiday != null) fill = Math.Min(0.85, fill + 0.15);

        int capacity = Services.SeatService.Capacity(layout.SelectMany(r => r));
        int target = (int)(capacity * fill);
        var taken = new HashSet<string>();
        int people = 0, guard = 0;

        while (people < target && guard++ < 400)
        {
            var row = layout[rnd.Next(layout.Count)];
            bool coupleRow = row[0].Label.Contains('-');
            int size = coupleRow ? 1 : rnd.Next(1, 5);
            var seats = row.Skip(rnd.Next(row.Count)).Take(size)
                .Where(s => s.Selectable && !taken.Contains(s.Label)).ToList();
            if (seats.Count == 0) continue;

            string status = rnd.NextDouble() < 0.05 ? TicketStatus.Cancelled : past ? TicketStatus.Used : TicketStatus.Paid;
            var q = Services.PricingService.Quote(st, seats, holiday);
            if (status != TicketStatus.Cancelled)
            {
                foreach (var s in seats) taken.Add(s.Label);
                people += q.People;
            }

            long food = rnd.Next(3) * 79_000 + rnd.Next(2) * 15_000;
            bool online = rnd.NextDouble() < 0.5;
            var cust = customers.Count > 0 && rnd.NextDouble() < 0.3 ? customers[rnd.Next(customers.Count)] : null;
            var createdAt = st.StartAt.AddMinutes(-rnd.Next(10, 60 * 48));
            if (createdAt > DateTime.Now) createdAt = DateTime.Now.AddMinutes(-rnd.Next(5, 300));

            result.Add(new Ticket
            {
                Code = $"V{next++:00000}",
                ShowtimeId = st.Id,
                Movie = st.MovieTitle,
                Room = room.Name,
                ShowDate = st.Date,
                Show = $"{st.StartText} - {room.Name}",
                Seats = string.Join(", ", seats.Select(s => s.Label)),
                SeatDetail = string.Join(", ", seats.Select(s => $"{s.Label} ({Services.PricingService.TypeName(s.Type)})")),
                SeatCount = q.People,
                Customer = cust?.Name ?? (online ? "Khách Online" : "Khách lẻ"),
                Phone = cust?.Phone ?? "-",
                TicketAmount = q.TicketAmount,
                HolidaySurcharge = q.HolidaySurcharge,
                HolidayName = holiday?.Name ?? "",
                FoodAmount = food,
                TotalAmount = q.TicketAmount + food,
                Channel = online ? "Online" : "Quầy",
                PaymentMethod = online ? "Online" : (rnd.Next(3) switch { 0 => "Tiền mặt", 1 => "Thẻ", _ => "QR" }),
                Status = status,
                Cashier = online ? "" : "Trần Thị Lan",
                CreatedAt = createdAt,
            });
        }
        return result;
    }
}
