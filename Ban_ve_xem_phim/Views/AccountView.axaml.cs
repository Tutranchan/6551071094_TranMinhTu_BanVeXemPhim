using Avalonia.Controls;

namespace Ban_ve_xem_phim.Views;

public partial class AccountView : UserControl
{
    public AccountView() : this(Role.Admin) { }

    public AccountView(Role role)
    {
        InitializeComponent();
        RoleText.Text = role == Role.Admin ? "Quản trị viên" : "Thu ngân";

        var menu = new[] { MInfo, MPass, MNoti, MSession };
        var panels = new Control[] { PanelInfo, PanelPass, PanelNoti, PanelSession };
        for (int i = 0; i < menu.Length; i++)
        {
            int idx = i;
            menu[i].Click += (_, _) =>
            {
                Navigator.Activate(menu[idx], menu);
                for (int p = 0; p < panels.Length; p++) panels[p].IsVisible = p == idx || (idx <= 1 && p <= 1);
                if (idx == 0) { /* hiển thị cả hai khối như wireframe */ }
            };
        }
        BtnSaveInfo.Click += (_, _) => InfoMsg.IsVisible = true;
        BtnPass.Click += (_, _) =>
        {
            bool okLen = (NewPass.Text ?? "").Length >= 8;
            bool okMatch = NewPass.Text == ConfPass.Text;
            NewErr.IsVisible = !okLen; ConfErr.IsVisible = !okMatch;
            NewPass.Classes.Set("err", !okLen); ConfPass.Classes.Set("err", !okMatch);
            PassMsg.IsVisible = okLen && okMatch;
        };
    }
}
