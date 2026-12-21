# 🎬 CineTix – Ứng dụng quản lý & bán vé xem phim

> Bài tập cá nhân: **Xây dựng ứng dụng Desktop trong 3 buổi thực hành** – C# / Avalonia UI

| Thông tin | Chi tiết |
|---|---|
| **Tên ứng dụng** | CineTix – Bán vé xem phim |
| **Họ và tên** | Trần Minh Tú |
| **MSSV** | 6551071094 |
| **Công nghệ** | C# · .NET 10 · Avalonia UI 12 · Entity Framework Core · SQLite |
| **Repository** | https://github.com/Tutranchan/6551071094_TranMinhTu_BanVeXemPhim |

---

## 📖 Mô tả ngắn gọn

**CineTix** là ứng dụng desktop mô phỏng hệ thống bán vé của một rạp chiếu phim. Ứng dụng có **3 vai trò** với giao diện riêng:

- **Khách hàng (Guest):** xem danh sách phim đang chiếu / sắp chiếu, xem chi tiết phim, khuyến mãi, chọn suất – chọn ghế – áp mã giảm giá và đặt vé.
- **Nhân viên thu ngân (Staff):** bán vé tại quầy (POS), tra cứu / hoàn vé, quản lý khách hàng.
- **Quản trị viên (Admin):** quản lý toàn bộ phim, suất chiếu, phòng chiếu & sơ đồ ghế, vé, khách hàng, khuyến mãi, nhân viên và xem báo cáo – thống kê.

Toàn bộ dữ liệu được lưu trong cơ sở dữ liệu **SQLite** (`cinetix.db`) thông qua **Entity Framework Core**, nên dữ liệu **không bị mất khi tắt ứng dụng**. Lần chạy đầu tiên, ứng dụng tự tạo CSDL và nạp sẵn dữ liệu mẫu (20 phim kèm poster, phòng chiếu, suất chiếu, nhân viên, khách hàng, khuyến mãi…).

---

## ✅ Danh sách chức năng

### 1. Xác thực tài khoản
- [x] Đăng nhập bằng email / tên đăng nhập / số điện thoại, kiểm tra mật khẩu
- [x] Tự động điều hướng theo vai trò (Khách hàng / Nhân viên / Quản trị)
- [x] Chặn đăng nhập với tài khoản nhân viên đã bị khóa
- [x] Đăng ký tài khoản khách hàng (kiểm tra định dạng email, mật khẩu ≥ 8 ký tự, đồng ý điều khoản)
- [x] Nút đăng nhập nhanh (demo) cho từng vai trò

### 2. Giao diện khách hàng
- [x] Trang chủ: banner phim nổi bật, dải phim "đang thịnh hành" tự cuộn, bộ lọc *Đang chiếu / Sắp chiếu*
- [x] Mua vé nhanh (chọn phim – rạp – ngày – suất)
- [x] Xem chi tiết phim (poster, thể loại, thời lượng, độ tuổi, đạo diễn, diễn viên, nội dung)
- [x] Trang khuyến mãi và cửa sổ chi tiết khuyến mãi
- [x] Đặt vé: chọn ghế trên sơ đồ (ghế thường / VIP / ghế đôi), nhập mã giảm giá, tính tổng tiền → lưu vé vào CSDL

### 3. Nhân viên thu ngân
- [x] Bán vé tại quầy (POS): chọn phim, suất, ghế, phương thức thanh toán → xuất vé
- [x] Xem lịch suất chiếu
- [x] Tra cứu, lọc và hoàn / hủy vé
- [x] Xem danh sách khách hàng, hạng thành viên, điểm tích lũy

### 4. Quản trị viên
- [x] **Dashboard:** thống kê nhanh, biểu đồ doanh thu 7 ngày, phim bán chạy, suất chiếu sắp tới, hoạt động gần đây
- [x] **Quản lý phim:** thêm / xóa phim, tìm kiếm, lọc theo trạng thái
- [x] **Suất chiếu:** lịch dạng timeline theo phòng, thêm suất chiếu mới
- [x] **Phòng chiếu & ghế:** công cụ vẽ sơ đồ ghế (thường, VIP, ghế đôi, lối đi, bảo trì), lưu sơ đồ
- [x] **Quản lý vé, khách hàng, khuyến mãi** (tạo mã khuyến mãi mới)
- [x] **Nhân viên:** tạo tài khoản nhân viên, khóa / mở khóa tài khoản
- [x] **Báo cáo:** doanh thu, vé bán, bắp nước theo kỳ
- [x] **Tài khoản:** thông tin cá nhân, đổi mật khẩu
- [x] Ghi nhật ký hoạt động (ActivityLog) cho các thao tác quan trọng

