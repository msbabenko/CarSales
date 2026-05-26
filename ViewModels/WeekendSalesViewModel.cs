using CarSales.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace CarSales.ViewModels
{
    public class WeekendSalesViewModel : ViewModelBase
    {
        private ObservableCollection<WeekendCarSales> _weekendSales;

        public ObservableCollection<WeekendCarSales> WeekendSales
        {
            get => _weekendSales;
            set
            {
                _weekendSales = value;
                OnPropertyChanged();
            }
        }

        public WeekendSalesViewModel(IEnumerable<CarSale> allSales)
        {
            WeekendSales = new ObservableCollection<WeekendCarSales>();
            ProcessWeekendSales(allSales);
        }

        private void ProcessWeekendSales(IEnumerable<CarSale> allSales)
        {
            if (allSales == null) return;

            var weekendSales = allSales
                .Where(sale => sale.SaleDate.DayOfWeek == DayOfWeek.Saturday ||
                                sale.SaleDate.DayOfWeek == DayOfWeek.Sunday)
                .ToList();

            if (!weekendSales.Any())
            {
                MessageBox.Show("Žádné prodeje o víkendu nebyly nalezeny.", "Informace",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var groupedResults = weekendSales
                .GroupBy(sale => sale.Model)
                .Select(group => new WeekendCarSales
                {
                    CarModel = group.Key,
                    PriceWithoutVat = group.Sum(sale => sale.Price),
                    TotalPriceWithVat = group.Sum(sale => sale.Price * (1 + sale.VAT / 100.0))
                })
                .OrderBy(result => result.CarModel)
                .ToList();

            WeekendSales = new ObservableCollection<WeekendCarSales>(groupedResults);
        }
    }
}
