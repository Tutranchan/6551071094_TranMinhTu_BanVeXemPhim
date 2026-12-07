using System;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Ban_ve_xem_phim.Data;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class CreateStaffView : UserControl
{
    public CreateStaffView()
    {
        InitializeComponent();
        FRole.ItemsSource = new[] { "Thu ngân", "Soát vé", "Quản lý" }; FRole.SelectedIndex = 0;
        FShift.ItemsSource = new[] { "Ca sáng (08:00 - 16:00)", "Ca chiều (16:00 - 24:00)", "Ca tối (18:00 - 02:00)", "Ca hành chính" }; FShift.SelectedIndex = 0;
        using (var db = new CineTixDbContext())
        {
            FCode.Text = $"NV{db.Staffs.Count() + 1:000} (tự sinh)";
        }
        FRole.SelectionChanged += (_, _) => ApplyDefaults();
        ApplyDefaults();

        BtnGen.Click += (_, _) => FPass.Text = "Cine@" + Random.Shared.Next(1000, 9999);
        BtnCrumb.Click += (_, _) => Back();
        BtnCancel.Click += (_, _) => Back();
        BtnSave.Click += (_, _) => Save();
    }

    private void Back() => StaffShell.Current?.Open("staff");

    private void ApplyDefaults()
    {
        bool[] p = (FRole.SelectedItem as string) switch
        {
            "Quản lý" => new[] { true, true, true, true, true, true, true, true, false },
            "Soát vé" => new[] { false, true, true, false, false, false, false, false, false },
            _ => new[] { true, true, true, true, false, false, false, false, false },
        };
        var boxes = new[] { P0, P1, P2, P3, P4, P5, P6, P7, P8 };
        for (int i = 0; i < boxes.Length; i++) boxes[i].IsChecked = p[i];
    }

    private void Save()
    {
        bool name = !string.IsNullOrWhiteSpace(FName.Text);
        bool phone = Regex.IsMatch((FPhone.Text ?? "").Replace(" ", ""), @"^0\d{9}$");
        bool email = Regex.IsMatch(FEmail.Text ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        bool user = !string.IsNullOrWhiteSpace(FUser.Text);
        bool pass = (FPass.Text ?? "").Length >= 8;
        void Mark(TextBox b, TextBlock err, bool ok) { err.IsVisible = !ok; b.Classes.Set("err", !ok); }
        Mark(FName, NameErr, name); Mark(FPhone, PhoneErr, phone); Mark(FEmail, EmailErr, email);
        Mark(FUser, UserErr, user); Mark(FPass, PassErr, pass);
        if (!(name && phone && email && user && pass)) return;

        var shift = (FShift.SelectedItem as string ?? "").Split(' ');
        using var db = new CineTixDbContext();
        db.Staffs.Add(new Staff
        {
            Name = FName.Text!.Trim(),
            Email = FEmail.Text!.Trim(),
            Username = FUser.Text!.Trim(),
            Password = FPass.Text!,
            Code = FCode.Text!.Split(' ')[0],
            Role = FRole.SelectedItem as string ?? "Thu ngân",
            Shift = shift.Length >= 2 ? $"{shift[0]} {shift[1]}" : "Ca sáng",
            Phone = FPhone.Text!.Trim(),
        });
        db.ActivityLogs.Add(new ActivityLog { Text = $"Tạo tài khoản nhân viên {FName.Text!.Trim()}", When = "Vừa xong" });
        db.SaveChanges();
        Back();
    }
}