### 5. Lưu trữ dữ liệu
- [x] SQLite + EF Core (`EnsureCreated` + seed dữ liệu mẫu ở lần chạy đầu)
- [x] File CSDL `cinetix.db` nằm cùng thư mục với file `.exe`

---

## 🔑 Tài khoản dùng thử

| Vai trò | Tên đăng nhập / Email | Mật khẩu |
|---|---|---|
| Quản trị viên | `admin` hoặc `admin@cinetix.vn` | `12345678` |
| Quản lý (quyền Admin) | `nv.hung` | `12345678` |
| Thu ngân | `nv.lan` | `12345678` |
| Tài khoản bị khóa | `nv.bao` | `12345678` |

> Khách hàng có thể tự đăng ký tài khoản mới hoặc bấm các nút đăng nhập nhanh **Khách / Nhân viên / Quản trị viên** ở màn hình đăng nhập.

---

## 🗂️ Cấu trúc thư mục

```
Ban_ve_xem_phim/
├── Ban_ve_xem_phim.slnx          # Solution
├── README.md
├── .gitignore                    # .gitignore chuẩn Visual Studio
└── Ban_ve_xem_phim/
    ├── Program.cs                # Điểm khởi chạy ứng dụng
    ├── App.axaml(.cs)            # Khởi tạo app, tạo & seed CSDL
    ├── MainWindow.axaml(.cs)     # Cửa sổ chính (chứa ContentControl host)
    ├── Navigator.cs              # Điều hướng giữa các màn hình + tiện ích
    ├── Assets/                   # Poster phim, banner
    ├── Controls/SeatMap.cs       # Control vẽ sơ đồ ghế
    ├── Data/
    │   ├── CineTixDbContext.cs   # DbContext EF Core (SQLite)
    │   └── DbSeeder.cs           # Dữ liệu mẫu
    ├── Models/                   # Các entity: Movie, Ticket, Staff, Customer, Room, Showtime...
    ├── Styles/AppStyles.axaml    # Theme / style dùng chung
    └── Views/                    # Các màn hình (Login, Home, Booking, POS, Movies, Rooms...)
```

---

## 🚀 Cài đặt & chạy

### Cách 1 – Chạy file .exe (không cần cài .NET)
1. Vào mục **[Releases](https://github.com/Tutranchan/6551071094_TranMinhTu_BanVeXemPhim/releases)** của repository.
2. Tải file `CineTix_v1.0_win-x64.zip` và giải nén.
3. Chạy `Ban_ve_xem_phim.exe`.

> Nên giải nén vào thư mục có quyền ghi (ví dụ: Desktop, Documents) vì CSDL `cinetix.db` được tạo cạnh file `.exe`.

### Cách 2 – Chạy từ mã nguồn
Yêu cầu: [.NET SDK 10](https://dotnet.microsoft.com/download) (hoặc Visual Studio 2026 / JetBrains Rider).

```bash
git clone https://github.com/Tutranchan/6551071094_TranMinhTu_BanVeXemPhim.git
cd 6551071094_TranMinhTu_BanVeXemPhim
dotnet run --project Ban_ve_xem_phim
```

### Tự đóng gói file .exe
```bash
dotnet publish Ban_ve_xem_phim/Ban_ve_xem_phim.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -o dist/CineTix
```
File thực thi nằm tại `dist/CineTix/Ban_ve_xem_phim.exe`.

---

## 🎥 Video demo

▶️ Link video demo: *(cập nhật link YouTube / Google Drive tại đây)*

## 📦 Bản phát hành

📥 File `.exe` đã đóng gói (.zip): xem mục **[Releases](https://github.com/Tutranchan/6551071094_TranMinhTu_BanVeXemPhim/releases)**

---

## 🤖 Sử dụng AI

Dự án có sử dụng công cụ AI để hỗ trợ trong quá trình lập trình. Sinh viên đã đọc hiểu và có thể giải thích toàn bộ mã nguồn.
