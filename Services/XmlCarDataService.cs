using CarSales.Models;
using System.Globalization;
using System.IO;
using System.Xml.Linq;

namespace CarSales.Services
{
    public class XmlCarDataService : ICarDataService
    {
        public async Task<List<CarSale>> LoadSalesFromXmlAsync(string filePath)
        {
            var salesList = new List<CarSale>();

            if (!File.Exists(filePath))
                return salesList;

            using var stream = File.OpenRead(filePath);
            var doc = await XDocument.LoadAsync(stream, LoadOptions.None, default);

            var carElements = doc.Root?.Elements("Car");
            if (carElements == null) return salesList;

            var czechCulture = CultureInfo.GetCultureInfo("cs-CZ");

            foreach (var car in carElements)
            {
                string model = (string?)car.Element("Model") ?? "Neznámý model";
                string dateStr = (string?)car.Element("SaleDate") ?? "";
                string priceStr = (string?)car.Element("Price") ?? "";
                string vatStr = (string?)car.Element("VAT") ?? "0";

                string[] formats = { "d.M.yyyy", "dd.MM.yyyy" };

                DateTime saleDate = DateTime.TryParseExact(
                    dateStr,
                    formats,
                    czechCulture,
                    DateTimeStyles.None,
                    out var parsedDate)
                    ? parsedDate
                    : DateTime.MinValue;

                double price = ParseCzechPrice(priceStr, czechCulture);

                double vat = double.TryParse(vatStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedVat)
                    ? parsedVat
                    : 0;

                salesList.Add(new CarSale
                {
                    Model = model,
                    SaleDate = saleDate,
                    Price = price,
                    VAT = vat
                });
            }

            return salesList;
        }
        public double ParseCzechPrice(string priceString, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(priceString))
                return 0;

            string cleaned = priceString.Trim()
                .Replace(",-", "")
                .Replace(".", "")
                .Replace(" ", "");

            return double.TryParse(cleaned, NumberStyles.Number, culture, out double result)
                ? result
                : 0;
        }
    }
}
