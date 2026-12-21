using System.Collections.Generic;

namespace Ban_ve_xem_phim.Models;

public static class MockData
{
    public static readonly List<Movie> Movies = new()
    {
        new() { Title = "Avengers: Doomsday", Genre = "Hành động", Duration = 165, Age = "T13", Release = "18/12/2026", Status = "Sắp chiếu", Rating = 8.9, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/avengers_doomsday.jpg", Director = "Anthony & Joe Russo", Cast = "Robert Downey Jr., Chris Hemsworth, Pedro Pascal", Synopsis = "Khi đa vũ trụ đứng trước bờ vực sụp đổ, biệt đội Avengers buộc phải tập hợp lại để đối đầu với Doctor Doom." },
        new() { Title = "Dune: Messiah", Genre = "Khoa học viễn tưởng", Duration = 172, Age = "T13", Release = "18/12/2026", Status = "Sắp chiếu", Rating = 8.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune_messiah.jpg", Director = "Denis Villeneuve", Cast = "Timothée Chalamet, Zendaya, Florence Pugh", Synopsis = "Mười hai năm sau khi lên ngôi Hoàng đế, Paul Atreides phải đối diện với cuộc thánh chiến mang tên mình lan khắp thiên hà." },
        new() { Title = "Supergirl: Woman of Tomorrow", Genre = "Hành động", Duration = 128, Age = "T13", Release = "26/06/2026", Status = "Sắp chiếu", Rating = 7.9, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/supergirl.jpg", Director = "Craig Gillespie", Cast = "Milly Alcock, Matthias Schoenaerts", Synopsis = "Kara Zor-El du hành xuyên qua những hành tinh khắc nghiệt cùng chú chó Krypto để tìm kiếm công lý." },
        new() { Title = "Toy Story 5", Genre = "Hoạt hình", Duration = 102, Age = "P", Release = "19/06/2026", Status = "Sắp chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/toy_story_5.jpg", Director = "Andrew Stanton", Cast = "Tom Hanks, Tim Allen", Synopsis = "Woody, Buzz Lightyear và nhóm đồ chơi đối mặt với thử thách thời đại công nghệ." },
        new() { Title = "The Mandalorian & Grogu", Genre = "Khoa học viễn tưởng", Duration = 135, Age = "T13", Release = "22/05/2026", Status = "Sắp chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/mandalorian_grogu.jpg", Director = "Jon Favreau", Cast = "Pedro Pascal, Sigourney Weaver", Synopsis = "Din Djarin cùng cậu bé Grogu bước vào nhiệm vụ bảo vệ nền Cộng hòa Mới khỏi tàn dư Đế Chế." },
        new() { Title = "Avatar: Fire and Ash", Genre = "Khoa học viễn tưởng", Duration = 195, Age = "T13", Release = "19/12/2025", Status = "Đang chiếu", Rating = 8.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/avatar_fire_and_ash.jpg", Director = "James Cameron", Cast = "Sam Worthington, Zoe Saldaña", Synopsis = "Gia tộc Sully chạm trán bộ tộc Tro Tàn đầy bí ẩn sống quanh vùng núi lửa Pandora." },
        new() { Title = "Zootopia 2", Genre = "Hoạt hình", Duration = 108, Age = "P", Release = "26/11/2025", Status = "Đang chiếu", Rating = 8.4, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/zootopia_2.jpg", Director = "Jared Bush, Byron Howard", Cast = "Ginnifer Goodwin, Jason Bateman", Synopsis = "Bộ đôi cảnh sát Judy Hopps và Nick Wilde tái xuất trong vụ án truy tìm loài bò sát bí ẩn." },
        new() { Title = "The Fantastic Four: First Steps", Genre = "Khoa học viễn tưởng", Duration = 132, Age = "T13", Release = "25/07/2025", Status = "Đang chiếu", Rating = 8.0, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/fantastic_four.jpg", Director = "Matt Shakman", Cast = "Pedro Pascal, Vanessa Kirby, Joseph Quinn", Synopsis = "Bộ Tứ Siêu Đẳng bảo vệ Trái Đất trước thực thể vũ trụ Galactus và Silver Surfer." },
        new() { Title = "Superman", Genre = "Hành động", Duration = 130, Age = "T13", Release = "11/07/2025", Status = "Đang chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/superman_2025.jpg", Director = "James Gunn", Cast = "David Corenswet, Rachel Brosnahan", Synopsis = "Clark Kent dung hòa di sản Krypton với cuộc sống phóng viên tại Metropolis." },
        new() { Title = "Jurassic World Rebirth", Genre = "Phiêu lưu", Duration = 134, Age = "T13", Release = "02/07/2025", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/jurassic_world_rebirth.jpg", Director = "Gareth Edwards", Cast = "Scarlett Johansson, Mahershala Ali", Synopsis = "Đội đặc nhiệm tiến vào vùng xích đạo biệt lập thu thập mẫu ADN khủng long." },
        new() { Title = "Mission: Impossible – The Final Reckoning", Genre = "Hành động", Duration = 169, Age = "T16", Release = "23/05/2025", Status = "Đang chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/mi_final_reckoning.jpg", Director = "Christopher McQuarrie", Cast = "Tom Cruise, Hayley Atwell", Synopsis = "Ethan Hunt chạy đua với thời gian để vô hiệu hóa trí tuệ nhân tạo Thực Thể." },
        new() { Title = "Moana 2", Genre = "Hoạt hình", Duration = 100, Age = "P", Release = "27/11/2024", Status = "Đang chiếu", Rating = 7.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/moana_2.jpg", Director = "David Derrick Jr.", Cast = "Auli'i Cravalho, Dwayne Johnson", Synopsis = "Moana cùng Maui dong buồm tiến vào vùng biển thất lạc của châu Đại Dương." },
        new() { Title = "Gladiator II", Genre = "Hành động", Duration = 148, Age = "T18", Release = "22/11/2024", Status = "Đang chiếu", Rating = 7.7, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/gladiator_2.jpg", Director = "Ridley Scott", Cast = "Paul Mescal, Pedro Pascal, Denzel Washington", Synopsis = "Lucius bước vào đấu trường Colosseum chiến đấu vì danh dự và tự do của thành Rome." },
        new() { Title = "Alien: Romulus", Genre = "Kinh dị", Duration = 119, Age = "T18", Release = "16/08/2024", Status = "Đang chiếu", Rating = 7.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/alien_romulus.jpg", Director = "Fede Álvarez", Cast = "Cailee Spaeny, David Jonsson", Synopsis = "Nhóm thực dân trẻ tuổi chạm trán sinh vật ngoài hành tinh đáng sợ trên trạm không gian bỏ hoang." },
        new() { Title = "Deadpool & Wolverine", Genre = "Hành động", Duration = 128, Age = "T18", Release = "26/07/2024", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/deadpool_wolverine.jpg", Director = "Shawn Levy", Cast = "Ryan Reynolds, Hugh Jackman", Synopsis = "Wade Wilson hợp tác bất đắc dĩ với Wolverine trong hành trình xuyên đa vũ trụ." },
        new() { Title = "Inside Out 2", Genre = "Hoạt hình", Duration = 96, Age = "P", Release = "14/06/2024", Status = "Đang chiếu", Rating = 7.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/inside_out_2.jpg", Director = "Kelsey Mann", Cast = "Amy Poehler, Maya Hawke", Synopsis = "Riley bước vào tuổi dậy thì với sự xuất hiện của Lo Âu, Ganh Tị và Xấu Hổ." },
        new() { Title = "Dune: Part Two", Genre = "Khoa học viễn tưởng", Duration = 166, Age = "T13", Release = "01/03/2024", Status = "Đang chiếu", Rating = 8.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune2.jpg", Director = "Denis Villeneuve", Cast = "Timothée Chalamet, Zendaya", Synopsis = "Paul Atreides hợp lực cùng Chani và tộc người Fremen trên hành trình trả thù và định đoạt vận mệnh." },
        new() { Title = "Oppenheimer", Genre = "Tâm lý", Duration = 180, Age = "T16", Release = "21/07/2023", Status = "Ngừng chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/oppenheimer.jpg", Director = "Christopher Nolan", Cast = "Cillian Murphy, Emily Blunt", Synopsis = "Chân dung nhà vật lý J. Robert Oppenheimer và Dự án Manhattan." },
        new() { Title = "Top Gun: Maverick", Genre = "Hành động", Duration = 130, Age = "T13", Release = "27/05/2022", Status = "Ngừng chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/top_gun_maverick.jpg", Director = "Joseph Kosinski", Cast = "Tom Cruise, Miles Teller", Synopsis = "Phi công huyền thoại Maverick trở lại huấn luyện thế hệ phi công ưu tú." },
        new() { Title = "Ford v Ferrari", Genre = "Thể thao", Duration = 152, Age = "T13", Release = "15/11/2019", Status = "Ngừng chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/ford_v_ferrari.jpg", Director = "James Mangold", Cast = "Matt Damon, Christian Bale", Synopsis = "Câu chuyện chế tạo chiếc xe Ford đánh bại đế chế Ferrari tại giải Le Mans 1966." },
    };

    public static readonly List<Staff> Staffs = new()
    {
        new() { Name = "Trần Thị Lan", Email = "lan.tran@cinetix.vn", Code = "NV001", Role = "Thu ngân", Shift = "Ca sáng", Phone = "0901 234 567" },
        new() { Name = "Lê Văn Hùng", Email = "hung.le@cinetix.vn", Code = "NV002", Role = "Quản lý", Shift = "Ca hành chính", Phone = "0902 345 678" },
        new() { Name = "Phạm Minh Châu", Email = "chau.pham@cinetix.vn", Code = "NV003", Role = "Thu ngân", Shift = "Ca chiều", Phone = "0903 456 789" },
        new() { Name = "Võ Quốc Bảo", Email = "bao.vo@cinetix.vn", Code = "NV004", Role = "Soát vé", Shift = "Ca tối", Phone = "0904 567 890", Status = "Đã khóa" },
        new() { Name = "Đặng Thu Hà", Email = "ha.dang@cinetix.vn", Code = "NV005", Role = "Thu ngân", Shift = "Ca tối", Phone = "0905 678 901" },
        new() { Name = "Ngô Thanh Tùng", Email = "tung.ngo@cinetix.vn", Code = "NV006", Role = "Soát vé", Shift = "Ca sáng", Phone = "0906 789 012" },
    };

    public static readonly List<Ticket> Tickets = new()
    {
        new() { Code = "V0234", Movie = "Hành Tinh Bóng Tối", Show = "19:30 - P02", Seats = "D6, D7", Customer = "Nguyễn Thị Mai", Phone = "0912 345 678", TotalAmount = 180_000, Channel = "Quầy", Status = "Đã thanh toán" },
        new() { Code = "V0233", Movie = "Đại Chiến Vũ Trụ", Show = "20:00 - P01", Seats = "B3", Customer = "Lê Quang Huy", Phone = "0933 222 111", TotalAmount = 90_000, Channel = "Online", Status = "Đã sử dụng" },
        new() { Code = "V0232", Movie = "Hành Tinh Bóng Tối", Show = "19:30 - P02", Seats = "C5", Customer = "Khách lẻ", Phone = "-", TotalAmount = 90_000, Channel = "Quầy", Status = "Chờ thanh toán" },
        new() { Code = "V0231", Movie = "Mùa Hè Cuối Cùng", Show = "20:15 - P04", Seats = "F8", Customer = "Trần Minh", Phone = "0977 888 999", TotalAmount = 80_000, Channel = "Online", Status = "Đã hủy" },
        new() { Code = "V0230", Movie = "Truy Lùng Bóng Ma", Show = "21:00 - P03", Seats = "G1, G2", Customer = "Hoàng Anh", Phone = "0988 111 222", TotalAmount = 170_000, Channel = "Online", Status = "Đã thanh toán" },
        new() { Code = "V0229", Movie = "Đại Chiến Vũ Trụ", Show = "20:00 - P01", Seats = "E4", Customer = "Phạm Thảo", Phone = "0909 555 666", TotalAmount = 90_000, Channel = "Quầy", Status = "Đã thanh toán" },
    };

    public static readonly List<Customer> Customers = new()
    {
        new() { Name = "Nguyễn Thị Mai", Email = "mai.nt@gmail.com", Phone = "0912 345 678", Tier = "Vàng", Points = "1.240", Spend = "12.400.000đ", Joined = "15/03/2025", Tickets = "58" },
        new() { Name = "Lê Quang Huy", Email = "huy.lq@gmail.com", Phone = "0933 222 111", Tier = "Bạc", Points = "620", Spend = "6.200.000đ", Joined = "02/07/2025", Tickets = "31" },
        new() { Name = "Trần Minh", Email = "minh.t@gmail.com", Phone = "0977 888 999", Tier = "Thường", Points = "120", Spend = "1.200.000đ", Joined = "11/01/2026", Tickets = "7" },
        new() { Name = "Hoàng Anh", Email = "anh.h@gmail.com", Phone = "0988 111 222", Tier = "Bạc", Points = "540", Spend = "5.400.000đ", Joined = "20/09/2025", Tickets = "26" },
        new() { Name = "Phạm Thảo", Email = "thao.p@gmail.com", Phone = "0909 555 666", Tier = "Thường", Points = "80", Spend = "800.000đ", Joined = "05/05/2026", Tickets = "4" },
    };

    public static readonly List<HistoryItem> History = new()
    {
        new("Dune: Part Two", "07/12/2026", "180.000đ"),
        new("Deadpool & Wolverine", "20/11/2026", "90.000đ"),
        new("Top Gun: Maverick", "02/11/2026", "160.000đ"),
    };

    public static readonly List<Promo> Promos = new()
    {
        new() { Name = "Thứ Tư vui vẻ", Status = "Đang chạy", Code = "WED60", Desc = "Đồng giá 60.000đ", Period = "01/12 - 31/12" },
        new() { Name = "Combo bắp nước", Status = "Đang chạy", Code = "COMBO20", Desc = "Giảm 20% bắp nước", Period = "01/12 - 15/12" },
        new() { Name = "Thành viên mới", Status = "Đang chạy", Code = "NEWMEM", Desc = "Tặng 1 vé 2D", Period = "Không giới hạn" },
        new() { Name = "Tết 2027", Status = "Sắp diễn ra", Code = "TET27", Desc = "Giảm 30.000đ / vé", Period = "20/01 - 10/02" },
        new() { Name = "Sinh viên", Status = "Đang chạy", Code = "HSSV", Desc = "Giảm 15% vé", Period = "01/12 - 31/12" },
        new() { Name = "Black Friday", Status = "Hết hạn", Code = "BF2026", Desc = "Giảm 40%", Period = "25/11 - 30/11" },
    };

    public static readonly List<Promotion> HomePromos = new()
    {
        new("Thứ Tư vui vẻ", "Đồng giá vé 60.000đ", "Hạn dùng: 31/12/2026", ""),
        new("Combo bắp nước", "Giảm 20% khi mua kèm vé", "Hạn dùng: 31/12/2026", ""),
        new("Thành viên mới", "Tặng 1 vé 2D khi đăng ký", "Hạn dùng: 31/12/2026", ""),
    };

    public static readonly List<Room> Rooms = new()
    {
        new() { Name = "Phòng 01", Type = "2D", Seats = 100, Status = "Mở" },
        new() { Name = "Phòng 02", Type = "IMAX", Seats = 120, Status = "Mở" },
        new() { Name = "Phòng 03", Type = "3D", Seats = 90, Status = "Bảo trì" },
        new() { Name = "Phòng 04", Type = "2D", Seats = 80, Status = "Mở" },
        new() { Name = "Phòng 05", Type = "4DX", Seats = 60, Status = "Tắt" },
    };

    public static readonly List<Showing> UpcomingShows = new()
    {
        new() { Movie = "Hành Tinh Bóng Tối", Age = "T13", Room = "P02", Time = "19:30", Sold = "42/120", Status = "Sắp chiếu" },
        new() { Movie = "Đại Chiến Vũ Trụ", Age = "T16", Room = "P01", Time = "20:00", Sold = "88/100", Status = "Sắp chiếu" },
        new() { Movie = "Mùa Hè Cuối Cùng", Age = "P", Room = "P04", Time = "20:15", Sold = "15/80", Status = "Đang mở bán" },
        new() { Movie = "Truy Lùng Bóng Ma", Age = "T18", Room = "P03", Time = "21:00", Sold = "60/90", Status = "Đang mở bán" },
        new() { Movie = "Cuộc Phiêu Lưu Của Mèo", Age = "K", Room = "P05", Time = "21:30", Sold = "5/60", Status = "Đang mở bán" },
    };

    public static readonly List<ActivityItem> Activities = new()
    {
        new("Thu ngân Lan bán 2 vé", "2 phút trước"),
        new("Khách Minh hủy vé V0231", "10 phút trước"),
        new("Admin thêm phim mới", "1 giờ trước"),
        new("Khuyến mãi TET26 sắp hết hạn", "2 giờ trước"),
        new("Phòng 03 bảo trì ghế D5", "Hôm qua"),
    };

    public static readonly List<RankItem> TopMovies = new()
    {
        new("Dune: Part Two", "360 vé", 1.0),
        new("Deadpool & Wolverine", "288 vé", 0.8),
        new("Top Gun: Maverick", "220 vé", 0.61),
        new("Alien: Romulus", "160 vé", 0.44),
        new("Inside Out 2", "120 vé", 0.33),
    };

    public static readonly List<BarItem> Revenue7 = new()
    {
        new("T2", 110, "32tr"), new("T3", 130, "38tr"), new("T4", 170, "52tr"), new("T5", 120, "35tr"),
        new("T6", 190, "60tr"), new("T7", 230, "72tr"), new("CN", 160, "48tr"),
    };

    public static List<BarItem> RevenueDaily()
    {
        var list = new List<BarItem>();
        var rnd = new System.Random(3);
        for (int d = 1; d <= 30; d++)
            list.Add(new BarItem(d % 5 == 0 || d == 1 ? d.ToString("00") : "", 60 + rnd.Next(0, 140), ""));
        return list;
    }

    public static readonly List<BarItem> MovieRevenue = new()
    {
        new("Dune 2", 220, "380"), new("Deadpool", 180, "310"), new("Top Gun", 130, "220"),
        new("Alien", 100, "170"), new("Inside Out", 80, "130"), new("Oppenheimer", 60, "95"),
    };

    public static readonly List<RankItem> StaffRank = new()
    {
        new("Trần Thị Lan", "312 vé", 1.0), new("Phạm Minh Châu", "287 vé", 0.92),
        new("Đặng Thu Hà", "254 vé", 0.81), new("Ngô Thanh Tùng", "201 vé", 0.64), new("Lê Văn Hùng", "176 vé", 0.56),
    };
}
