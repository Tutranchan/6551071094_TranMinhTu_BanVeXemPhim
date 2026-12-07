using Avalonia.Controls;

namespace Ban_ve_xem_phim;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Navigator.Host = Host;
        Navigator.ShowLogin();
    }
}



