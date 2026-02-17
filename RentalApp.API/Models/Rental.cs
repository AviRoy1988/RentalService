namespace RentalApp.API.Models;
public class Rental
{
    public int Id { get; set; }
    public Guid BookingNumber { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public CarCategory Category  { get; set; } = CarCategory.SmallCar;
    public DateTime PickupDate { get; set; }
    public int PickupMeterReading { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? ReturnMeterReading { get; set; }
    public decimal? TotalPrice { get; set; }
}