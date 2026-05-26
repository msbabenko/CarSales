using CarSales.Services;
using CarSales.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CarSales
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}