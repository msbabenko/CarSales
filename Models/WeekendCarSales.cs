namespace CarSales.Models
{
    /// <summary>
    /// Represents one weekend car sale record 
    /// </summary>
    public class WeekendCarSales
    {
        public string CarModel { get; set; }
        public double PriceWithoutVat { get; set; }
        public double TotalPriceWithVat { get; set; }
    }
}
