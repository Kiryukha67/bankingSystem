using System.Windows;
using BankingSystem.Wpf.ViewModels;

namespace BankingSystem.Wpf;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
