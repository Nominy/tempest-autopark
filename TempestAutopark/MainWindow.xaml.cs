using System.Windows;
using TempestAutopark.Core.ViewModels;

namespace TempestAutopark;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
