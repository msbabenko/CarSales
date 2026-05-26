namespace CarSales.Models
{
    public class CarSale
    {
        public string Model { get; set; }
        public DateTime SaleDate { get; set; }
        public double Price { get; set; }
        public double VAT { get; set; }
    }
}
