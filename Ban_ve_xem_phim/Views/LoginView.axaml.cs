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
        BtnGoogle.Click += (_, _) => Navigator.ShowGuest();
        DemoGuest.Click += (_, _) => Navigator.ShowGuest();
        DemoStaff.Click += (_, _) => Navigator.ShowStaff(Role.Staff);
        DemoAdmin.Click += (_, _) => Navigator.ShowStaff(Role.Admin);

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
        var pass = LoginPass.Text ?? "";
        if (user.Length == 0 || string.IsNullOrEmpty(pass))
        {
            LoginError.Text = "Vui lòng nhập email/số điện thoại và mật khẩu.";
            LoginError.IsVisible = true;
            return;
        }
        LoginError.IsVisible = false;

        using var db = new CineTixDbContext();
        var staff = db.Staffs.FirstOrDefault(s =>
            s.Email.ToLower() == user || s.Username.ToLower() == user || s.Phone.Replace(" ", "") == user.Replace(" ", ""));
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
            Navigator.ShowStaff(staff.Role == "Quản trị viên" || staff.Role == "Quản lý" ? Role.Admin : Role.Staff);
            return;
        }

        var customer = db.Customers.FirstOrDefault(c =>
            c.Email.ToLower() == user || c.Phone.Replace(" ", "") == user.Replace(" ", ""));
        if (customer != null)
        {
            if (customer.Password != pass)
            {
                LoginError.Text = "Mật khẩu không chính xác.";
                LoginError.IsVisible = true;
                return;
            }
            Navigator.ShowGuest();
            return;
        }

        // Demo fallback nếu chưa dùng tài khoản trong DB
        if (user.StartsWith("admin")) Navigator.ShowStaff(Role.Admin);
        else if (user.StartsWith("nv") || user.Contains("@cinetix.vn")) Navigator.ShowStaff(Role.Staff);
        else Navigator.ShowGuest();
    }

    private void DoRegister()
    {
        bool emailOk = Regex.IsMatch(RegEmail.Text ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        bool passOk = (RegPass.Text ?? "").Length >= 8;
        RegEmailError.IsVisible = !emailOk;
        RegPassError.IsVisible = !passOk;
        RegEmail.Classes.Set("err", !emailOk);
        RegPass.Classes.Set("err", !passOk);

        if (string.IsNullOrWhiteSpace(RegName.Text) || string.IsNullOrWhiteSpace(RegPhone.Text))
        {
            RegError.Text = "Vui lòng nhập họ tên và số điện thoại.";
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
        var email = RegEmail.Text!.Trim();
        if (!db.Customers.Any(c => c.Email.ToLower() == email.ToLower()))
        {
            db.Customers.Add(new Customer
            {
                Name = RegName.Text!.Trim(),
                Phone = RegPhone.Text!.Trim(),
                Email = email,
                Password = RegPass.Text!,
                Tier = "Thường",
                Points = "0",
                Spend = "0đ",
                Joined = DateTime.Now.ToString("dd/MM/yyyy"),
                Tickets = "0",
            });
            db.SaveChanges();
        }
        Navigator.ShowGuest();
    }
}
