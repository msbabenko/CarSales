using CarSales.Models;

namespace CarSales.Services
{
    public interface ICarDataService
    {
        // Asynchronously loads car sales data from an XML file.
        Task<List<CarSale>> LoadSalesFromXmlAsync(string filePath);
    }
}
