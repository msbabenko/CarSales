using CarSales.ViewModels;
using System.Windows;

namespace CarSales
{
    /// <summary>
    /// Interaction logic for WeekendSalesWindow.xaml
    /// </summary>
    public partial class WeekendSalesWindow : Window
    {
        public WeekendSalesWindow(WeekendSalesViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;
        }
    }
}
