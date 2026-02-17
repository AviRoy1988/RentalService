namespace RentalApp.API.Models;

public class RentalDto
{
    public Guid BookingNumber { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public CarCategory Category  { get; set; } = CarCategory.SmallCar;
    public DateTime PickupDate { get; set; }
    public int PickupMeterReading { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? ReturnMeterReading { get; set; }
    public decimal? TotalPrice { get; set; }

    public int TotalDays()
    {
        if (ReturnDate.HasValue)
        {
            return (int)Math.Ceiling((ReturnDate.Value - PickupDate).TotalDays);
        }
        return 0;
    }

    public int TotalKm()
    {
        if (ReturnMeterReading.HasValue)
        {
            return ReturnMeterReading.Value - PickupMeterReading;
        }
        return 0;
    }
}