using System;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class LoginView : UserControl
{
    public LoginView() : this(false) { }

    public LoginView(bool register)
    {
        InitializeComponent();
        TabLogin.Click += (_, _) => SetMode(false);
        BtnToLogin.Click += (_, _) => SetMode(false);
        TabRegister.Click += (_, _) => SetMode(true);
        BtnToRegister.Click += (_, _) => SetMode(true);

        BtnLogin.Click += (_, _) => DoLogin();
        LoginPass.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Enter) DoLogin(); };
        RegPass.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Enter) DoRegister(); };

        BtnGoogle.Click += (_, _) => Navigator.ShowGuest();
        DemoGuest.Click += (_, _) => Navigator.ShowGuest();
        DemoStaff.Click += (_, _) =>
        {
            using var db = new CineTixDbContext();
            var staff = db.Staffs.FirstOrDefault(s => s.Username == "nv.lan");
            Navigator.ShowStaff(Role.Staff, staff);
        };
        DemoAdmin.Click += (_, _) =>
        {
            using var db = new CineTixDbContext();
            var admin = db.Staffs.FirstOrDefault(s => s.Username == "admin");
            Navigator.ShowStaff(Role.Admin, admin);
        };

        BtnRegister.Click += (_, _) => DoRegister();
        SetMode(register);
    }

    private void SetMode(bool register)
    {
        LoginPanel.IsVisible = !register;
        RegisterPanel.IsVisible = register;
        Navigator.Activate(register ? TabRegister : TabLogin, TabLogin, TabRegister);
    }

    private void DoLogin()
    {
        var user = (LoginUser.Text ?? "").Trim().ToLowerInvariant();
        var userNoSpace = user.Replace(" ", "");
        var pass = LoginPass.Text ?? "";
        if (user.Length == 0 || string.IsNullOrEmpty(pass))
        {
            LoginError.Text = "Vui lòng nhập email/tên đăng nhập/SĐT và mật khẩu.";
            LoginError.IsVisible = true;
            return;
        }
        LoginError.IsVisible = false;

        using var db = new CineTixDbContext();
        var staff = db.Staffs.ToList().FirstOrDefault(s =>
            s.Email.ToLowerInvariant() == user
            || s.Username.ToLowerInvariant() == user
            || s.Phone.Replace(" ", "") == userNoSpace);
        if (staff != null)
        {
            if (staff.Status == "Đã khóa")
            {
                LoginError.Text = "Tài khoản nhân viên này đã bị khóa.";
                LoginError.IsVisible = true;
                return;
            }
            if (staff.Password != pass)
            {
                LoginError.Text = "Mật khẩu không chính xác.";
                LoginError.IsVisible = true;
                return;
            }
            var role = staff.Role is "Quản trị viên" or "Quản lý" ? Role.Admin : Role.Staff;
            Navigator.ShowStaff(role, staff);
            return;
        }

        var customer = db.Customers.ToList().FirstOrDefault(c =>
            c.Email.ToLowerInvariant() == user
            || c.Phone.Replace(" ", "") == userNoSpace);
        if (customer != null)
        {
            if (customer.Password != pass)
            {
                LoginError.Text = "Mật khẩu không chính xác.";
                LoginError.IsVisible = true;
                return;
            }
            Navigator.ShowGuest(customer: customer);
            return;
        }

        LoginError.Text = "Tài khoản không tồn tại hoặc mật khẩu không chính xác.";
        LoginError.IsVisible = true;
    }

    private void DoRegister()
    {
        var name = (RegName.Text ?? "").Trim();
        var phone = (RegPhone.Text ?? "").Trim();
        var phoneDigits = phone.Replace(" ", "").Replace(".", "").Replace("-", "");
        var email = (RegEmail.Text ?? "").Trim();
        var pass = RegPass.Text ?? "";

        bool emailOk = Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        bool passOk = pass.Length >= 8;
        bool phoneOk = Regex.IsMatch(phoneDigits, @"^\d{9,11}$");

        RegEmailError.IsVisible = !emailOk;
        RegPassError.IsVisible = !passOk;
        RegEmail.Classes.Set("err", !emailOk);
        RegPass.Classes.Set("err", !passOk);

        if (string.IsNullOrWhiteSpace(name) || !phoneOk)
        {
            RegError.Text = "Vui lòng nhập họ tên và số điện thoại hợp lệ (9-11 chữ số).";
            RegError.IsVisible = true;
            return;
        }
        if (RegAgree.IsChecked != true)
        {
            RegError.Text = "Bạn cần đồng ý với Điều khoản và Chính sách bảo mật.";
            RegError.IsVisible = true;
            return;
        }
        RegError.IsVisible = false;
        if (!emailOk || !passOk) return;

        using var db = new CineTixDbContext();
        bool dup = db.Customers.ToList().Any(c =>
            c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
            || c.Phone.Replace(" ", "") == phoneDigits);
        if (dup)
        {
            RegError.Text = "Email hoặc số điện thoại này đã được đăng ký.";
            RegError.IsVisible = true;
            return;
        }

        var customer = new Customer
        {
            Name = name,
            Phone = phone,
            Email = email,
            Password = pass,
            Tier = "Thường",
            Points = "0",
            Spend = "0đ",
            Joined = DateTime.Now.ToString("dd/MM/yyyy"),
            Tickets = "0",
        };
        db.Customers.Add(customer);
        db.ActivityLogs.Add(new ActivityLog { Text = $"Khách hàng mới đăng ký: {name}", When = "Vừa xong" });
        db.SaveChanges();

        Navigator.ShowGuest(customer: customer);
    }
}
