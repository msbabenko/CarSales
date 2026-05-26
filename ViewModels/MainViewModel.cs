
using CarSales.Models;
using CarSales.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CarSales.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ObservableCollection<CarSale> _sales;
        private readonly ICarDataService _dataService;
        private readonly IServiceProvider _serviceProvider;

        public ObservableCollection<CarSale> Sales
        {
            get => _sales;
            set
            {
                _sales = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadXmlCommand { get; }
        public ICommand ShowWeekendSalesCommand { get; }

        public MainViewModel(ICarDataService dataService, IServiceProvider serviceProvider)
        {
            _dataService = dataService;
            _serviceProvider = serviceProvider;

            Sales = new ObservableCollection<CarSale>();


            LoadXmlCommand = new AsyncRelayCommand(ExecuteLoadXmlAsync);

            // Button will be enabled only if there are sales loaded
            ShowWeekendSalesCommand = new RelayCommand(ExecuteShowWeekendSales, _ => Sales.Count > 0);


        }
        /// <summary>
        /// Loads all cars from XML and displays them in the DataGrid
        /// </summary>
        private async Task ExecuteLoadXmlAsync()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Vyberte XML soubor s prodeji",
                Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var loadedSales = await _dataService.LoadSalesFromXmlAsync(openFileDialog.FileName);

                    Sales = new ObservableCollection<CarSale>(loadedSales);

                    var badDates = Sales.Where(s => s.SaleDate == System.DateTime.MinValue).ToList();
                    if (badDates.Any())
                    {
                        MessageBox.Show($"Upozornění: Nelze přečíst datum pro {badDates.Count} záznamů.",
                                        "Varování", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Chyba při načítání souboru: {ex.Message}", "Chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private void ExecuteShowWeekendSales(object? parameter)
        {
            var weekendViewModel = new WeekendSalesViewModel(Sales);

            var weekendWindow = new WeekendSalesWindow(weekendViewModel);

            weekendWindow.Owner = Application.Current.MainWindow;
            weekendWindow.ShowDialog();
        }
    }
}
