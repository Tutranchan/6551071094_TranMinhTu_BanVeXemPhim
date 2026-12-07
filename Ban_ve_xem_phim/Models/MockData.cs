using System.Collections.Generic;

namespace Ban_ve_xem_phim.Models;

public static class MockData
{
    public static readonly List<Movie> Movies = new()
    {
        new() { Title = "Dune: Part Two", Genre = "Khoa học viễn tưởng", Duration = 166, Age = "T13", Release = "01/03/2024", Status = "Đang chiếu", Rating = 8.5, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/dune2.jpg" },
        new() { Title = "Top Gun: Maverick", Genre = "Hành động", Duration = 130, Age = "T13", Release = "27/05/2022", Status = "Đang chiếu", Rating = 8.2, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/top_gun_maverick.jpg" },
        new() { Title = "Alien: Romulus", Genre = "Kinh dị", Duration = 119, Age = "T18", Release = "16/08/2024", Status = "Sắp chiếu", Rating = 7.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/alien_romulus.jpg" },
        new() { Title = "Deadpool & Wolverine", Genre = "Hành động", Duration = 128, Age = "T18", Release = "26/07/2024", Status = "Đang chiếu", Rating = 7.8, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/deadpool_wolverine.jpg" },
        new() { Title = "Inside Out 2", Genre = "Hoạt hình", Duration = 96, Age = "P", Release = "14/06/2024", Status = "Đang chiếu", Rating = 7.6, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/inside_out_2.jpg" },
        new() { Title = "Oppenheimer", Genre = "Tâm lý", Duration = 180, Age = "T16", Release = "21/07/2023", Status = "Sắp chiếu", Rating = 8.3, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/oppenheimer.jpg" },
        new() { Title = "Ford v Ferrari", Genre = "Thể thao", Duration = 152, Age = "T13", Release = "15/11/2019", Status = "Ngừng chiếu", Rating = 8.1, Poster = "avares://Ban_ve_xem_phim/Assets/Posters/ford_v_ferrari.jpg" },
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
        new() { Code = "V0234", Movie = "Hành Tinh Bóng Tối", Show = "19:30 - P02", Seats = "D6, D7", Customer = "Nguyễn Thị Mai", Phone = "0912 345 678", Price = "180.000đ", Channel = "Quầy", Status = "Đã thanh toán" },
        new() { Code = "V0233", Movie = "Đại Chiến Vũ Trụ", Show = "20:00 - P01", Seats = "B3", Customer = "Lê Quang Huy", Phone = "0933 222 111", Price = "90.000đ", Channel = "Online", Status = "Đã sử dụng" },
        new() { Code = "V0232", Movie = "Hành Tinh Bóng Tối", Show = "19:30 - P02", Seats = "C5", Customer = "Khách lẻ", Phone = "-", Price = "90.000đ", Channel = "Quầy", Status = "Chờ thanh toán" },
        new() { Code = "V0231", Movie = "Mùa Hè Cuối Cùng", Show = "20:15 - P04", Seats = "F8", Customer = "Trần Minh", Phone = "0977 888 999", Price = "80.000đ", Channel = "Online", Status = "Đã hủy" },
        new() { Code = "V0230", Movie = "Truy Lùng Bóng Ma", Show = "21:00 - P03", Seats = "G1, G2", Customer = "Hoàng Anh", Phone = "0988 111 222", Price = "170.000đ", Channel = "Online", Status = "Đã thanh toán" },
        new() { Code = "V0229", Movie = "Đại Chiến Vũ Trụ", Show = "20:00 - P01", Seats = "E4", Customer = "Phạm Thảo", Phone = "0909 555 666", Price = "90.000đ", Channel = "Quầy", Status = "Đã thanh toán" },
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
