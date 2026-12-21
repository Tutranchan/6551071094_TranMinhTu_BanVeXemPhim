using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;

namespace Ban_ve_xem_phim;

public enum Role { Guest, Staff, Admin }

public static class Navigator
{
    public static ContentControl? Host { get; set; }
    public static Models.Customer? CurrentCustomer { get; set; }
    public static Models.Staff? CurrentStaff { get; set; }

    public static void Show(Control view)
    {
        if (Host != null) Host.Content = view;
    }

    public static void ShowLogin(bool register = false)
    {
        CurrentCustomer = null;
        CurrentStaff = null;
        Show(new Views.LoginView(register));
    }

    public static void ShowGuest(Control? page = null, Models.Customer? customer = null)
    {
        if (customer != null) { CurrentCustomer = customer; CurrentStaff = null; }
        Show(new Views.GuestShell(page));
    }

    public static void ShowStaff(Role role, Models.Staff? staff = null)
    {
        if (staff != null) { CurrentStaff = staff; CurrentCustomer = null; }
        Show(new Views.StaffShell(role));
    }

    public static string Money(long v) => v.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + "đ";

    /// <summary>Lấy DataContext (kiểu T) của nút được bấm trong một template.</summary>
    public static T? DataOf<T>(Avalonia.Interactivity.RoutedEventArgs e) where T : class
    {
        if (e.Source is not Avalonia.Visual v) return null;
        var btn = Avalonia.VisualTree.VisualExtensions.GetSelfAndVisualAncestors(v).OfType<Button>().FirstOrDefault();
        return btn?.DataContext as T;
    }

    public static string? NameOf(Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (e.Source is not Avalonia.Visual v) return null;
        return Avalonia.VisualTree.VisualExtensions.GetSelfAndVisualAncestors(v).OfType<Button>().FirstOrDefault()?.Name;
    }

    /// <summary>Đánh dấu tab đang chọn trong một nhóm nút.</summary>
    public static void Activate(Button active, params Button[] group)
    {
        foreach (var b in group) b.Classes.Set("active", b == active);
    }
}
