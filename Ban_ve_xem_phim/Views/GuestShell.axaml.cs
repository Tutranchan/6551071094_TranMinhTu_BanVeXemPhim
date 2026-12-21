using Avalonia.Controls;

namespace Ban_ve_xem_phim.Views;

public partial class GuestShell : UserControl
{
    public GuestShell() : this(null) { }

    public GuestShell(Control? page)
    {
        InitializeComponent();
        Page.Content = page ?? new HomeView();
        BtnLogin.Click += (_, _) => Navigator.ShowLogin();
        BtnRegister.Click += (_, _) => Navigator.ShowLogin(true);
        BtnGuestLogout.Click += (_, _) => Navigator.ShowLogin();
        foreach (var b in new[] { BtnLogo, NavNow, NavSoon, NavRoom, NavPromo })
            b.Click += (_, _) => Navigator.ShowGuest();

        if (Navigator.CurrentCustomer is { } c)
        {
            AuthGuestBox.IsVisible = false;
            AuthUserBox.IsVisible = true;
            UserNameText.Text = c.Name;
            UserTierText.Text = c.TierLong;
        }
    }
}
